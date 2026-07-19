using System;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;

using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (User.Identity.IsAuthenticated)
        {
            
            SessionInit();
            Response.Redirect("MainSite/LoginPage.aspx");
            //string OpenWinScript = "win = window.open(\"MainSite/LoginPage.aspx\", \"System\", \"status=yes,menubar=no,toolbar=no,directories=no,menubar=no,scrollbars=yes,top=0,left=0,width=\"+screen.width+\",height=\"+screen.height*0.95); win.focus();";
            //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "OpenWin", OpenWinScript, true);
        }
    }
    private void SessionInit()
    {
        Session["RightsList"] = "'none'";
        Session["UserRightsList"] = "'none'";
        Session["UserName"] = "";
        Session["UserDomain"] = "";
        Session["UserPass"] = "";
        Session["UserMosad"] = 0;
        Session["UserMosadForDemo"] = 0;
        Session["UserFullName"] = "";
        Session["isCreateDTM"] = 0;
        Session["CurrentPaymentid"] = 0;
        Session["CurrentDTMCode"] = 0;
        Session["CurrentAutoCloseDTM"] = 0;
        Session["isAutoStatusWin"] = 1;
       // Session["isFirstDepGroup"] = 0;
        Session["TaharSystemCode"] = 1;

    }
    
}