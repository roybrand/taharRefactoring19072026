using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;

public partial class SysTablesManage_SysTablesRequests_PrintManageRequesters : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
       if (!IsPostBack)
            FormInit();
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
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 44, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        if (Session["RequestersSearchParams"] != null)
        {
            BuildParams();
            GetData();
        }
    }
    private void BuildParams()
    {
        DataRow tmpRow = (DataRow)Session["RequestersSearchParams"];
        ViewState["SortOrder"] = tmpRow["OrderByText"].ToString();
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "PrintRequestersManage", true, true, tmpRow);
        if (inpRequesterGroup.Text.Trim().Length == 0)
            inpRequesterGroup.Text = "הכל";
    }
    private void GetData()
    {
        if (Session["RequestersManageResult"] != null)
        {
            DataView vResult = new DataView((DataTable)Session["RequestersManageResult"]);
            vResult.Sort = ViewState["SortOrder"].ToString();
            grdResult.DataSource = vResult;
            grdResult.DataBind();
            if (grdResult.Rows.Count > 0)
                lblSearchResult.Text = "נמצאו " + grdResult.Rows.Count + " גורמים מבקשים ";
            else
                lblSearchResult.Text = "לא נמצאו בקשות בתחום המבוקש";

        }
        else
            lblSearchResult.Text = "לא נמצאו בקשות בתחום המבוקש";
        inpPrintDate.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
    }
}
