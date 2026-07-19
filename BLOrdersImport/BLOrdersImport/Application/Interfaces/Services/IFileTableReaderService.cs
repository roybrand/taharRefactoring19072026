using System.Data;
using BLOrdersImport.Application.Models;
using BLOrdersImport.Domain.Enums;

namespace BLOrdersImport.Application.Interfaces.Services;

/// <summary>
/// חוזה לשירות שקורא קובץ טקסט מופרד ומחזיר אותו כטבלה.
/// </summary>
public interface IFileTableReaderService
{
    /// <summary>
    /// קורא קובץ לפי מצב הקריאה המבוקש וממיר את השורות שנבחרו ל-DataTable.
    /// </summary>
    /// <param name="filePath">נתיב מלא לקובץ לקריאה.</param>
    /// <param name="separator">תו מפריד בין עמודות.</param>
    /// <param name="readingMode">מצב קריאת השורות מתוך הקובץ.</param>
    /// <param name="cancellationToken">טוקן לביטול הפעולה.</param>
    /// <returns>LogicResult המכיל DataTable במקרה הצלחה, או פרטי שגיאה במקרה כישלון.</returns>
    Task<LogicResult<DataTable>> ReadFileToTableAsync(
        string filePath,
        char separator,
        EFileReadingMode readingMode,
        CancellationToken cancellationToken = default);
}
