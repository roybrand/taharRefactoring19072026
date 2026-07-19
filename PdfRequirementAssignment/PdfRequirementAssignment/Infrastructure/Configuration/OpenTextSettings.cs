namespace PdfRequirementAssignment.Infrastructure.Configuration
{

    // <summary>
    /// הגדרות עבור שירות OpenText.
    /// </summary>
    public class OpenTextSettings
    {
        public int DemographyAppCode { get; set; }                // הקוד של תער לשימוש במערכת דמוגרפיה
        public string OpenTextUrl { get; set; } = string.Empty;   // כתובת השירות של אופןטקסט
        public int MaximumRetryNum { get; set; }                  // מקסימום מס' נסיונות פניה מתוך מערכת שיוך אוטומטית תער
        public DateTime LastUpdateMaximumRetry { get; set; }      // תאריך עדכון אחרון של מקסימום מס' נסיונות-על מנת לא לבצע נסיונות על שורות ישנות בעת שינוי
    }
}
