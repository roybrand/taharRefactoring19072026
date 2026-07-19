using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Domain.Entities
{
    public class OBAdditionalInfoOT
    {
        public string OriginalFilePath { get; set; } = string.Empty;        // נתיב מקורי לקובץ
        public string DbOriginalFilePath { get; set; } = string.Empty;      // נתיב מקורי לקובץ בבסיס הנתונים
        public string FilePath { get; set; } = string.Empty;                // נתיב נוכחי
        public long PdfRowId { get; set; }                                  // מזהה שורה בטבלת הקבצים עליה מתבצעת הפעולה
        public long RequirementId { get; set; }                             // מזהה דרישה        
        public ERequirementInnerStatus RequirementInnerStatus { get; set; } // סטטוס פנימי לדרישה
        public string sagaMsgGuid { get; set; } = string.Empty;             // מזהה גייד המוכנס להודעה על תחילת תהליך לקובץ
        public int? ClinicCode { get; set; }                                // קוד מרפאה כפי שמופיע בטבלת הקבצים לפני השיוך 
        public string OpenTextUploadUrl { get; set; } = string.Empty;       // הכתובת אליה הועלה הקובץ באופן טקסט
        public string OtGuid { get; set; } = string.Empty;                  // מזהה הקובץ במערכת אופןטקטסט כפי שהחזירה לאחר העלאה
        public string OpenTextExternalGuid { get; set; } = string.Empty;    // מזהה חיצוני יחודי שנשלח ל-OpenText
        public string OpenTextFileName { get; set; } = string.Empty;        // שם הקובץ שנשלח ונשמר מול OpenText
    }
}
