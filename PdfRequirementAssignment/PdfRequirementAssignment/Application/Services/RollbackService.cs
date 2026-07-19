using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using System.Text.Json;

namespace PdfRequirementAssignment.Application.Services
{
    public class RollbackService : IRollbackService
    {
        private readonly AppDbContext _db;
        private readonly IPdfFileRepository _pdfRepo;
        private readonly IRequirementRepository _requirementRepo;
        private readonly IOutBoxRepository _outboxRepo;
        private readonly ILogger<RollbackService> _logger;
        private readonly IOutBoxRepository _outBoxRepo;
        private readonly OpenTextSettings _openTextSettings;            // הגדרות אופןטקסט -כתובת השירות, קוד אפליקציה לדמוגרפיה
        private readonly PdfSettings _pdfSettings;                      //הגדרות נתיבי קבצים

        public RollbackService(
            AppDbContext db,
            IPdfFileRepository pdfRepo,
            IRequirementRepository requirementRepo,
            IOutBoxRepository outboxRepo,
            ILogger<RollbackService> logger,
            IOutBoxRepository outBoxRepo,
            IOptions<OpenTextSettings> openTextSettings, 
            IOptions<PdfSettings> pdfSettings)
        {
            _db = db;
            _pdfRepo = pdfRepo;
            _requirementRepo = requirementRepo;
            _outboxRepo = outboxRepo;
            _logger = logger;
            _outBoxRepo = outBoxRepo;
            _openTextSettings = openTextSettings.Value;
            _pdfSettings = pdfSettings.Value;
        }

        public async Task<LogicResult> ManualRollback(string pdfRowId,string userName)
        {
            OutboxMessage? msg=await _outboxRepo.GetLastAssignPdfMsgByPdfRowIdAsync(pdfRowId);
            if (msg != null)
            {
                RollbackContext r = new RollbackContext() { Reason = ERollbackReason.ManualCancel, Msg = msg, PerformedBy = userName };
                return await RollbackAsync(r);
            }
            else {
                return MsgResolverService.Resolve(EMsgKey.rb_Msg_Not_Found);

            }
        }

        public Task<LogicResult> RollbackAsync(RollbackContext context, CancellationToken cancellationToken=default)
        {
            context.Msg.Status = EOutBoxStatus.ROLLED_BACK_START;
            _db.SaveChanges();
            return  PerformRollbackAsync(context);
        }

        private async Task<LogicResult> PerformRollbackAsync(RollbackContext context)
        {
            OutboxMessage msg = context.Msg;
            try
            {
                var add = JsonSerializer.Deserialize<OBAdditionalInfoOT>(msg.AdditionalInfo);// הופך את העמודה חזרה לאוביקט
                if (add != null)
                {
                    // שלב 1: החזרת הקובץ
                    if (!string.IsNullOrEmpty(add.OriginalFilePath) &&
                        !string.IsNullOrEmpty(add.FilePath) &&
                        File.Exists(add.FilePath))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(add.OriginalFilePath)!);
                        File.Move(add.FilePath, add.OriginalFilePath, overwrite: true);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(add.OriginalFilePath))
                        {
                            string src = _pdfSettings.SourcePath + @"\";
                            string path = add.FilePath;
                            path = path.StartsWith(src, StringComparison.Ordinal)
                                ? path.Substring(src.Length)
                                : path;
                        }
                    }

                    // שלב 2: רולבק למסד הנתונים
                    if (add.PdfRowId != 0)
                    {
                        await _pdfRepo.UpdateFieldsByIdAsync(pdfRowId: add.PdfRowId,
                            fieldsToUpdate: new Dictionary<string, object>
                            {
                                { "PDFStatus", context.Reason==ERollbackReason.OT_RetryExceeded? EPdfStatus.ToDelete:EPdfStatus.NotHandled},
                                { "OT_GUID", null },
                                { "OTFileName", null },
                                { "PdfFilepath", !string.IsNullOrEmpty(add.DbOriginalFilePath)?add.DbOriginalFilePath:add.FilePath },                                
                                { "RequirementID", null },
                                { "ClinicCode", add.ClinicCode},
                            });
                    }

                    //שלב 3: עדכון סטטוס פנימי לדרישה
                    await _requirementRepo.UpdateRequirementStatusAsync(add.RequirementId, ERequirementInnerStatus.SentToUnit.ToByte(),context.PerformedBy);

                    await _db.SaveChangesAsync();

                }               
                // שלב 4: עדכון ההודעה
                msg.Status = EOutBoxStatus.ROLLED_BACK_COMPLETED;
                await _db.SaveChangesAsync();

                switch (context.Reason)
                {
                    case ERollbackReason.OT_RetryExceeded:
                        msg.ProcessedAt = DateTime.UtcNow;
                        msg.LastErrorMessage += " | Rolled back after " + _openTextSettings.MaximumRetryNum + " failed attempts";
                        var sagaMsg = await _db.OutboxMessages
                                        .Where(m => m.Type == "SagaPdfRqrAssgn"            //מסוג הודעה ראשונה    
                                                 && m.Payload == add.sagaMsgGuid)               // פיילאוד זהה לגייד המבוקש   

                                        .FirstOrDefaultAsync();

                        if (sagaMsg != null)
                            sagaMsg.Status = EOutBoxStatus.ROLLED_BACK_COMPLETED;                        
                        break;
                    case ERollbackReason.ManualCancel:
                        msg.ProcessedAt = DateTime.UtcNow;
                        msg.LastErrorMessage += " | Rolled back manually by  " + context.PerformedBy+" on " + DateTime.UtcNow.ToString("dd/MM/yyyy HH:mm:ss");
                        break;
                   
                    default:
                        msg.LastErrorMessage += " | Rolled back unknown reason by:" + context.PerformedBy;
                        break;
                }
                await _db.SaveChangesAsync();

                return MsgResolverService.Resolve(EMsgKey.rb_Rollback_Succeed,context.Reason.ToString());                
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"rollback failed msgId: {msg.Id}");
                msg.Status = EOutBoxStatus.ROLLED_BACK_FAILED;

                var exType = ex?.GetType().Name ?? "UnknownException";
                var hresult = ex?.HResult ?? 0;
                var reason = ex?.Message ?? "No message";
                var reasonShort = reason.Length > 1000 ? reason.Substring(0, 1000) + "..." : reason;

                msg.LastErrorMessage = string.IsNullOrWhiteSpace(msg.LastErrorMessage)
                    ? $"[{exType}|HResult={hresult}] {reasonShort}"
                    : msg.LastErrorMessage + $" | [{exType}|HResult={hresult}] {reasonShort}";
                await _db.SaveChangesAsync();
                _logger.LogError(ex, $"end writing, rollback failed msgId: {msg.Id}");
                return MsgResolverService.Resolve(EMsgKey.Ob_Rollback_Failed);                
            }
        }
    }
}