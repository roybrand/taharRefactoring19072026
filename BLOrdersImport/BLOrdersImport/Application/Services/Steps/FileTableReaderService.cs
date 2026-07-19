using System.Data;
using BLOrdersImport.Application.Interfaces.Services;
using BLOrdersImport.Application.Models;
using BLOrdersImport.Application.Services.MsgResult;
using BLOrdersImport.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace BLOrdersImport.Application.Services.Steps;

/// <summary>
/// קורא קבצי טקסט מופרדים וממיר את השורות שנבחרו ל-DataTable.
/// </summary>
public sealed class FileTableReaderService : IFileTableReaderService
{
    private readonly ILogger<FileTableReaderService> _logger;

    /// <summary>
    /// יוצר שירות קריאת קבצים.
    /// </summary>
    /// <param name="logger">לוגר עבור תהליך הקריאה וההמרה.</param>
    public FileTableReaderService(ILogger<FileTableReaderService> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// קורא קובץ טקסט מופרד, בוחר את השורות לפי מצב הקריאה, וממיר אותן ל-DataTable.
    /// </summary>
    /// <param name="filePath">נתיב מלא לקובץ.</param>
    /// <param name="separator">תו מפריד בין ערכים בשורה.</param>
    /// <param name="readingMode">מצב בחירת השורות מתוך הקובץ.</param>
    /// <param name="cancellationToken">טוקן לביטול הקריאה.</param>
    /// <returns>LogicResult המכיל DataTable במקרה הצלחה, או הודעת כישלון במקרה תקלה.</returns>
    public async Task<LogicResult<DataTable>> ReadFileToTableAsync(
        string filePath,
        char separator,
        EFileReadingMode readingMode,
        CancellationToken cancellationToken = default)
    {
        try
        {
            LogicResult? validationResult = ValidateReadRequest(filePath, readingMode);
            if (validationResult is not null)
            {
                return LogicResult<DataTable>.From(validationResult);
            }

            // הקבצים צפויים להיות קטנים, לכן קריאה מלאה לזיכרון שומרת את המימוש פשוט וברור.
            _logger.LogInformation("Reading file {FilePath} with mode {ReadingMode}.", filePath, readingMode);

            string[] lines = await File.ReadAllLinesAsync(filePath, cancellationToken);

            // בחירת השורות מופרדת מהמרת הטבלה כדי לאפשר שינוי עתידי של סיווג שורות.
            IEnumerable<string> selectedLines = SelectLinesByMode(lines, readingMode);
            DataTable table = ConvertLinesToTable(selectedLines, separator);

            LogicResult success = MsgResolverService.Resolve(EMsgKey.File_Read_Success, filePath, table.Rows.Count);
            _logger.LogInformation("{Message}", success.Message);

            return LogicResult<DataTable>.From(success, table);
        }
        catch (OperationCanceledException)
        {
            LogicResult result = MsgResolverService.Resolve(EMsgKey.File_Read_Canceled, filePath);
            _logger.LogInformation(
                "File read canceled. StatusCode: {StatusCode}, Message: {Message}, PrivateMessage: {PrivateMessage}",
                result.StatusCode,
                result.Message,
                result.PrivateMessage);

            return LogicResult<DataTable>.From(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while reading file {FilePath}.", filePath);
            return LogicResult<DataTable>.From(MsgResolverService.Resolve(EMsgKey.File_Read_Failed, filePath));
        }
    }

    /// <summary>
    /// בודק תנאי קלט בסיסיים לפני קריאת הקובץ.
    /// </summary>
    /// <param name="filePath">נתיב הקובץ לבדיקה.</param>
    /// <param name="readingMode">מצב הקריאה לבדיקה.</param>
    /// <returns>LogicResult במקרה כישלון ולידציה, אחרת null.</returns>
    private LogicResult? ValidateReadRequest(string filePath, EFileReadingMode readingMode)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return ResolveFailureAndLog(EMsgKey.File_Path_Required);
        }

        if (!File.Exists(filePath))
        {
            return ResolveFailureAndLog(EMsgKey.File_Not_Found, filePath);
        }

        if (!Enum.IsDefined(readingMode))
        {
            return ResolveFailureAndLog(EMsgKey.Unsupported_File_Reading_Mode, readingMode);
        }

        return null;
    }

    /// <summary>
    /// בוחר את השורות הרלוונטיות מתוך הקובץ לפי מצב הקריאה.
    /// </summary>
    /// <param name="lines">כל שורות הקובץ.</param>
    /// <param name="readingMode">מצב בחירת השורות.</param>
    /// <returns>אוסף השורות שיש להמיר לטבלה.</returns>
    private static IEnumerable<string> SelectLinesByMode(
        IReadOnlyList<string> lines,
        EFileReadingMode readingMode)
    {
        return readingMode switch
        {
            EFileReadingMode.FirstRowOnly => lines.Take(1),
            EFileReadingMode.LastRowOnly => lines.TakeLast(1),
            EFileReadingMode.AllRows => lines,
            EFileReadingMode.AllRowsExceptFirst => lines.Skip(1),
            EFileReadingMode.AllRowsExceptFirstAndLast => lines.Skip(1).Take(Math.Max(lines.Count - 2, 0)),
            _ => Enumerable.Empty<string>()
        };
    }

    /// <summary>
    /// ממיר אוסף שורות ל-DataTable.
    /// </summary>
    /// <param name="lines">השורות שנבחרו לקריאה.</param>
    /// <param name="separator">תו מפריד בין ערכים.</param>
    /// <returns>DataTable המכיל את ערכי השורות.</returns>
    private static DataTable ConvertLinesToTable(IEnumerable<string> lines, char separator)
    {
        var table = new DataTable();

        foreach (string line in lines)
        {
            string[] values = line.Split(separator);

            // מספר העמודות נקבע לפי השורה הארוכה ביותר בפועל.
            // זה משאיר את הקריאה גמישה גם אם יש שורות עם מספר עמודות שונה.
            EnsureColumnCount(table, values.Length);

            DataRow row = table.NewRow();
            for (int index = 0; index < values.Length; index++)
            {
                row[index] = values[index];
            }

            table.Rows.Add(row);
        }

        return table;
    }

    /// <summary>
    /// מוודא שלטבלה יש מספיק עמודות עבור השורה הנוכחית.
    /// </summary>
    /// <param name="table">הטבלה שאליה מוסיפים שורות.</param>
    /// <param name="columnCount">מספר העמודות הדרוש.</param>
    private static void EnsureColumnCount(DataTable table, int columnCount)
    {
        for (int index = table.Columns.Count; index < columnCount; index++)
        {
            table.Columns.Add($"Column{index + 1}", typeof(string));
        }
    }

    /// <summary>
    /// מפיק הודעת כישלון דרך MsgResolverService וכותב אותה ללוג.
    /// </summary>
    /// <param name="key">מפתח ההודעה.</param>
    /// <param name="args">פרמטרים להשלמת ההודעה.</param>
    /// <returns>LogicResult המתאר את הכישלון.</returns>
    private LogicResult ResolveFailureAndLog(EMsgKey key, params object?[] args)
    {
        LogicResult result = MsgResolverService.Resolve(key, args);
        _logger.LogInformation(
            "File read failed. MessageKey: {MessageKey}, StatusCode: {StatusCode}, Message: {Message}, PrivateMessage: {PrivateMessage}",
            key,
            result.StatusCode,
            result.Message,
            result.PrivateMessage);

        return result;
    }
}
