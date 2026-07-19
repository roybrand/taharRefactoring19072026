namespace PdfRequirementAssignment.Application.DTOs
{

    /// <summary>
    /// אובייקט שמייצג את המאפיינים הנדרשים עבור OpenText.
    /// </summary>
    public class CatAttrs
    {
        // תכונות מפורטות המתארות פרטי מסמך וההקשרים שלו - מטופל, קליניקה ועוד.
        //השדות שאינם מתועדים לא בשימוש והגיעו מהגדרות המערכת כפי באיפיון ששימש את קמיליון
        public string archTimeStamp { get; set; }
        public int argazNum { get; set; }
        public int checkDigit { get; set; }               //ספרת ביקורת של מס' זהות מטופל
        public int clinicCode { get; set; }               //מזהה מוסד
        public string clinicName { get; set; }            //שם המוסד
        public int clinicOldCode { get; set; }            //מזהה ATD של המוסד
        public int codingSys { get; set; }                
        public DateTime dT1 { get; set; }                 //תאריך יצירת קובץ
        public DateTime dT2 { get; set; }                 
        public DateTime dT3 { get; set; }                 
        public string discipline { get; set; }            //הספרה אחת =רפואי, הספרה שתיים =אדמיניסטרטיבי
        public int districtCode { get; set; }             //מזהה מחוז
        public string districtName { get; set; }          //שם מחוז
        public int districtOldCode { get; set; }          //קוד ישן למחוז
        public DateTime docCreateDate { get; set; }       //תאריך יצירת קובץ
        public string docFldrCode { get; set; }           //מזהה תקיית קובץ
        public string docFolder { get; set; }             //נתיב לתקיית קובץ
        public string docType { get; set; }               //סוג קובץ
        public string docTypeCode { get; set; }           //מזהה סוג קובץ
        public DateTime eventDate { get; set; }           //תאריך אשפוז
        public string fileExGuid { get; set; }            //מזהה דרישה-הקשר עבורו מאורכב קובץ
        public string from { get; set; }
        public int inT1 { get; set; }
        public int inT2 { get; set; }
        public int inT3 { get; set; }
        public int manaNum { get; set; }
        public int parentClinicCode { get; set; }
        public string parentClinicName { get; set; }
        public int parentClinicOldCode { get; set; }
        public int parentDistrictCode { get; set; }
        public string parentDistrictName { get; set; }
        public int parentDistrictOldCode { get; set; }
        public string patientFirstName { get; set; }      //שם פרטי פציינט
        public string patientID { get; set; }             //תז פציינט
        public string patientLastName { get; set; }       //שם משפחה פציינט
        public string profession { get; set; }            //שם מקצוע רפואי של המחלקה, לדוג' עיניים
        public string profsnCode { get; set; }            //מקצוע רפואי של המחלקה
        public string ramatHisayon { get; set; }          //רמת חיסיון
        public string ramatHisayonCode { get; set; }      //מזהה רמת חיסיון
        public string subject { get; set; }               
        public int systemCode { get; set; }               //מזהה של מערכת תער מול אופן טקסט
        public string systemName { get; set; }            //שם מערכת תער מול מערכת הארכיון - מגיע מהגדרות
        public string txT1 { get; set; }                  
        public string txT2 { get; set; }
        public string txT3 { get; set; }
        public string txT4 { get; set; }
        public string to { get; set; }
    }
}
