using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Application.Interfaces
{
    public interface ISagaRunner
    {

        /// <summary>
        /// מריץ את כל הצעדים פעולות בסיס הנתונים מתבצעות בטרנזקציה אחת, במקרה של כשלון-Rollback.
        /// </summary>
        /// <param name="context">המידע המועבר לכל אחד מהצעדים</param>
        /// <returns>True אם הצליח את כל הצעדים, אחרת False</returns>
        Task<LogicResult> RunAsync(PdfContext context);
    }
}
