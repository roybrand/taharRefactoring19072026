using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Outbox;
using PdfRequirementAssignment.Infrastructure.Repositories;

namespace PdfRequirementAssignment.Application.Steps
{

    /// <summary>
    /// צעד בתהליך שמבצע אינטגרציה עם OpenText:
    /// שולף נתונים מהפרוצדורה, בונה Payload ומוסיף הודעות Outbox לטיפול אסינכרוני.
    /// </summary>
    public class RunOtProcessStep : IProcessStep
    {
        private readonly AppDbContext _dbContext;
        private readonly OpenTextSettings _openTextSettings;
        private readonly IPdfFileRepository _pdfFileRepository;         //פונק' גישה לבסיס הנתונים בנושא קבצים
        private readonly ILogger<RunOtProcessStep> _logger;          // לוגים

        public RunOtProcessStep(AppDbContext dbContext, IOptions<OpenTextSettings> openTextSettings
            , IPdfFileRepository pdfFileRepository, ILogger<RunOtProcessStep> logger)
        {
            _dbContext = dbContext;
            _openTextSettings = openTextSettings.Value;
            _pdfFileRepository = pdfFileRepository;
            _logger = logger;
        }
        public async Task<LogicResult> ExecuteAsync(PdfContext context)
        {

            //לדרישה PDF שליפת
            var res = await _pdfFileRepository.GetAssinedPdfWithRqrmnt(context.RowId, context.RequirementId);

            if (res == null)
                return MsgResolverService.Resolve(EMsgKey.Ot_Null);
            //return new LogicResult(true, "OT process failed: spGetMedDocPDFToOT return null");

            //עבור כל קובץ שקושר לדרישה

            try
            {
                if (string.IsNullOrWhiteSpace(res.OTFileName) || !File.Exists(res.OTFileName))
                    return MsgResolverService.Resolve(EMsgKey.Ot_Missing_File);

                var uploadFileName = BuildOpenTextFileName(res);
                var externalGuid = BuildOpenTextExternalGuid(context, res);

                // בניית האוביקט לשליחה לאופןטקסט
                var payload = new OpenTextPayload
                {
                    loggedUser = context.UpdateUser,
                    addVersion = "1",
                    fileName = uploadFileName,
                    fileData = Convert.ToBase64String(await File.ReadAllBytesAsync(res.OTFileName)),
                    catAttrs = new CatAttrs
                    {
                        patientID = res.TZnumber.ToString(),
                        checkDigit = res.SifratBikoret,
                        patientFirstName = res.FirstName,
                        patientLastName = res.LastName,
                        discipline = res.Discipline.ToString(),
                        clinicCode = res.ClinicCode,
                        clinicName = res.ClinicName,
                        docCreateDate = res.FileCreateDate,
                        docTypeCode = res.LetterTypeGroup.ToString(),
                        fileExGuid = externalGuid,
                        profsnCode = res.MedProfession.ToString(),
                        systemCode = _openTextSettings.DemographyAppCode,
                        systemName = context.SystemName,
                        ramatHisayonCode = res.isProtected.ToString(),
                        dT1 = res.FileCreateDate,
                        dT2 = res.FileCreateDate,
                        dT3 = res.FileCreateDate,
                        eventDate = res.FileCreateDate,
                    }
                };

                // יצירת הודעת Outbox לשמירה במסד הנתונים
                //מידע נוסף לשמירה בעמודת פרטים נוספים - אדישונל-אינפו
                OBAdditionalInfoOT add = new OBAdditionalInfoOT()
                {
                    FilePath = context.FilePath,
                    OriginalFilePath = context.OriginalFilePath,
                    DbOriginalFilePath = context.DbOriginalFilePath,
                    PdfRowId = context.RowId,
                    RequirementInnerStatus = context.RequirementInnerStatus,
                    RequirementId = context.RequirementId,
                    sagaMsgGuid = context.OBMsgGuid,
                    ClinicCode = context.ClinicCode,
                    OpenTextUploadUrl = _openTextSettings.OpenTextUrl,
                    OpenTextExternalGuid = externalGuid,
                    OpenTextFileName = uploadFileName,
                };
                //האוביקט לשמירה במסד הנתונים
                var outboxMessage = new OutboxMessage
                {
                    CreatedAt = DateTime.UtcNow,
                    Type = "OpenTextRequest",
                    Payload = JsonSerializer.Serialize(payload),
                    Status = EOutBoxStatus.PENDING,
                    Processed = false,
                    ProcessedAt = null,
                    AdditionalInfo = JsonSerializer.Serialize(add),
                };
                _dbContext.Add(outboxMessage);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                _logger.LogError(ex, "failed to queue OpenText upload, pdfId: {PdfRowId}", context.RowId);
                return MsgResolverService.Resolve(EMsgKey.Ot_Failed, ex.Message);
            }
            

            return MsgResolverService.Resolve(EMsgKey.Ot_Success);
            //return new LogicResult(true, "OT process completed successfully");
        }

        private static string BuildOpenTextExternalGuid(PdfContext context, OTProcedureRowRecord row)
        {
            return $"TAHAR-PDF-{row.RowID}-REQ-{context.RequirementId}";
        }

        private static string BuildOpenTextFileName(OTProcedureRowRecord row)
        {
            var extension = Path.GetExtension(row.OTFileName);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".pdf";

            return $"{row.RequestID}_{row.LetterTypeGroup}_{row.RowID}_{DateTime.UtcNow:yyyyMMddHHmmssfff}{extension}";
        }


        /// <summary>
        /// אין פעולת Rollback לצעד זה.
        /// </summary>
        public Task RollbackAsync(PdfContext context)
        {
            return Task.CompletedTask;
        }
    }
}
