namespace PdfRequirementAssignment.Infrastructure.Configuration
{

    /// <summary>
    /// הגדרות נתיבי קבצים עבור תהליך העברת קבצים.
    /// </summary>
    public class PdfSettings
    {
        public string SourcePath { get; set; } = string.Empty;  //נתיב מקור
        public string TargetOtPath { get; set; } = string.Empty;//נתיב יעד לאופןטקסט - ארכיב
        public string TargetBlPath { get; set; } = string.Empty;//נתיב יעד לכספת ביטוח לאומי
    }
}
