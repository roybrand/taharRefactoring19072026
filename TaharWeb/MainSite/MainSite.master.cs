using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Xml.Linq;
using BLLibrary;

public partial class MainSite : System.Web.UI.MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
       
        
        if (!IsPostBack)
            FormInit();
      
    }
    private void FormInit()
    {
        if (Session["isViewAsWindow"] == null)
            Session["isViewAsWindow"] = "0";
        if (Session["UserFullName"] != null)
        {
            if (Session["UserFullName"].ToString().Trim().Length > 0)
            {
                lblFullname.Text = "שלום, " + Session["UserFullName"].ToString();
                //if (Session["LastUserLogin"] != null)
                //    lblFullname.Text += ", כניסתך האחרונה בתאריך " + Session["LastUserLogin"].ToString();
            }
            else
                lblFullname.Text = "";
        }
          
    }

    protected void btnSetSessionInactive_Click(object sender, EventArgs e)
    {
        if (Session["UserName"] != null)
        {
            blSysTablesGeneral obj = new blSysTablesGeneral();
            obj.UnlockEntity(Session["UserName"].ToString());
        }
        blSecurity objSec = new blSecurity();
        objSec.SetSessionInactive(Session.SessionID);
        Session.Abandon();
        Response.Cookies.Add(new HttpCookie("ASP.NET_SessionId", ""));
        Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        //Response.Redirect("../SysTablesManage/SysTablesRequests/RequesterMainForm.aspx?RequesterRowID=" + inpRequester.SelectedValue + "&SourceRequestID=" + ViewState["CurrentRequestID"].ToString() + "&RequesterGroupDefault=" + inpRequesterGroup.SelectedValue);
    }

    protected void Page_PreRender(object sender, EventArgs e)
    {
        if(Session["isViewAsWindow"]==null)
            ctrTopMenu.Visible = true;  
        else
        if (Session["isViewAsWindow"].ToString().Equals("1"))
        {
            
            ctrTopMenu.Visible = false;  
        }
        else
            ctrTopMenu.Visible = true;  
    }
}
