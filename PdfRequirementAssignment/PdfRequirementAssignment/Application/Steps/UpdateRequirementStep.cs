using Microsoft.EntityFrameworkCore;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure;

namespace PdfRequirementAssignment.Application.Steps
{
    public class UpdateRequirementStep : IProcessStep
    {
        private readonly AppDbContext _dbContext;// חיבור לבסיס הנתונים
        private readonly IRequirementRepository _requirementRepository; //פונק' גישה לבסיס הנתונים בנושא דרישות

        public UpdateRequirementStep(AppDbContext dbContext, IRequirementRepository requirementRepository)
        {
            _dbContext = dbContext;
            _requirementRepository = requirementRepository;
        }

        public async Task<LogicResult> ExecuteAsync(PdfContext context)
        {
            try
            {
                //מס' השורה של הדרישה בטבלת דרישות לא תקין
                if (context.RequirementId <= 0)
                    return new LogicResult(false, $"RequirementId is missing");

                if (context.RequirementInnerStatus == ERequirementInnerStatus.FreePayment)
                {
                    context.RequirementInnerStatus = ERequirementInnerStatus.SentToRequester;
                    context.UpdateUser = "AutoUpdate";
                }

                //שינוי סטטוס הדרישה בהתאם לשינוי שבוצע בקונטקסט, כולל שמירת היסטורית סטטוס וחישובי עלויות אם צריך
                await _requirementRepository.UpdateRequirementStatusAsync(context.RequirementId, (byte)context.RequirementInnerStatus, context.UpdateUser);

                return new LogicResult(true, $"Requirement {context.RequirementId} updated with status {context.RequirementInnerStatus}");
            }
            catch (Exception ex)
            {
                return new LogicResult(false, $"UpdateRequirementStatus failed: {ex.Message}");
            }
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
