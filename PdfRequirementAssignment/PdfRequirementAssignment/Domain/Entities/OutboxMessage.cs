using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Domain.Entities
{
    public class OutboxMessage
    {
        public long Id { get; set; }                    //מזהה שורה
        public DateTime CreatedAt { get; set; }         //תאריך וזמן יצירה
        public string? Type { get; set; }                //כינוי לתהליך-צעד עבורו מתבצעת הבדיקה
        public string? Payload { get; set; }             //המידע שנשלח לתהליך עבורו מתבצעת השמירה והדגימה
        public bool Processed { get; set; }             //התהליך בוצע
        public DateTime? ProcessedAt { get; set; }      //זמן הסיום              
        public EOutBoxStatus Status { get; set; } = EOutBoxStatus.PENDING; //סטטוס תהליך 
        public int RetryCount { get; set; } = 0;        // מס' נסיונות לביצוע הפעולה
        public string? LastErrorMessage { get; set; }    // הודעת שגיאה אחרונה
        public string? AdditionalInfo { get; set; }      // מידע נוסף אחרי סריאליזציה
    }
}
