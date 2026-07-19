using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Application.Interfaces
{

    /// <summary>
    /// ממשק לריפוזיטורי של קבצי PDF. 
    /// גישה לבסיס הנתונים בקשר לקבצים
    /// </summary>
    public interface IPdfFileRepository
    {
        /// <summary>
        /// מקבל מזהה קובץ ומחזיר אוביקט של פרטי הקובץ
        /// </summary>
        /// <param name="id">מזהה הקובץ</param>
        /// <returns>מחזירה אוביקט של פרטי הקובץ</returns>
        Task<PdfFile?> GetById(long id);

        /// <summary>
        /// מעדכנת את עמודות בבסיס הנתונים בטבלת הקבצים אסינכרונית
        /// </summary>
        /// <param name="pdfRowId">מזהה הקובץ</param>
        /// <param name="fieldsToUpdate">שם העמודה והערך לעדכון</param>
        /// <param name="cancellationToken">אסימון לביטול הפעולה האסינכרונית בעצירת האפליקציה</param>
        /// <returns>מחזירה אוביקט המסמל את הצלחת העדכון בבסיס הנתונים </returns>
        Task UpdateFieldsByIdAsync(long pdfRowId, Dictionary<string, object> fieldsToUpdate, CancellationToken cancellationToken = default);

        /// <summary>
        /// עדכון מס' דרישה על קובץ בטבלת הקבצים 
        /// + שינוי סטטוס, מזהה אישר קשר, ת. עדכון, סוג קובץ, פרטי המבקש, קוד מרפאה, תחום רפואי ועוד
        /// </summary>
        /// <param name="rowId">מזהה קובץ בטבלת הקבצים</param>
        /// <param name="requirementId">מזהה דרישה</param>
        /// <param name="pdfStatus">מזהה סטטוס קובץ</param>
        /// <returns>מחזירה אוביקט המכיל את מס' השורות שעודכנו</returns>
        Task<int?> AssignPdfToRqrmnt(long rowId, long requirementId, int pdfStatus);

        /// <summary>
        /// לאחר שיוך לדרישה PDF שליפת 
        /// </summary>
        /// <param name="rowId">מזהה קובץ בטבלת קבצים</param>
        /// <param name="requirementId">מזהה דרישה בטבלת דרישות</param>        
        /// <returns>מחזירה אוביקט המכילה רשימה אם אלמנט אחד במקסימום המיצג את השורה של הקובץ המשויך בטבלת קבצים עם פרטים מטבלת דרישות</returns>
        Task<OTProcedureRowRecord?> GetAssinedPdfWithRqrmnt(long rowId, long requirementId);
    }
}
