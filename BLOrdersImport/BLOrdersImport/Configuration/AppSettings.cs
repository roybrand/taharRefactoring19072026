namespace BLOrdersImport.Configuration;

/// <summary>
/// הגדרות כלליות של האפליקציה.
/// </summary>
public sealed class AppSettings
{
    /// <summary>
    /// הגדרות בדיקות סף לקובץ הזמנות.
    /// </summary>
    public OrdersFileValidationSettings OrdersFileValidation { get; set; } = new();
}
