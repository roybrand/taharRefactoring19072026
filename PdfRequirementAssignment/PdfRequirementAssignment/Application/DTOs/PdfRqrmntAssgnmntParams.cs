using Microsoft.AspNetCore.Mvc;

namespace PdfRequirementAssignment.Application.DTOs
{
    public class PdfRqrmntAssgnmntParams
    {
        public long RequirementId { get; set; }      //מזהה דרישה
        public long PdfId { get; set; }      //מזהה PDF 
        public string Token { get; set; } = string.Empty;//עבור HandShake-בקרת כניסות
        public byte InnerStatus { get; set; } //סטטוס דרישה 
    }
}
