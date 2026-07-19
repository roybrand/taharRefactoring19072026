namespace PdfRequirementAssignment.Domain.Enums
{    
    public enum EStepRsltMsg
    {

        SelfPatient = 1,            // מטופל עבור עצמו
        Lawyers = 2,                // עורכי דין
        NationalInsurance = 3,      // ביטוח לאומי
        GovernmentOffices = 4,      // משרדי ממשלה
        Courts = 5,                 // בתי משפט
        HealthSystem = 6,           // מערכת בריאות
        PolicePrison = 7,           // משטרה/בתי סוהר
        Companies = 9,              // חברות
        Online = 10,                // און ליין
        OtherForPatient = 20,       // אחר עבור מטופל
        InternalInstitution = 22    // המוסד עצמו/גורם פנימי

    }
}
