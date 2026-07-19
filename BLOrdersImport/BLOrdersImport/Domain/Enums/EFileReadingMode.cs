using System.ComponentModel;

namespace BLOrdersImport.Domain.Enums;

/// <summary>
/// מצבי קריאה אפשריים עבור בחירת שורות מתוך קובץ.
/// </summary>
public enum EFileReadingMode
{
    /// <summary>
    /// קריאת השורה הראשונה בלבד.
    /// </summary>
    [Description("שורה ראשונה בלבד")]
    FirstRowOnly = 1,

    /// <summary>
    /// קריאת השורה האחרונה בלבד.
    /// </summary>
    [Description("שורה אחרונה בלבד")]
    LastRowOnly = 2,

    /// <summary>
    /// קריאת כל השורות.
    /// </summary>
    [Description("את כל השורות")]
    AllRows = 3,

    /// <summary>
    /// קריאת כל השורות למעט השורה הראשונה.
    /// </summary>
    [Description("את כל השורות חוץ משורה ראשונה")]
    AllRowsExceptFirst = 4,

    /// <summary>
    /// קריאת כל השורות למעט השורה הראשונה והשורה האחרונה.
    /// </summary>
    [Description("את כל השורות חוץ משורה ראשונה ואחרונה")]
    AllRowsExceptFirstAndLast = 5
}
