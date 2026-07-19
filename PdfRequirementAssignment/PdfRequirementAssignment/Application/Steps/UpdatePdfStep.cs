using System.Threading;
using Microsoft.EntityFrameworkCore;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Repositories;

namespace PdfRequirementAssignment.Application.Steps
{

    /// <summary>
    /// צעד בתהליך שמעדכן את נתוני ה-PDF בבסיס הנתונים:
    /// כולל נתיב הקובץ והסטטוס שלו.
    /// </summary>
    public class UpdatePdfStep : IProcessStep
    {
        private readonly AppDbContext _dbContext;// חיבור לבסיס הנתונים
        private readonly IPdfFileRepository _pdfFileRepository;//גישה לבסיס הנתונים בקשר לקבצים

        public UpdatePdfStep(AppDbContext dbContext, IPdfFileRepository pdfFileRepository)
        {
            _dbContext = dbContext;
            _pdfFileRepository = pdfFileRepository;
        }


        /// <summary>
        /// מבצע עדכון של נתיב הקובץ, שיוך לדרישה וסטטוס הקבצים במסד הנתונים.
        /// </summary>
        /// <param name="context">קונטקסט התהליך עם נתוני הדרישה והקובץ</param>
        /// <returns>תוצאה עם הודעת הצלחה או כישלון</returns>
        public async Task<LogicResult> ExecuteAsync(PdfContext context)
        {


            //מס' השורה של הקובץ בטבלת קבצים לא תקין
            if (context.RowId <= 0)
                return MsgResolverService.Resolve(EMsgKey.Update_Pdf_Missing_RowId);
            //return new LogicResult(false, $"RowId is missing");

            var sagaMsg = _dbContext.OutboxMessages.FirstOrDefault(x => x.Payload == context.OBMsgGuid);
            if (sagaMsg != null)
                sagaMsg.Status = EOutBoxStatus.BEFORE_UPDATE_PDF;
            _dbContext.SaveChanges();
            using var transaction = await _dbContext.Database.BeginTransactionAsync();//פתיחת טרנזקציה - כל הפעולות קורות יחד

            try
            {

                ////עדכון הנתיב החדש של הקובץ בבסיס הנתונים בטבלת הקבצים
                //await _pdfFileRepository.UpdatePdfFilePathAndOtParamAsync(context.RowId, context.FilePath);


                //עדכון הנתיב החדש של הקובץ בבסיס הנתונים בטבלת הקבצים
                await _pdfFileRepository.UpdateFieldsByIdAsync(pdfRowId: context.RowId,
                        fieldsToUpdate: new Dictionary<string, object>
                        {
                            { "PdfFilepath",context.FilePath },
                        });
                
                //עדכון מס' דרישה על קובץ בטבלת הקבצים + שינוי סטטוס, מזהה אישר קשר, ת. עדכון, סוג קובץ, פרטי המבקש, קוד מרפאה, תחום רפואי ועוד
                var res = await _pdfFileRepository.AssignPdfToRqrmnt(context.RowId, context.RequirementId, (int)context.PdfStatus);
                if (!res.HasValue || res.Value <= 0)
                    throw new InvalidOperationException($"spUpdatePDFListData did not update PdfRowId {context.RowId}");

                if (sagaMsg != null)
                    sagaMsg.Status = EOutBoxStatus.AFTER_UPDATE_PDF;
                _dbContext.SaveChanges();

                await transaction.CommitAsync();//הפעולות בכל הטרנזקציה הנוכחית ישמרו



                return MsgResolverService.Resolve(EMsgKey.Update_Pdf_Success, context.RowId, context.PdfStatus);
                //return new LogicResult(true, $"Pdf row {context.RowId} Updated with status {context.PdfStatus}");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return MsgResolverService.Resolve(EMsgKey.Update_Pdf_Failed, ex.Message);
                //return new LogicResult(false, $"UpdatePdf failed: {ex.Message}");
            }
        }


        /// <summary>
        /// אין פעולת Rollback לצעד זה.
        /// </summary>/
        public Task RollbackAsync(PdfContext context)
        {
            return Task.CompletedTask;
        }
    }
}
