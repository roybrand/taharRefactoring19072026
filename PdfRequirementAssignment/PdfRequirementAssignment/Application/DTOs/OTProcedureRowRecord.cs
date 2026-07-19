using Microsoft.EntityFrameworkCore;

namespace PdfRequirementAssignment.Application.DTOs
{

    /// <summary>
    /// מיצג רשומת נתוני קובץ המשויך לדרישה
    /// spGetMedDocPDFToOT הרשומה חוזרת מהפרוצדורה 
    /// outBox והמידע ישמש לכתיבה לטבלת ה
    /// </summary>
    [Keyless]
    public record OTProcedureRowRecord(
         string SourceTableName,            // ערך קבוע מהפרוצדורה Tbl_PDFlist - טבלת המקור למידע
         long RowID,                        // מזהה קובץ בטבלת קבצים
         long RequestID,                    // מזהה דרישה אליה מקושר הקובץ
         long TZnumber,                     // מס' זהות פציינט
         byte SifratBikoret,                // ספרת ביקורת למס' זהות פציינט
         string FirstName,                  // שם פרטי
         string LastName,                   // שם משפחה
         int Discipline,                    // מזהה סוג פעילות - הספרה אחת =רפואי, הספרה שתיים =אדמיניסטרטיבי
         int MedProfession,                 // תחום רפואי
         long LetterTypeGroup,              // מזהה סוג קובץ - תמיד 14
         byte isHTMLConvert,                // האם מומר לHTML
         string LetterGroupDesc,            // תיאור  סוג קובץ
         int ClinicCode,                    // תיאור סוג קובץ - תמיד סיכום תיק רפואי לצד ג'
         string ClinicName,                 // שם מרפאה
         string HTMLBODY,                   // תוכן עבור קבצי HTML
         string FullTZNumber,               // מס' זהות פציינט מלא
         string OTFileName,                 // שם קובץ באופןטקסט
         int isProtected,                   // חסוי
         DateTime FileCreateDate,           // תאריך יצירת קובץ
         int RequestNumber                  // מס' בקשה
    );
}
