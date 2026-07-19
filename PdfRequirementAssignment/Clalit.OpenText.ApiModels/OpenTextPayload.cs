namespace PdfRequirementAssignment.Application.DTOs
{

    /// <summary>
    /// אובייקט שמייצג את הקובץ הנשלח ל-OpenText.
    /// </summary>
    public class OpenTextPayload
    {
        public string loggedUser { get; set; }//יוזר השמור בהגדרות ומתחבר למערכת הארכוב
        public string addVersion { get; set; }//אם 1 - יעלה גרסה לקובץ , אם 0 - לא יעלה מס' גרסת קובץ, יתכן ויחזיר הודעה על כפילות
        public string fileName { get; set; }//שם הקובץ המאורכב
        public string fileData { get; set; }//תוכן הקובץ בביט
        public CatAttrs catAttrs { get; set; }//פרטים מפורטים על הקובץ
    }
}

  