namespace BLOrdersImport.Application.Models;

/// <summary>
/// מייצג תוצאה של פעולה אפליקטיבית שאינה מחזירה אובייקט נתונים.
/// </summary>
/// <param name="Success">האם הפעולה הסתיימה בהצלחה.</param>
/// <param name="Message">הודעה ציבורית להצגה או החזרה לגורם קורא.</param>
/// <param name="IsPublicMessage">האם ההודעה מיועדת לחשיפה מחוץ למערכת.</param>
/// <param name="PrivateMessage">הודעה פנימית ללוגים או אבחון.</param>
/// <param name="StatusCode">קוד סטטוס לוגי של הפעולה.</param>
public sealed record LogicResult(
    bool Success,
    string Message = "",
    bool IsPublicMessage = false,
    string PrivateMessage = "",
    int StatusCode = 200)
{
    /// <summary>
    /// יוצר תוצאת הצלחה ללא אובייקט נתונים.
    /// </summary>
    /// <param name="message">הודעת הצלחה אופציונלית.</param>
    public static LogicResult Ok(string message = "")
    {
        return new LogicResult(
            Success: true,
            Message: message,
            IsPublicMessage: true);
    }

    /// <summary>
    /// יוצר תוצאת כישלון ללא זריקת exception.
    /// </summary>
    /// <param name="message">הודעה ציבורית.</param>
    /// <param name="isPublicMessage">האם ההודעה מותרת לחשיפה.</param>
    /// <param name="privateMessage">הודעה פנימית לאבחון.</param>
    /// <param name="statusCode">קוד סטטוס לוגי.</param>
    public static LogicResult Fail(
        string message = "",
        bool isPublicMessage = false,
        string privateMessage = "",
        int statusCode = 500)
    {
        return new LogicResult(
            Success: false,
            Message: message,
            IsPublicMessage: isPublicMessage,
            PrivateMessage: privateMessage,
            StatusCode: statusCode);
    }
}

/// <summary>
/// מייצג תוצאה של פעולה אפליקטיבית המחזירה אובייקט נתונים.
/// </summary>
/// <typeparam name="T">סוג אובייקט הנתונים המוחזר.</typeparam>
/// <param name="Success">האם הפעולה הסתיימה בהצלחה.</param>
/// <param name="Data">אובייקט הנתונים המוחזר במקרה הצלחה.</param>
/// <param name="Message">הודעה ציבורית להצגה או החזרה לגורם קורא.</param>
/// <param name="IsPublicMessage">האם ההודעה מיועדת לחשיפה מחוץ למערכת.</param>
/// <param name="PrivateMessage">הודעה פנימית ללוגים או אבחון.</param>
/// <param name="StatusCode">קוד סטטוס לוגי של הפעולה.</param>
public sealed record LogicResult<T>(
    bool Success,
    T? Data = default,
    string Message = "",
    bool IsPublicMessage = false,
    string PrivateMessage = "",
    int StatusCode = 200)
{
    /// <summary>
    /// יוצר תוצאת הצלחה הכוללת אובייקט נתונים.
    /// </summary>
    /// <param name="data">אובייקט הנתונים המוחזר.</param>
    /// <param name="message">הודעת הצלחה אופציונלית.</param>
    /// <param name="isPublicMessage">האם ההודעה מותרת לחשיפה.</param>
    public static LogicResult<T> Ok(
        T data,
        string message = "",
        bool isPublicMessage = false)
    {
        return new LogicResult<T>(
            Success: true,
            Data: data,
            Message: message,
            IsPublicMessage: isPublicMessage);
    }

    /// <summary>
    /// יוצר תוצאה עם נתונים מתוך LogicResult קיים.
    /// </summary>
    /// <param name="result">תוצאת המקור שממנה מועתקים הסטטוס וההודעות.</param>
    /// <param name="data">אובייקט נתונים אופציונלי.</param>
    public static LogicResult<T> From(LogicResult result, T? data = default)
    {
        return new LogicResult<T>(
            Success: result.Success,
            Data: data,
            Message: result.Message,
            IsPublicMessage: result.IsPublicMessage,
            PrivateMessage: result.PrivateMessage,
            StatusCode: result.StatusCode);
    }
}
