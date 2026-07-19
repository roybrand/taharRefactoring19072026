using Microsoft.EntityFrameworkCore;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Outbox;
using System.Text.Json;

namespace PdfRequirementAssignment.Application.Services
{

    /// <summary>
    /// מנהל תהליך Saga הכולל מספר צעדים עם אפשרות ל-Rollback במקרה של כישלון.
    /// </summary>
    public class SagaRunner :ISagaRunner
    {
        private readonly AppDbContext _db;                 //חיבור לבסיס הנתונים תער
        private readonly IEnumerable<IProcessStep> _steps; //רשימת הצעדים
        private readonly ILogger<SagaRunner> _logger;          // לוגים

        public SagaRunner(AppDbContext db, IEnumerable<IProcessStep> steps, ILogger<SagaRunner> logger)
        {
            _db = db;
            _steps = steps;
            _logger = logger;            
        }


        /// <summary>
        /// מריץ את כל הצעדים פעולות בסיס הנתונים מתבצעות בטרנזקציה אחת, במקרה של כשלון-Rollback.
        /// </summary>
        /// <param name="context">המידע המועבר לכל אחד מהצעדים</param>
        /// <returns>True אם הצליח את כל הצעדים, אחרת False</returns>
        public async Task<LogicResult> RunAsync(PdfContext context)
        {
            var guid = await sagaMsgToOutBox(context);//כתיבה לאאוטבוקס על תחילת תהליך לקובץ
            if (string.IsNullOrWhiteSpace(guid))
                return MsgResolverService.Resolve(EMsgKey.Saga_Start_Failed);

            context.OBMsgGuid = guid;

            var executedSteps = new List<IProcessStep>();



            try
            {
                foreach (var step in _steps)
                {
                    var result = await step.ExecuteAsync(context);
                    executedSteps.Add(step);
                    if (!result.success)
                    {
                        _logger.LogInformation("step: " + step.GetType().Name + " failed for context - FilePath: " + context.FilePath + ", RequirementId: " + context.RequirementId);
                        // במקרה של כישלון, מבצע רולבק לכל הצעדים שבוצעו
                        for (int i = executedSteps.Count - 1; i >= 0; i--)
                            await executedSteps[i].RollbackAsync(context);

                        ////פעולות שבוצעו בבסיס הנתונים יוחזרו אחורה כולל פעולות שבוצע להם שמירה למעט פעולות שבוצעו באאוטבוקס מכיוון שמדובר בתהליך נפרד

                        //שמירת סטטוס לשורת הסאגה באאוטבוקס
                        var sagaMsg = await _db.OutboxMessages.FirstOrDefaultAsync(x => x.Payload == context.OBMsgGuid);
                        if (sagaMsg != null)
                        {
                            sagaMsg.Status = EOutBoxStatus.ROLLED_BACK_COMPLETED;
                            sagaMsg.LastErrorMessage = $"step: {step.GetType().Name} failed for context - FilePath: {context.FilePath}, RequirementId: {context.RequirementId}, reason: {result.statusCode} - {result.message} {result.privateMsg}";
                        }
                        await _db.SaveChangesAsync();
                        if (result.isPublicMsg)//אם הודעה ציבורית
                            result = result with { privateMsg = "" };//השאר את ההודעה והסתר רק את הפרטית
                        else
                            result = result with { message = "" ,privateMsg = "" };//הסתר גם את ההודעה וגם את הפרטית
                        return result;
                    }

                }



                _logger.LogInformation("The synchronous process succeed for context - FilePath: " + context.FilePath + ", RequirementId: " + context.RequirementId);
                return MsgResolverService.Resolve(EMsgKey.All_Saga_Succeed);
                
            }
            catch (Exception ex)
            {
                // במקרה של שגיאה שלא נתפסה בשלבים, מבצע רולבק
                for (int i = executedSteps.Count - 1; i >= 0; i--)
                    await executedSteps[i].RollbackAsync(context);

                var sagaMsg = await _db.OutboxMessages.FirstOrDefaultAsync(x => x.Payload == context.OBMsgGuid);
                if (sagaMsg != null)
                {
                    sagaMsg.Status = EOutBoxStatus.ROLLED_BACK_COMPLETED;
                    sagaMsg.LastErrorMessage = $"Unhandled saga exception: {ex.Message}";
                    await _db.SaveChangesAsync();
                }

                _logger.LogError(ex, "Unhandled saga exception for context - FilePath: {FilePath}, RequirementId: {RequirementId}", context.FilePath, context.RequirementId);
                throw;
            }
        }

        /// <summary>
        /// מוסיפה שורה בטבלת אאוטבוקס המסמלת התחלת תהליך עבור פרטי הקובץ המתקבל
        /// </summary>
        /// <param name="context">פרטי הקובץ העומד להתחיל את תהליך השיוך</param>
        /// <returns>גייד המאפשר למצוא את השורה עבור עדכון סיום התהליך</returns>
        private async Task<string> sagaMsgToOutBox(PdfContext context)
        {
            var guid = Guid.NewGuid().ToString();//מזהה יחודי לשורה באאוטבוקס שתאפשר עדכון בסיום התהליך 

            // יצירת הודעת אאוטבוקס ראשונית לשמירה במסד הנתונים

            //מידע נוסף לשמירה בעמודת פרטים נוספים - אדישונל-אינפו
            OBAdditionalInfoOT add = new OBAdditionalInfoOT()
            {
                FilePath = context.FilePath,
                OriginalFilePath = context.OriginalFilePath,
                DbOriginalFilePath = context.DbOriginalFilePath,
                PdfRowId = context.RowId,
                RequirementInnerStatus = context.RequirementInnerStatus,
                RequirementId = context.RequirementId,
                ClinicCode = context.ClinicCode,                
            };
            //האוביקט לשמירה במסד הנתונים
            var outboxMessage = new OutboxMessage
            {
                CreatedAt = DateTime.UtcNow,
                Type = "SagaPdfRqrAssgn",
                Payload = guid,
                Status = EOutBoxStatus.START,
                Processed = false,
                ProcessedAt = null,
                AdditionalInfo = JsonSerializer.Serialize(add),
            };
            try
            {
                await _db.AddAsync(outboxMessage);
                await _db.SaveChangesAsync();
                return guid;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "failed to write BeforeSartPdfRqrAssgn to DB {AdditionalInfo}", JsonSerializer.Serialize(add));

            }
            return "";

        }
    }
}
