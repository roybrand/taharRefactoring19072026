using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Domain.Entities;

namespace PdfRequirementAssignment.Application.Interfaces
{
    public interface IRollbackService
    {
        Task<LogicResult> RollbackAsync(RollbackContext context, CancellationToken cancellationToken = default);
        Task<LogicResult> ManualRollback(string pdfRowId, string userName);
    }
}
