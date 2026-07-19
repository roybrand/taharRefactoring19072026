using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

/// <summary>
/// Summary description for MenualRollbackAssgnmntParams
/// </summary>
public class MenualRollbackAssgnmntParams
{
    public string PdfRowId { get; set; } //מזהה PDF בטבלה המיועד לביטול שיוך
    public string UserName { get; set; } //היוזר המפעיל את הביטול
    public string Token { get; set; }    //עבור HandShake-בקרת כניסות
}