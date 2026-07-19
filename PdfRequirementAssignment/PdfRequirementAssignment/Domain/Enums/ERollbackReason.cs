namespace PdfRequirementAssignment.Domain.Enums
{
    public enum ERollbackReason
    {
        OT_RetryExceeded=0,
        ManualCancel=1,
        ValidationFailure=2,
        FileMissing=3,
        OpenTextFailure=4,
        OldSagaMsg=5
    }

}
