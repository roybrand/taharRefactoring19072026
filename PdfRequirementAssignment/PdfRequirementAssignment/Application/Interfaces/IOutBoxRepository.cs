using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Application.Interfaces
{
    public interface IOutBoxRepository
    {
        /// <summary>
        /// מחזירה 10 שורות מטבלת אאוטבוקס ונועלת אותם לעריכה
        /// </summary>        
        /// <returns>מחזירה רשימה של אוביקטים מסוג אאוטבוקס המייצגת 10 שורות נעולות</returns>
        Task<List<OutboxMessage>> GetTop10PendiongRowsAndLock(CancellationToken stoppingToken);

        /// <summary>
        /// .נתון PDF עבור מזהה PDF האחרונה של תהליך שיוך Outbox מחזירה את הודעת ה־
        /// </summary>
        /// <param name="pdfRowId">
        /// . Outbox שבעבורה מחפשים הודעת PDF מזהה רשומת ה־
        /// </param>
        /// <param name="stoppingToken">
        /// . טוקן לביטול הפעולה
        /// </param>
        /// <returns>
        /// , PDF האחרונה שנמצאה עבור ה־ Outbox הודעת ה־
        /// . אם לא נמצאה הודעה מתאימה null או
        /// </returns>
        Task<OutboxMessage?> GetLastAssignPdfMsgByPdfRowIdAsync(
            string pdfRowId,
            CancellationToken stoppingToken = default);
    }
}
