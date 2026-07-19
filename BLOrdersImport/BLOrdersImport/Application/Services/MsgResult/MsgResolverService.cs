using BLOrdersImport.Application.Models;
using BLOrdersImport.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace BLOrdersImport.Application.Services.MsgResult;

/// <summary>
/// ממיר מפתחות הודעה לאובייקטי LogicResult.
/// </summary>
public static class MsgResolverService
{
    private static ILogger _logger = NullLogger.Instance;
    private static readonly Dictionary<EMsgKey, Func<object?[], LogicResult>> Map = new();

    /// <summary>
    /// מאתחל לוגר פנימי עבור שירות ההודעות.
    /// </summary>
    /// <param name="loggerFactory">מפעל הלוגרים של ה-Host.</param>
    public static void Init(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger(nameof(MsgResolverService));
    }

    /// <summary>
    /// רושם פונקציית יצירת הודעה עבור מפתח הודעה.
    /// </summary>
    /// <param name="key">מפתח ההודעה.</param>
    /// <param name="generator">פונקציה שמייצרת LogicResult עבור המפתח.</param>
    public static void Add(EMsgKey key, Func<object?[], LogicResult> generator)
    {
        Map[key] = generator;
    }

    /// <summary>
    /// מחזיר LogicResult לפי מפתח הודעה ופרמטרים דינמיים.
    /// </summary>
    /// <param name="key">מפתח ההודעה.</param>
    /// <param name="args">פרמטרים להשלמת תוכן ההודעה.</param>
    public static LogicResult Resolve(EMsgKey key, params object?[] args)
    {
        if (Map.TryGetValue(key, out Func<object?[], LogicResult>? generator))
        {
            return generator(args);
        }

        _logger.LogError("Message key was not found: {MessageKey}", key);

        return new LogicResult(
            Success: false,
            Message: "אירעה שגיאת מערכת. פנה לתמיכה.",
            IsPublicMessage: true,
            PrivateMessage: $"Message key was not found: {key}",
            StatusCode: 500);
    }
}
