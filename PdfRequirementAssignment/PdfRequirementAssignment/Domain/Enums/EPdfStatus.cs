namespace PdfRequirementAssignment.Domain.Enums
{

    /// <summary>
    /// סטטוס אפשרי עבור קובץ.
    /// </summary>
    public enum EPdfStatus : byte
    {
        NotHandled= 0,                   // לא טופל
        ToTransfer = 1,                 // להעברה
        ToDelete = 2,                   // למחיקה
        ReadyForNationalInsurance = 5,  // מוכן לביטוח לאומי
        ReadyForGovernment = 6,         // מוכן לממשלה
        ReadyForCourts = 7,             // מוכן לבתי משפט
        ReadyForCompanies = 8,          // מוכן לחברות
        ReadyForLawyers = 9,            // מוכן לעורכי דין
        ReadyForOpenText = 11           // מוכן לשליחה לאופןטקסט -OT
    }
}
