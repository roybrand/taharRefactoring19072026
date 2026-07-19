using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using System.Reflection;

namespace PdfRequirementAssignment.Application.Steps
{

    /// <summary>
    /// צעד בתהליך שמבצע ולידציה על נתוני הדרישה והקובץ
    /// </summary>
    public class ValidationFieldsStep : IProcessStep
    {
        private readonly ILogger<MoveFileStep> _logger;          // לוגים

        public ValidationFieldsStep(ILogger<MoveFileStep> logger)
        {
            _logger = logger;
        }

        /// <summary>
        /// בודק תקינות מזהים וסטטוס הדרישה.
        /// </summary>
        /// <param name="context">קונטקסט התהליך</param>
        /// <returns>תוצאה עם הודעת הצלחה או כישלון</returns>
        public async Task<LogicResult> ExecuteAsync(PdfContext context)
        {
            // בדיקה שמזהי הדרישה והקובץ תקינים
            context.ValidationPassed = context.RowId > 0 && context.RequirementId > 0;//מזהה הקובץ והדרישה גדולים מאפס
            _logger.LogInformation("ValidationPassed - pdfRowId & requirementId is greater than zero: " + context.ValidationPassed);

            if (context.RequestGroup == ERequestGroup.NationalInsurance)//גורם מבקש = ביטוח לאומי
            {
                _logger.LogInformation("ValidationPassed - NationalInsurance");
                var excludedStatuses = new[]//סטטוסים תקינים עבור המשך התהליך
                {
                    ERequirementInnerStatus.FileOrInformationArrived,//4
                    ERequirementInnerStatus.PaidInFull,              //7
                    ERequirementInnerStatus.FreePayment,             //13
                    ERequirementInnerStatus.PaymentRequestSent,      //5
                    ERequirementInnerStatus.AwaitingTransfer         //109
                };

                if (!excludedStatuses.Contains(context.RequirementInnerStatus))//הסטטוס הפנימי של הדרישה אינו אחד מהמוכרים להמשך התהליך
                {
                    _logger.LogInformation("ValidationPassed - wrong status for NationalInsurance: " + context.RequirementInnerStatus);
                    context.ValidationPassed = false;
                    return MsgResolverService.Resolve(EMsgKey.Val_Missing_Inner_Status, context.RequirementInnerStatus, context.RequirementId);
                    //return new LogicResult(false, $"RequirementInnerStatus {context.RequirementInnerStatus} is missing for RequirementId {context.RequirementId}");
                }
            }
            else //גורם מבקש != ביטוח לאומי
            {
                _logger.LogInformation($"ValidationPassed != NationalInsurance: {context.RequestGroup.ToString()}");

                if (context.RequirementInnerStatus != ERequirementInnerStatus.FilePrintedInMor)
                {
                    _logger.LogInformation($"ValidationPassed RequirementInnerStatus != ERequirementInnerStatus.FilePrintedInMor: {context.RequirementInnerStatus.ToString()}");
                    context.ValidationPassed = false;
                }
            }
            return MsgResolverService.Resolve(Enum.Parse<EMsgKey>("Val_Passed_" + context.ValidationPassed.ToString()), context.ValidationPassed);
            //return new LogicResult(context.ValidationPassed, $"Validations passed is {context.ValidationPassed}");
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
