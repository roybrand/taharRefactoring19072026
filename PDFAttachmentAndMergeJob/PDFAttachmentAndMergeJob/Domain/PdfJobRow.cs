using PDFAttachmentAndMergeJob.Domain;
using System;
using System.ComponentModel.DataAnnotations;

namespace PDFAttachmentAndMergeJob.Domain;

public sealed class PdfJobRow

{
    [Key]
    public long PDFRowID { get; set; }
    public byte CheckDigit { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string Asmachta { get; set; }
    public long ClientId { get; set; }
    public Int16 RequesterGroup { get; set; } 
    public int RequestNumber { get; set; }
    public int RequestYear { get; set; }
    public int RequirementNumber { get; set; }
    public int RequesterCode { get; set; }
    public long RequirementId { get; set; }
    public byte PdfStatus { get; set; }
}
