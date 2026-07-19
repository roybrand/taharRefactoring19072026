namespace PdfRequirementAssignment.Domain.Enums
{
    public enum EOutBoxStatus
    {
        START                   =0,                       
        BEFORE_MOVE             =1,   // לפני העברת קובץ
        AFTER_MOVE              =2,   // אחרי העברת הקובץ
        NO_NEED_MOVE            =3,   // הקובץ אינו צריך העברה
        BEFORE_UPDATE_PDF       =4,   // לפני עדכון שורת הקובץ - במיקום החדש של הקובץ
        AFTER_UPDATE_PDF        =5,   // אחרי עדכון שורת הקובץ - במיקום החדש של הקובץ
        PENDING                 =6,   // ממתין-למעבר לAPI

        PROCESSING              =7,   // בעיבוד כעת
        SENT                    =8,   // נשלח לארכוב
        COMPLETED               =9,   // הסתיים בהצלחה
        FAILED                  =10,  // נכשל - כאשר מעדכנים נכשל יש לעדכן את הודעת שגיאה אחרונה
                                
        ROLLED_BACK_START       =11,  // רולבק התחיל עקב כשלון באחד הצעדים
        ROLLED_BACK_COMPLETED   =12,  // הרולבק הסתיים - חזר למצב התחלתי
        ROLLED_BACK_FAILED      =13,  // הרולבק נכשל
    }
}
