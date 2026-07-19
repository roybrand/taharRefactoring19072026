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

public partial class SysTablesManage_SysTablesGeneral_LettersManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
            if (Request["__EVENTTARGET"].Equals("refresh"))
                GetLetters();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 39, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "LetterName";
        Session["CurrentUserName"] = "igormo";  //for test only , put into main page 
        GetLetters();
        
    }
    private void GetLetters()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataView vResult = new DataView(objblSysTablesGeneral.GetLetters(txtSearchText.Text).Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetLetters();
    }
    protected void grdResult_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        int LetterID = int.Parse(grdResult.DataKeys[grdResult.EditIndex].Values[0].ToString());
        TextBox tmpText = (TextBox)grdResult.Rows[grdResult.EditIndex].FindControl("txtLetterName");
        string UserName = Session["CurrentUserName"].ToString();
        if (LetterID > 0) //update
        {
            objblSysTablesGeneral.UpdateLetterName(LetterID, tmpText.Text, UserName);
            grdResult.EditIndex = -1;
            GetLetters();
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetLetters();
    }
    protected void grdResult_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdResult.EditIndex = e.NewEditIndex;
        GetLetters();
    }
    protected void grdResult_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdResult.EditIndex = -1;
        GetLetters();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetLetters();
    }
}
