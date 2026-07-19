using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for PdfRqrmntAssgnmntParams
/// </summary>
public class PdfRqrmntAssgnmntParams
{    
    public long RequirementId { get; set; }
    public long PdfId { get; set; }
    public string Token { get; set; }
    public byte InnerStatus { get; set; } //סטטוס דרישה 
}