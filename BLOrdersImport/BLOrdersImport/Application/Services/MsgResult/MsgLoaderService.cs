using BLOrdersImport.Application.Models;
using BLOrdersImport.Domain.Enums;

namespace BLOrdersImport.Application.Services.MsgResult;

/// <summary>
/// טוען את הודעות האפליקציה אל שירות ה-Resolver.
/// </summary>
public static class MsgLoaderService
{
    private static int _loaded;

    /// <summary>
    /// טוען את כל מיפויי ההודעות פעם אחת בלבד.
    /// </summary>
    public static void Load()
    {
        if (Interlocked.Exchange(ref _loaded, 1) == 1)
        {
            return;
        }

        // =====================================================================
        #region FileTableReaderService
        // =====================================================================

        #region SUCCESS
        MsgResolverService.Add(EMsgKey.File_Read_Success, args =>
            new LogicResult(
                Success: true,
                Message: $"הקובץ {args[0]} הומר לטבלה עם {args[1]} שורות.",
                IsPublicMessage: false,
                StatusCode: 200));
        #endregion

        #region FAILURE
        MsgResolverService.Add(EMsgKey.File_Path_Required, _ =>
            new LogicResult(
                Success: false,
                Message: "נתיב הקובץ הוא שדה חובה.",
                IsPublicMessage: true,
                PrivateMessage: "File path is empty.",
                StatusCode: 422));

        MsgResolverService.Add(EMsgKey.File_Not_Found, args =>
            new LogicResult(
                Success: false,
                Message: "הקובץ לא נמצא.",
                IsPublicMessage: true,
                PrivateMessage: $"File was not found. Path: {args[0]}",
                StatusCode: 404));

        MsgResolverService.Add(EMsgKey.File_Read_Failed, args =>
            new LogicResult(
                Success: false,
                Message: $"קריאת הקובץ לטבלה נכשלה. נתיב: {args[0]}",
                IsPublicMessage: false,
                PrivateMessage: $"Failed to read file to table. Path: {args[0]}",
                StatusCode: 500));

        MsgResolverService.Add(EMsgKey.File_Read_Canceled, args =>
            new LogicResult(
                Success: false,
                Message: "קריאת הקובץ בוטלה.",
                IsPublicMessage: true,
                PrivateMessage: $"File read was canceled. Path: {args[0]}",
                StatusCode: 499));

        MsgResolverService.Add(EMsgKey.Unsupported_File_Reading_Mode, args =>
            new LogicResult(
                Success: false,
                Message: "מצב קריאת הקובץ אינו נתמך.",
                IsPublicMessage: true,
                PrivateMessage: $"Unsupported file reading mode: {args[0]}",
                StatusCode: 422));
        #endregion

        #endregion
        // =====================================================================



        // =====================================================================
        #region OrdersFileValidationService
        // =====================================================================

        #region SUCCESS
        MsgResolverService.Add(EMsgKey.Orders_File_Validation_Success, args =>
            new LogicResult(
                Success: true,
                Message: $"הקובץ {args[0]} עבר בדיקות סף עם {args[1]} רשומות.",
                IsPublicMessage: false,
                StatusCode: 200));
        #endregion

        #region FAILURE
        MsgResolverService.Add(EMsgKey.Orders_File_Duplicate, args =>
            new LogicResult(
                Success: false,
                Message: "הקובץ כבר נקלט בעבר ולכן הטעינה נחסמה.",
                IsPublicMessage: true,
                PrivateMessage: $"Duplicate orders file. FileName: {args[0]}",
                StatusCode: 409));

        MsgResolverService.Add(EMsgKey.Orders_File_Header_Missing, args =>
            new LogicResult(
                Success: false,
                Message: "שורת הכותרת בקובץ חסרה או אינה במיקום המוגדר.",
                IsPublicMessage: true,
                PrivateMessage: $"Orders file header is missing. FileName: {args[0]}, HeaderLineIndex: {args[1]}",
                StatusCode: 422));

        MsgResolverService.Add(EMsgKey.Orders_File_Header_Record_Count_Invalid, args =>
            new LogicResult(
                Success: false,
                Message: "כמות הרשומות בשורת הכותרת אינה תקינה.",
                IsPublicMessage: true,
                PrivateMessage: $"Invalid header record count. FileName: {args[0]}, HeaderRecordCountColumnIndex: {args[1]}",
                StatusCode: 422));

        MsgResolverService.Add(EMsgKey.Orders_File_Record_Count_Mismatch, args =>
            new LogicResult(
                Success: false,
                Message: "כמות הרשומות בקובץ אינה תואמת לכמות שצוינה בשורת הכותרת.",
                IsPublicMessage: true,
                PrivateMessage: $"Orders file record count mismatch. FileName: {args[0]}, Expected: {args[1]}, Actual: {args[2]}",
                StatusCode: 422));

        MsgResolverService.Add(EMsgKey.Orders_File_Validation_Failed, args =>
            new LogicResult(
                Success: false,
                Message: "בדיקות הסף לקובץ ההזמנות נכשלו.",
                IsPublicMessage: false,
                PrivateMessage: $"Unexpected failure while validating orders file. Path: {args[0]}",
                StatusCode: 500));
        #endregion

        #endregion
        // =====================================================================



        // =====================================================================
        #region systemExceptions
        // =====================================================================

        #region FAILURE
        MsgResolverService.Add(EMsgKey.System_Error_Public, _ =>
            new LogicResult(
                Success: false,
                Message: "אירעה שגיאת מערכת. פנה לתמיכה.",
                IsPublicMessage: true,
                StatusCode: 500));

        MsgResolverService.Add(EMsgKey.Message_Key_Not_Found, args =>
            new LogicResult(
                Success: false,
                Message: "אירעה שגיאת מערכת. פנה לתמיכה.",
                IsPublicMessage: true,
                PrivateMessage: $"Message key was not found: {args[0]}",
                StatusCode: 500));
        #endregion

        #endregion
        // =====================================================================
    }
}
