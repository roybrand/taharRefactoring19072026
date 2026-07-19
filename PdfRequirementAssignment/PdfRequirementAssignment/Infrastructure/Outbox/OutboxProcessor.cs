using System.Text.Json;
using Clalit.Utilities.Core.LoggingManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure.Configuration;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace PdfRequirementAssignment.Infrastructure.Outbox
{

    // <summary>
    /// שירות רקע שמעבד הודעות Outbox ושולח אותן ל-OpenText.
    /// </summary>
    public class OutboxProcessor : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;                 // מספק שירותים שנרשמו בפרוגרם לסינגלטון        
        private readonly ILogger<OutboxProcessor> _logger;                  // לוגים        

        private readonly OpenTextSettings _openTextSettings;       
        private readonly AppSettings _appSettings;                          //הגדרות מערכת
        private readonly PdfSettings _pdfSettings;                          //הגדרות נתיבי קבצים
       
        private static string openTextUrl { get; set; }                     // כתובת העלאת קבצים לאופןטקסט

        

        public OutboxProcessor(IServiceProvider serviceProvider, ILogger<OutboxProcessor> logger,
             IOptions<OpenTextSettings> openTextSettings,// AppDbContext dbContext, IRequirementRepository requirementRepository,
             IOptions<AppSettings> appSettings,
             IOptions<PdfSettings> pdfSettings
            )
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _openTextSettings = openTextSettings.Value;           
            _appSettings = appSettings.Value;
            _pdfSettings = pdfSettings.Value;
            setOpenTextUrl();
        }

        private void setOpenTextUrl()
        {
            openTextUrl = _openTextSettings.OpenTextUrl;
            _logger.LogInformation($"static openTextUrl: {openTextUrl}");
        }

        /// <summary>
        /// עובר על ההודעות בטבלת אאוטבוקס
        /// 1. שולפת הודעות שלא עובדו.
        /// 2. שולחת אותן ל-OpenText.
        /// 3. מעדכנת סטטוס במסד הנתונים.
        /// </summary>
        /// <param name="stoppingToken">אסימון ביטול להפסקת התהליך. משמש בכל פעולה אסינכרונית כדי לאפשר עצירה נקייה-גם התהליכים האסינכרונים יופסקו בעת סגירת האפליציה </param>
        /// <returns>משימה אסינכרונית שמייצגת את פעולת השירות</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {

            while (!stoppingToken.IsCancellationRequested)//לולאה אין סופית עד שהאפליקציה מופסקת
            {
                // מספק שירותים שנרשמו בפרוגרם לסינגלטון 
                using IServiceScope scope = _serviceProvider.CreateScope();
                var deps = CreateDependencies(scope);

                List<OutboxMessage>? messages = new List<OutboxMessage>();
                messages = await GetPendingMessagesAsync(deps, stoppingToken);

                if (messages == null || messages.Count == 0)//לא נמצאו עוד שורות לטיפול - כל הקבצים המוכנים עברו ארכוב או נכשלו יותר ממס' המקסימום
                {
                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);      // המתנה של 10 שניות לפני מחזור הבא
                    continue;                                                       //התחל מתחילת הלולאה
                }

                _logger.LogInformation("start OutboxProcessor.ExecuteAsync before loop");
                //מעבר על השורות שנשלפו
                foreach (var msg in messages)
                {
                    await ProcessMessageAsync(msg, deps, stoppingToken);
                }
                await rollbackOldSagaMsg(deps, stoppingToken);    //הסרת שיוכים ישנים שלא עלו לאופןטקסט            
            }
        }


        private ObDependencies CreateDependencies(IServiceScope scope)
        {
            return new ObDependencies
            {
                Db = scope.ServiceProvider.GetRequiredService<AppDbContext>(),
                OpenTextService = scope.ServiceProvider.GetRequiredService<IOpenTextService>(),
                PdfRepository = scope.ServiceProvider.GetRequiredService<IPdfFileRepository>(),
                RequirementRepository = scope.ServiceProvider.GetRequiredService<IRequirementRepository>(),
                OutboxRepository = scope.ServiceProvider.GetRequiredService<IOutBoxRepository>(),
                RollbackService = scope.ServiceProvider.GetRequiredService<IRollbackService>()
            };
        }

        private async Task<List<OutboxMessage>> GetPendingMessagesAsync(ObDependencies deps, CancellationToken stoppingToken)
        {
            using var tx = await deps.Db.Database.BeginTransactionAsync(stoppingToken);

            try
            {
                //שליפת שורות הממתינות לשליחה לשירות האירכוב- אופןטקסט
                //שורות נשלפות ננעלות וכך לא ניתן לקחת אותם בזמן העיבוד
                var messages = await deps.OutboxRepository.GetTop10PendiongRowsAndLock(stoppingToken);
                await tx.CommitAsync(stoppingToken);
                return messages ?? [];
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "select OpenTextRequest from outbox and change status failed");

                await tx.CommitAsync(stoppingToken);

                return [];
            }
        }        

        private async Task<OBAdditionalInfoOT?> HandleSuccessAsync(OutboxMessage msg, HttpResponseMessage response, ObDependencies deps, CancellationToken stoppingToken)
        {
            OBAdditionalInfoOT add;

            try
            {
                add = JsonSerializer.Deserialize<OBAdditionalInfoOT>(msg.AdditionalInfo)// הופך את העמודה חזרה לאוביקט
                    ?? throw new InvalidOperationException("AdditionalInfo is empty");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"failed to deserialize AdditionalInfo, obId:{msg.Id}");
                throw;
            }

            if (add.PdfRowId == 0)
                throw new InvalidOperationException($"AdditionalInfo PdfRowId is missing, obId:{msg.Id}");

            var body = await response.Content.ReadAsStringAsync(stoppingToken); //תוכן תגובת שירות הארכוב
            _logger.LogInformation("OpenTextUrl response body:{Body}", body);
            if (!TryReadOpenTextNodeId(body, out var otDocId))
            {
                throw new InvalidOperationException($"Invalid OpenText response: missing/invalid node id. Body: {TrimForLog(body)}");
            }
            _logger.LogInformation("OpenText : otDocId - OT_GUID: {OtDocId}", otDocId);

            if (string.IsNullOrWhiteSpace(add.OpenTextUploadUrl))
                add.OpenTextUploadUrl = openTextUrl;
            add.OtGuid = otDocId.ToString();
            msg.AdditionalInfo = JsonSerializer.Serialize(add);

            msg.Status = EOutBoxStatus.SENT;
            msg.Processed = true;
            msg.ProcessedAt = DateTime.UtcNow;
            msg.LastErrorMessage = null;

            var fieldsToUpdate = new Dictionary<string, object>
            {
                { "OT_GUID", otDocId },//מזהה הקובץ שקיבל בארכיון
            };

            if (!string.IsNullOrWhiteSpace(add.OpenTextFileName))
                fieldsToUpdate["OTFileName"] = add.OpenTextFileName;

            await deps.PdfRepository.UpdateFieldsByIdAsync(add.PdfRowId, fieldsToUpdate, stoppingToken);
            return add;
        }

        private async Task<(OBAdditionalInfoOT? add, LogicResult? res)> UploadFileAndUpdateAsync(OutboxMessage msg, ObDependencies deps, CancellationToken stoppingToken)
        {
            _logger.LogInformation("start UploadFileAndUpdateAsync");
            LogicResult? res = null;
            OBAdditionalInfoOT? add = null;

            try
            {
                var payload = JsonSerializer.Deserialize<OpenTextPayload>(msg.Payload)
                    ?? throw new InvalidOperationException($"Invalid OpenText payload, obId:{msg.Id}"); // הופך את העמודה פיילואוד חזרה לאוביקט

                var uploadUrl = ResolveOpenTextUploadUrl(msg);
                using var response = await deps.OpenTextService.UploadFileAsync(payload, uploadUrl, stoppingToken); // שליחת הקובץ לשירות האירכוב

                _logger.LogInformation($"openText UploadFileAsync response: {response}");

                if (response.IsSuccessStatusCode) //אם שירות האירכוב הצליח לארכב
                {
                    add = await HandleSuccessAsync(msg, response, deps, stoppingToken);
                }
                else
                {
                    //עדכון כשלון של ניסוי ארכוב הקובץ
                    res = await failedToUploadFile(msg, deps, stoppingToken, response);
                }
            }
            catch (Exception ex)
            {
                // טיפול בשגיאה כללית: עדכון סטטוס ושמירת הודעת השגיאה
                res = await failedToUploadFile(msg, deps, stoppingToken, null, ex);
            }

            return (add, res);
        }
        private async Task ProcessSagaMsgAsync(OBAdditionalInfoOT add, LogicResult? res, ObDependencies deps, CancellationToken stoppingToken)
        {
            var sagaMsg = await deps.Db.OutboxMessages
                                    .Where(m => m.Type == "SagaPdfRqrAssgn"            //מסוג הודעה ראשונה    
                                                && m.Payload == add.sagaMsgGuid)       // פיילאוד זהה לגייד המבוקש   
                                    .FirstOrDefaultAsync(stoppingToken);               // את השורה היחידה אסינכרוני

            if (res != null)// היה כשלון בהעלאת הקובץ ובשמירת הגייד שלו באופןטקטסט לטבלת הקבצים
            {
                return;
            }

            using var transaction = await deps.Db.Database.BeginTransactionAsync(stoppingToken);
            var updRes = await updateRequirementStatus(stoppingToken, add, deps.RequirementRepository);

            if (!updRes.success)
            {
                // לוג+עדכון סטטוס מתאים (FAILED/RolledBack?) בהתאם למדיניות
                if (sagaMsg != null)
                {
                    sagaMsg.Status = EOutBoxStatus.FAILED;
                    sagaMsg.LastErrorMessage = updRes.message;
                }
                await deps.Db.SaveChangesAsync(stoppingToken);
                await transaction.RollbackAsync(stoppingToken);
                return; // לא לסמן הושלם
            }

            if (sagaMsg != null)
            {
                //עדכון על סיום התהליך
                sagaMsg.Processed = true;
                sagaMsg.Status = EOutBoxStatus.COMPLETED;
                sagaMsg.ProcessedAt = DateTime.UtcNow;
            }
            await deps.Db.SaveChangesAsync(stoppingToken);
            await transaction.CommitAsync(stoppingToken);
        }


        private async Task ProcessMessageAsync(OutboxMessage msg, ObDependencies deps, CancellationToken stoppingToken)
        {
            _logger.LogInformation("start OutboxProcessor.ProcessMessageAsync");
            OBAdditionalInfoOT? add = null;
            LogicResult? res = null;        //תוצאת טיפול בכשלון העלאת הקובץ לאופןטקטס וכתיבת הגייד בארכיון לטבלת הקבצים 

            using var tx = await deps.Db.Database.BeginTransactionAsync(stoppingToken);


            (add, res) = await UploadFileAndUpdateAsync(msg, deps, stoppingToken);

            await deps.Db.SaveChangesAsync(stoppingToken);
            await tx.CommitAsync(stoppingToken);

            if (add != null)
            {
                await ProcessSagaMsgAsync(add, res, deps, stoppingToken);
            }
        }
        //-----------------------------------------------------------------------------

        private async Task rollbackOldSagaMsg(ObDependencies deps, CancellationToken stoppingToken)
        {
            var statuses = new[]//סטטוסים
           {
                EOutBoxStatus.AFTER_MOVE,
                EOutBoxStatus.BEFORE_UPDATE_PDF,
                EOutBoxStatus.AFTER_UPDATE_PDF,
            };

            var sagasMsg = await deps.Db.OutboxMessages
                                                    .Where(m => m.Type == "SagaPdfRqrAssgn"                     //מסוג הודעה ראשונה    
                                                             && m.CreatedAt < DateTime.UtcNow.AddMinutes(-10)      // עבר 10 דק' מהקמת השורה   
                                                             && statuses.Contains(m.Status))                    //סטטוסים המצביעים על עצירה באמצע תוכנית
                                                    .ToListAsync(stoppingToken);                        // את השורה היחידה אסינכרוני
            //TODO למצוא גם את שורות האאוטבוקס ולבצע עליהם סטטוס פיילד או רולבק
            foreach (var item in sagasMsg)
            {
                await PerformRollbackAsync(deps, item, stoppingToken, ERollbackReason.OldSagaMsg);
                await deps.Db.SaveChangesAsync(stoppingToken);
            }

        }
        private string ResolveOpenTextUploadUrl(OutboxMessage msg)
        {
            if (!string.IsNullOrWhiteSpace(msg.AdditionalInfo))
            {
                var add = JsonSerializer.Deserialize<OBAdditionalInfoOT>(msg.AdditionalInfo);
                if (!string.IsNullOrWhiteSpace(add?.OpenTextUploadUrl))
                    return add.OpenTextUploadUrl;
            }

            if (!string.IsNullOrWhiteSpace(openTextUrl))
                return openTextUrl;

            throw new InvalidOperationException($"OpenText upload URL is missing, obId:{msg.Id}");
        }

        private static bool TryReadOpenTextNodeId(string body, out long nodeId)
        {
            nodeId = 0;

            if (string.IsNullOrWhiteSpace(body))
                return false;

            using var jsonBody = JsonDocument.Parse(body);
            return TryReadOpenTextNodeId(jsonBody.RootElement, out nodeId);
        }

        private static bool TryReadOpenTextNodeId(JsonElement element, out long nodeId)
        {
            nodeId = 0;

            if (element.ValueKind == JsonValueKind.Object)
            {
                foreach (var propertyName in new[] { "nodeId", "NodeId", "openTextId", "OpenTextID", "openTextID", "docId", "DocID" })
                {
                    if (element.TryGetProperty(propertyName, out var propertyValue) &&
                        TryReadLong(propertyValue, out nodeId) &&
                        nodeId > 0)
                    {
                        return true;
                    }
                }

                foreach (var property in element.EnumerateObject())
                {
                    if (TryReadOpenTextNodeId(property.Value, out nodeId))
                        return true;
                }
            }

            if (element.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in element.EnumerateArray())
                {
                    if (TryReadOpenTextNodeId(item, out nodeId))
                        return true;
                }
            }

            return false;
        }

        private static bool TryReadLong(JsonElement element, out long value)
        {
            value = 0;

            return element.ValueKind switch
            {
                JsonValueKind.Number => element.TryGetInt64(out value),
                JsonValueKind.String => long.TryParse(element.GetString(), out value),
                _ => false
            };
        }

        private static string TrimForLog(string value)
        {
            return value.Length > 1000 ? value.Substring(0, 1000) + "..." : value;
        }

        private async Task<LogicResult> failedToUploadFile(OutboxMessage msg, ObDependencies deps, CancellationToken stoppingToken, HttpResponseMessage? response, Exception? ex = null)
        {
            _logger.LogError(ex, $"Failed to process outbox message {msg.Id}");
            msg.RetryCount++;
            msg.Status = EOutBoxStatus.PENDING;

            var reason = ex?.Message ?? "No message";
            var reasonShort = reason.Length > 1000 ? reason.Substring(0, 1000) + "..." : reason;
            msg.LastErrorMessage = ex != null ? $"ex name: {ex.GetType().Name}, HResult: {ex.HResult}, reasonShort: {reasonShort}, inner: {ex.InnerException?.Message}" : $"Failed to upload file to OT with status: {response?.StatusCode}";

            if (msg.RetryCount >= _openTextSettings.MaximumRetryNum)//עבר את מס' הנסיונות על פי ההגדרות
            {
                msg.Status = EOutBoxStatus.ROLLED_BACK_START;
                await deps.Db.SaveChangesAsync(stoppingToken);
                return await PerformRollbackAsync(deps, msg, stoppingToken, ERollbackReason.OT_RetryExceeded);
            }
            return MsgResolverService.Resolve(EMsgKey.Ob_Upload_Waiting_Retry);
            //return new LogicResult(true, $"failed to upload file to open text, waiting to retry");
        }


        private async Task<LogicResult> updateRequirementStatus(CancellationToken stoppingToken, OBAdditionalInfoOT add, IRequirementRepository _requirementRepository)
        {
            try
            {
                //מס' השורה של הדרישה בטבלת דרישות לא תקין
                if (add.RequirementId <= 0)
                    return MsgResolverService.Resolve(EMsgKey.Ob_RequirementId_Missing);
                //return new LogicResult(false, $"RequirementId is missing");

                if (add.RequirementInnerStatus == ERequirementInnerStatus.FreePayment)
                {
                    add.RequirementInnerStatus = ERequirementInnerStatus.SentToRequester;
                }

                //שינוי סטטוס הדרישה בהתאם לשינוי שבוצע בקונטקסט, כולל שמירת היסטורית סטטוס וחישובי עלויות אם צריך
                await _requirementRepository.UpdateRequirementStatusAsync(add.RequirementId, (byte)add.RequirementInnerStatus, _appSettings.UpdatingUser, stoppingToken);

                return MsgResolverService.Resolve(EMsgKey.Ob_UpdateRequirement_Success, add.RequirementId, add.RequirementInnerStatus);
                //return new LogicResult(true, $"Requirement {add.RequirementId} updated with status {add.RequirementInnerStatus}");
            }
            catch (Exception ex)
            {
                return MsgResolverService.Resolve(EMsgKey.Ob_UpdateRequirement_Failed, ex.Message);
                //return new LogicResult(false, $"UpdateRequirementStatus failed: {ex.Message}");
            }
        }


        private async Task<LogicResult> PerformRollbackAsync(ObDependencies deps, OutboxMessage msg, CancellationToken cancellationToken, ERollbackReason rollbackReason)
        {
            try
            {
                var context = new RollbackContext
                {
                    AppendToLastErrorMessage = true,
                    Msg = msg,
                    PerformedBy = "system=>PdfRequirementAssignment.OutboxProcessor",
                    Reason = rollbackReason
                };

                return await deps.RollbackService.RollbackAsync(context, cancellationToken);
            }
            catch (Exception ex)
            {
                msg.Status = EOutBoxStatus.ROLLED_BACK_FAILED;

                var exType = ex?.GetType().Name ?? "UnknownException";
                var hresult = ex?.HResult ?? 0;
                var reason = ex?.Message ?? "No message";
                var reasonShort = reason.Length > 1000 ? reason.Substring(0, 1000) + "..." : reason;

                msg.LastErrorMessage = string.IsNullOrWhiteSpace(msg.LastErrorMessage)
                    ? $"[{exType}|HResult={hresult}] {reasonShort}"
                    : msg.LastErrorMessage + $" | [{exType}|HResult={hresult}] {reasonShort}";

                _logger.LogError(ex, $"rollback failed msgId: {msg.Id}");
                return MsgResolverService.Resolve(EMsgKey.Ob_Rollback_Failed);
            }
        }
    }
}
