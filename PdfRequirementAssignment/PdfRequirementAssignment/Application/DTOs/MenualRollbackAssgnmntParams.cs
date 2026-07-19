using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Application.DTOs
{

    public class MenualRollbackAssgnmntParams
    {
        public string PdfRowId { get; set; } //מזהה PDF בטבלה המיועד לביטול שיוך
        public string UserName { get; set; } //היוזר המפעיל את הביטול
        public string? Token { get; set; }    //עבור HandShake-בקרת כניסות
    }
}
