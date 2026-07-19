using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Domain.Entities
{

    /// <summary>
    /// ישות שמייצגת קובץ במסד הנתונים.
    /// </summary>
    public class PdfFile
    {
        public long RowID { get; set; }                             // מזהה השורה
        public string PdfFilepath { get; set; } = string.Empty;     // נתיב הקובץ
        public EPdfStatus PDFStatus { get; set; }                   // סטטוס הקובץ
        public short RequesterType { get; set; }                    // סוג המבקש
        public long? OT_GUID { get; set; } = 0;                     // מזהה באופן טקסט
        public string? OTFileName { get; set; } = string.Empty;     // שם הקובץ באופןטקטס
        public long? RequirementID { get; set; } = -1;              // מזהה דרישה
        public int? PageCount { get; set; }                         // מס' דפים בקובץ PDF
        public int? ClinicCode { get; set; }                        // קוד מרפאה כפי שמופיע בטבלת הקבצים   
    }
}

