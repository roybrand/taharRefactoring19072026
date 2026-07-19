using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Application.DTOs
{
    public class RollbackContext
    {
        public ERollbackReason Reason { get; set; } = ERollbackReason.OT_RetryExceeded;

        public string PerformedBy { get; set; } = "System";        

        public bool AppendToLastErrorMessage { get; set; } = true;

        public OutboxMessage? Msg { get; set; } = null;        

    }
}
