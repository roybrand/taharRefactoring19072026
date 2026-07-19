using System;
using System.Collections;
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

public partial class MainSite_RequestsManagePrint : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
        {
            if (Session["RequestSearchParams"] != null)
            {
                FormInit();               
            }
        }
    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
    }
    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);     // for test only 
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 25, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        GetData();
        BuildParams();
    }
    private void BuildParams()
    {
        DataRow tmpRow = (DataRow)Session["RequestSearchParams"];
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestsManagePrint", true, true, tmpRow);
        if(inpClinic.Text.Trim().Length==0)
            inpClinic.Text="הכל";
    }
    private void GetData()
    {
        if (Session["RequestManageResult"] != null)
        {
            DataView vResult = (DataView)Session["RequestManageResult"];

            grdResult.DataSource = vResult;
            grdResult.DataBind();
            if (grdResult.Rows.Count > 0)
                lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count+" בקשות ";
             else
                 lblSearchResult.Text = "לא נמצאו בקשות בתחום המבוקש";
        
        }
        else
            lblSearchResult.Text = "לא נמצאו בקשות בתחום המבוקש";
        inpPrintDate.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
    }
}
