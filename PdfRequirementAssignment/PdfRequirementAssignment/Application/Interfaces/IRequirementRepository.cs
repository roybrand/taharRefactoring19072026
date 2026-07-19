using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Application.Interfaces
{

    /// <summary>
    /// ממשק לריפוזיטורי של דרישות.
    /// שכבת ביניים לגישה לבסיס הנתונים בנושא דרישות
    /// </summary>
    public interface IRequirementRepository
    {
        /// <summary>
        /// מקבל מזהה דרישה ומחזיר אוביקט של פרטי הדרישה
        /// </summary>
        /// <param name="id">מזהה הדרישה</param>
        /// <returns>מחזירה אוביקט של פרטי הדרישה</returns>
        Task<Requirement?> GetById(long id);

        /// <summary>
        /// שינוי סטטוס פנימי לדרישה בהתאם לפרמטר שנשלח, כולל שמירת היסטורית הסטטוס וחישובי עלויות אם צריך
        /// </summary>
        /// <param name="requirementId">מזהה דרישה</param>
        /// <param name="requirementInnerStatus">מזהה סטטוס פנימי חדש לעדכון</param>
        /// <param name="updateUser">שם משתמש מעדכן</param>
        /// <returns>מחזירה אוביקט המכיל את מס' השורות שעודכנו</returns>
        Task<int?> UpdateRequirementStatusAsync(long requirementId, byte requirementInnerStatus, string updateUser,CancellationToken cancellationToken = default);

    }
}
