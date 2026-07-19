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

public partial class SysTablesManage_SysTablesGeneral_LetterHeaderFooterMosad : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 37, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        GetMosadot(); 
    }
    private void GetMosadot()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        sltMosadot.DataSource = objblSysTablesGeneral.GetAllMosadot();
        sltMosadot.DataBind();
        sltMosadot.SelectedIndex = 0;
        GetData();
    }
    private void GetData()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblResult=objblSysTablesGeneral.GetHeaderFooterForMosad(int.Parse(sltMosadot.SelectedValue)).Tables[0];
        
        if (tblResult.Rows.Count > 0)
        {
            ViewState["MosadCode"] = sltMosadot.SelectedValue;
            EditorHeader.Content = tblResult.Rows[0]["LetterHeader"].ToString();
            EditorFooter.Content = tblResult.Rows[0]["LetterFooter"].ToString();
        }
        else
        {
            ViewState["MosadCode"] = 0;
            EditorHeader.Content = "";
            EditorFooter.Content = "";
        }

    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        UpdateData();
    }
    private void UpdateData()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        int Mosad = int.Parse(ViewState["MosadCode"].ToString());
        string LetterHeader = EditorHeader.Content;
        string LetterFooter = EditorFooter.Content;
        string UserName = Session["CurrentUserName"].ToString();
        if (Mosad > 0) //update
        {
            objblSysTablesGeneral.UpdateHeaderFooter(Mosad, LetterHeader, LetterFooter, UserName);
            GetData();
        }
        else
        {
            objblSysTablesGeneral.AddHeaderFooter(int.Parse(sltMosadot.SelectedValue), LetterHeader, LetterFooter, UserName);
            GetData();
        }
    }
    protected void sltMosadot_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetData();
    }
}
