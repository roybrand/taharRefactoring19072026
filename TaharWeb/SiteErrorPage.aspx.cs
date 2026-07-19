   using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using BLLibrary;

public partial class SiteErrorPage : System.Web.UI.Page
{
   
    protected System.Web.UI.WebControls.Label lblErrorMessage;
    private void Page_Load(object sender, System.EventArgs e)
    {
        try
        {
            if ((bool)Application["RunSiteError"])
            {
                Exception ex = (Exception)Application["SiteError"];          

                SetErrorMessage(ex);
               

            }
           
            Application["SiteError"] = "";
        }
        catch
        {
            Application["SiteError"] = "";
        }
    }
    private void SetErrorMessage(Exception ErrorMessage)
    {
        try
        {
            System.Data.SqlClient.SqlException check = (System.Data.SqlClient.SqlException)ErrorMessage;
        }
        catch
        {
            SendErrorMail(ErrorMessage);
        }
        try
        {
            blSecurity objSec = new blSecurity();
            objSec.SetSessionInactive(Session.SessionID);
            Session.Abandon();
            Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
        catch
        { }

    }

    private void SendErrorMail(Exception ex)
    {
        SendMail objMail = new SendMail();
        objMail.SendErrorMail(ex, "GeneralError");

        //string strBody = "<table cellspacing=5 width=100%><tr><td colspan=2><font face=verdana color=red><h3><b>" + ex.Message + "</b></h3></font></td></tr>";
        //strBody += "<tr><td width=20% ><b>From Site: </b></td><td>" + ex.Source + "</td></tr>";
        //strBody += "<tr><td><b>From Method: </b></td><td>" + ex.TargetSite + "</td></tr>";
        //strBody += "<tr><td valign=top><b>Stack Trace: </b></td><td>" + ex.StackTrace + "</td></tr></table>";

        //SendMail Mail = new SendMail("igormo@clalit.org.il", "igormo@clalit.org.il");
        //Mail.Sending(strBody,"הראה שגיאה באתר תע'''ר");
    }
    private string GetSourcePage(Exception ErrorMessage)
    {
        string SourcePage = ErrorMessage.StackTrace.Substring(0, ErrorMessage.StackTrace.IndexOf("aspx") + 4).ToLower();
        string SiteRoot = Server.MapPath("").ToLower();
        SourcePage = SourcePage.Remove(0, SourcePage.IndexOf(SiteRoot) + SiteRoot.Length + 1);
        SourcePage = SourcePage.Replace("\\", "/");
        return SourcePage;
    }
}
