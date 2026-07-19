using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Application.Interfaces
{

    /// <summary>
    /// ממשק לצעד בתהליך ה-Saga.
    /// </summary>
    public interface IProcessStep
    {
        /// <summary>
        /// הפעילות שתתבצע בצעד
        /// </summary>
        /// <param name="context">פרטי הקובץ</param>
        /// <returns>האם הצליח והודעת נלווית</returns>
        Task<LogicResult> ExecuteAsync(PdfContext context);
        /// <summary>
        /// החזרת הפעולה אחורה אם יש צורך
        /// לפעולות בבסיס הנתונים אין צורך ברול-בק מכיוון שהם נכתבים בסוף הטרנזקציה
        /// כך אם הטרנזקציה לא הסתיימה בהצלחה הם לא יכתבו 
        /// </summary>
        /// <param name="context">פרטי הקובץ לשיוך</param>
        /// <returns>האם הרול-בק הסתיים בהצלחה</returns>
        Task RollbackAsync(PdfContext context);
    }

    

    /// <summary>
    /// תוצאה של צעד בתהליך.
    /// </summary>
    public record LogicResult(bool success,string message="",bool isPublicMsg=false, string privateMsg="",int statusCode = 200);
    
}
