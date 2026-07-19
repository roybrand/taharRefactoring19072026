namespace PdfRequirementAssignment.Domain.Enums
{

    /// <summary>
    /// סטטוס פנימי אפשרי עבור דרישה.
    /// </summary>

    public enum ERequirementInnerStatus : byte
    {
        FileOrInformationArrived = 4,     // תיק מידע הגיע
        PaymentRequestSent = 5,           // נשלחה דרישת תשלום
        PaidInFull = 7,                   // שולם מלא
        FreePayment = 13,                 // ללא תשלום
        SentToRequester = 100,            // נשלח לגורם המבקש
        FilePrintedInMor = 105,           //תיק הודפס במור
        AwaitingTransfer = 109,           // ממתין להעברה
        SentToUnit = 2,                   // נשלחה בקשה ליחידה
        Unknown = 0                       // לא ידוע - התהליך לא יודע לטפל בסטטוס זה
    }


    /// <summary>
    /// Extensions class for safe convert from byte to ERequirementInnerStatus
    /// </summary>
    public static class RequirementInnerStatusExtensions
    {
        public static ERequirementInnerStatus ConvertByteToRequirementInnerStatus(this byte val)
        {
            var status = (ERequirementInnerStatus)val;

            return Enum.IsDefined(typeof(ERequirementInnerStatus), status)
                ? status
                : ERequirementInnerStatus.Unknown;
        }


        public static byte ToByte(this ERequirementInnerStatus status)
        {
            return (byte)status;
        }

    }
}
