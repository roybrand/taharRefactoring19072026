using PdfRequirementAssignment.Domain.Enums;

namespace PdfRequirementAssignment.Domain.Entities
{
    /// <summary>
    /// פרטי הקובץ והדרישה כפי שיועבר לכל השלבים
    /// </summary>    
    public class PdfContext
    {
        public long RowId { get; set; }                                    //מזהה שורה בטבלת הקבצים
        public long RequirementId { get; set; }                            //מזהה דרישה
        public string FilePath { get; set; } = string.Empty;               //נתיב הקובץ הנוכחי
        public string OriginalFilePath { get; set; } = string.Empty;       //נתיב מקורי של הקובץ        
        public string DbOriginalFilePath { get; set; } = string.Empty;     //נתיב מקורי לקובץ
        public string OTFileName { get; set; } = string.Empty;             //שם הקובץ באופןטקסט
        public bool ValidationPassed {  get; set; }                        //שיוך הקובץ לדרישה עבר ולידציה בהצלחה-לשניהם מזהה גדול מאפס וסטטוס פנימי לדרישה מהמאופשרים לתהליך        
        public long OrderRowId{ get; set; }                                //מצורף בשם קובץ הביטוח לאומי, מגיע מ?
        public ERequestGroup RequestGroup { get; set; }                    //סוג דרישה-עורכי דין, בית משפט וכדו'
        public EPrintOptionCode PrintOptionCode { get; set; }                           //אופן העברת הקובץ ללקוח-הדפסה,דיסק וכדו'
        public ERequirementInnerStatus RequirementInnerStatus { get; set; } //סטטוס פנימי לדרישה
        public EPdfStatus PdfStatus { get; set; }                           //סטטוס קובץ
        public string UpdateUser { get; set; } = string.Empty;             //יוזר איתו מתחברים לארכיון - אופןטקסט, נלקח מהגדרות
        public string SystemName { get; set; } = string.Empty;             //שם מערכת כפי שתער מוכר בארכיון - אופןטקסט, נלקח מהגדרות
        public string OBMsgGuid { get; set; } = string.Empty;              //מזהה גייד בעמודת פיילואד בטבלת אאוטבוקס לשורה שהוכנסה לפני תחילת התהליך
        public Boolean? isMoved { get; set; } = null;                      //האם הקובץ עבר תקייה, סטטוס נוכחי לא הגיע לשלב
        public int? ClinicCode { get; set; }                                //קוד מרפאה כפי שמופיע בטבלת הקבצים לפני השיוך 
    }
}
