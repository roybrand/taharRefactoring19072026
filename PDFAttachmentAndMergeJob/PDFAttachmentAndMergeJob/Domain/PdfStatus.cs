namespace PDFAttachmentAndMergeJob.Domain;
public enum PdfStatus
{
    NotHandled = 0,
    ToTransfer = 1,
    ToDelete = 2,
    Transferred = 3,
    Deleted = 4,
    Ready_BituachLeumi = 5,
    Ready_MorGovernment = 6,
    Ready_MorCourt = 7,
    Ready_MorPolice = 10,
    Ready_OT = 11,
    Ready_MorOnline = 12,
    SentSuccessfully = 13,
    Ready_MorInstitution = 14,
    GeneralError = 100,
    WrongDistrictCode = 101,
    WrongUnitCode = 102,
    NoRequestsForTZ = 103,
    NoOpenRequirements = 104,
    TransferPausedToMor = 105
}