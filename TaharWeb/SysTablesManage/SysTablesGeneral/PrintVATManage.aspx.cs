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

public partial class SysTablesManage_SysTablesGeneral_PrintVATManage : System.Web.UI.Page
{
    protected void Page_PreRender(object sender, EventArgs e)
    {
        PrintReportHeader1.SetIsExcel(true);
    }
    
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
            lblError.Text = "";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 41, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["isFieldNumeric"] = false;
        ViewState["SortOrder"] = "";
        inpUpdateUser.Text = Session["UserName"].ToString();
        inpUpdateDate.Text = DateTime.Today.ToShortDateString();
        GetData();
    }
    
    private void GetData()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataSet dsResult = objSysTables.GetVATList();
               
        DataView vResult = new DataView(dsResult.Tables[0]);            
        grdResult.DataSource = vResult;  // data from table            
        grdResult.DataBind();            
    }    
}
