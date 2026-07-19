namespace PdfRequirementAssignment.Infrastructure.Configuration
{

    /// <summary>
    /// הגדרות כלליות של האפליקציה.
    /// </summary>
    public class AppSettings
    {
        public string SystemName { get; set; } = string.Empty;        // שם המערכת
        public string ApplicationUser { get; set; } = string.Empty;   // משתמש המערכת
        public string UpdatingUser { get; set; }
    }
}
