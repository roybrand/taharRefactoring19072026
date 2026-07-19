<%@ Application Language="C#" Inherits="System.Web.HttpApplication" %>

<script runat="server">
    void Application_Start(object sender, EventArgs e)
    {
        // Setting security protocol for TLS 1.2 or above
        System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12 | System.Net.SecurityProtocolType.Tls11 | System.Net.SecurityProtocolType.Tls;

        Application["SiteError"] = "";
        Application["RunSiteError"] = true;

        CacheManage objCasheManage = new CacheManage();
        objCasheManage.BuildCashe();
    }

    void Application_End(object sender, EventArgs e)
    {
        // Code that runs on application shutdown
    }

    void Application_Error(object sender, EventArgs e)
    {
        Exception ex = Server.GetLastError().GetBaseException();
        Application["SiteError"] = ex;
        try
        {
            Log4.FatalFormat("Fatal Error on the Tahar site from MosadCode:{0},User:{1}", 
                Session["UserMosad"] != null ? Session["UserMosad"].ToString() : "Unknown", 
                Session["UserName"] != null ? Session["UserName"].ToString() + "/" + Session["UserDomain"].ToString() : "Unknown User");

            Log4.Exception("Fatal Error on the Tahar site: " + ex.Message, ex, true);
        }
        catch
        {
            // Handle logging failures (optional)
        }
    }

    void Session_Start(object sender, EventArgs e)
    {
        // Initialize session values
        Session["RequirmentLetterLevelID"] = 0;
        Session["UserFullName"] = null;
        Session["LastRequestTime"] = 0;
        Session["LastDTMTime"] = 0;
    }

    void Session_End(object sender, EventArgs e)
    {
        BLLibrary.blSecurity objSec = new BLLibrary.blSecurity();
        objSec.SetSessionInactive(Session.SessionID);
        Session.Abandon();
        Session.Clear();
    }
</script>
