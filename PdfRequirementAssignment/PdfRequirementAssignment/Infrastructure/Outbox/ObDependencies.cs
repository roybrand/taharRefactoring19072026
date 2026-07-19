using PdfRequirementAssignment.Application.Interfaces;

namespace PdfRequirementAssignment.Infrastructure.Outbox
{
    internal sealed class ObDependencies
    {        
        public AppDbContext Db { get; init; } = null!;                                  //בסיס הנתונים
        public IOpenTextService OpenTextService { get; init; } = null!;                 //שירות אופןטקסט 
        public IPdfFileRepository PdfRepository { get; init; } = null!;                 
        public IRequirementRepository RequirementRepository { get; init; } = null!;     //פונק' גישה לבסיס הנתונים בנושא דרישות
        public IOutBoxRepository OutboxRepository { get; init; } = null!;               
        public IRollbackService RollbackService { get; init; } = null!; 
    }
}
