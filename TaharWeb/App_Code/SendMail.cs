using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Net.Mail;
using System.Net;

/// <summary>
/// Summary description for MailSend
/// </summary>
public class SendMail
{
    protected string AdminEmail;
    protected string MailServer;
    protected string ReceipientsList;
    protected string FromSite;
    public SendMail()
    {
        MailServer = ConfigurationManager.AppSettings["MailServer"];
    }
    public SendMail(string Receipients, string From)
    {
        MailServer = ConfigurationManager.AppSettings["MailServer"];
        FromSite = From; 
        ReceipientsList = Receipients;
    }

    //send mail with data
    public bool Sending(string Body, string Subject)
    {
        SmtpClient myClient =new SmtpClient( MailServer);
        ICredentialsByHost my = new NetworkCredential("", "");
        MailAddress From = new MailAddress(FromSite, ConfigurationManager.AppSettings["FromMailDisplayName"]);
        MailAddress To = new MailAddress(ReceipientsList);
        MailMessage Message = new MailMessage(From, To);
        Message.Subject=Subject;
        Message.Body = Body;
        Message.BodyEncoding = System.Text.Encoding.UTF8;
        Message.SubjectEncoding = System.Text.Encoding.UTF8;
        Message.IsBodyHtml = true;
        Message.Priority = MailPriority.Normal;
       
        try
        {
            myClient.Send(Message);
        }
        catch (Exception ex)
        {

            throw ex;
            return false;
        }

        return true;
    }
    public string AddHTMLHeader()
    {
        string Header = "<html><head ><style type=\"text/css\"> body{ background-color:#FFFFFF; background-image:none; color:#000000 } "+
                        " table {border:none} </style> <meta http-equiv=\"Content-Type\" content=\"text/html; charset=UTF-8\" /></head>"+
                        "<body style=\"margin:0px\">"+   
                        "<table style=\"width:670px;height:100%;\" border=0 cellpadding=0 cellspacing=0><tr><td align=center valign=top> ";

        return Header;
    }

    public string AddHTMLFooter()
    {
        string Footer = "</td></tr></table></body></html> ";

        return Footer;
    }

    public string SendErrorMail(Exception ex,string ErrorCode)
    {
        try
        {

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["global"] == null)
            objCasheManage.GetGlobalParams();
        if (HttpContext.Current.Cache["errormessages"] == null)
            objCasheManage.GetGlobalParams();

        string ErrorMessage= "הראה שגיאה באתר תע'''ר";
        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='FromSiteMail'";
        if (vGlobals.Count > 0)
            FromSite = vGlobals[0]["ParamValue"].ToString();
        vGlobals.RowFilter = "ParamCode='SiteAdminMails'";
        if (vGlobals.Count > 0)
            ReceipientsList = vGlobals[0]["ParamValue"].ToString();

        DataView vErrorMessages = new DataView((DataTable)HttpContext.Current.Cache["errormessages"]);
        vErrorMessages.RowFilter = "ErrorCode='"+ ErrorCode + "'";
        if (vErrorMessages.Count > 0)
            ErrorMessage = vErrorMessages[0]["ErrorDesc"].ToString();


        string strBody = "<table cellspacing=5 width=100%><tr><td colspan=2><font face=verdana color=red><h3><b>" + ex.Message + "</b></h3></font></td></tr>";
        strBody += "<tr><td width=20% ><b>From Site: </b></td><td>" + ex.Source + "</td></tr>";
        strBody += "<tr><td><b>From Method: </b></td><td>" + ex.TargetSite + "</td></tr>";
        strBody += "<tr><td valign=top><b>Stack Trace: </b></td><td>" + ex.StackTrace + "</td></tr></table>";


        Sending(strBody, ErrorMessage);

        return ErrorMessage;
        }
        catch
        {
            return "שגיאה בעת ניסיון לשלוח את המסמך";
        }
    }

}

