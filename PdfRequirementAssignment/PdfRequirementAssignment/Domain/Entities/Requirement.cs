using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Domain.Entities
{

    /// <summary>
    /// ישות שמייצגת דרישה במסד הנתונים.
    /// </summary>
    public class Requirement
    {
        public long RequirementID { get; set; }                  // מזהה הדרישה 
        public int UnitCode { get; set; }                        // קוד יחידה נותנת טיפול רפואי
        public byte PrintOptionCode { get; set; }                // אופן העברת הקובץ לדורש
        public string UpdateUser { get; set; }                   // משתמש מעדכן
        public ERequirementInnerStatus InnerStatus { get; set; }  // סטטוס פנימי של הדרישה
        public long OrderRowID { get; set; }                     // מס' בקשה אליה שייכת הדרישה
    }
}
