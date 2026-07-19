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

public partial class SysTablesManage_SysTablesGeneral_LetterProperties : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
            ltrJavascript.Text = "";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 38, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        if (Utils.isInteger(Request["Letterid"]))
        {
            ViewState["Letterid"] = Request["Letterid"];
            CheckExists();
        }
        else
            Response.Write("<script>window.close();</script>");
    }
    private void CheckExists()
    {
        if (int.Parse(ViewState["Letterid"].ToString()) > 0) //exists
        {
            GetData();
        }
        else
            NewLetter();
    }
    private void GetData()
    {
        InitPageFields(true);
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataSet dsResult = objblSysTablesGeneral.GetLetterProps(int.Parse(ViewState["Letterid"].ToString()));
        if (dsResult.Tables[0].Rows.Count > 0)
        {
            if(dsResult.Tables[1].Rows.Count > 0 )  //temp table
            {
                EditorMain.Content =dsResult.Tables[1].Rows[0]["LetterBody"].ToString();
                ViewState["isInEdit"] = 1;
            }
            else
            {
                EditorMain.Content =dsResult.Tables[0].Rows[0]["LetterBody"].ToString();
                ViewState["isInEdit"] = 0;
            }
            
            inpLetterName.Text = dsResult.Tables[0].Rows[0]["LetterName"].ToString();
            lblLetterCreateDate.Text = DateTime.Parse(dsResult.Tables[0].Rows[0]["CreateDate"].ToString()).ToString("dd/MM/yyyy");
            lblLetterUpdateDate.Text = DateTime.Parse(dsResult.Tables[0].Rows[0]["UpdateDate"].ToString()).ToString("dd/MM/yyyy");
            if (dsResult.Tables[0].Rows[0]["PublishDate"].ToString().Trim().Length > 0) //has publish date
            {
                lblLetterPublishDate.Text = DateTime.Parse(dsResult.Tables[0].Rows[0]["PublishDate"].ToString()).ToString("dd/MM/yyyy");
            }
            else
            {
                lblPublishDate.Visible = false;
                lblLetterPublishDate.Visible = false;
            }
            btnPublish.Visible = int.Parse(ViewState["isInEdit"].ToString()) == 1;
        }
        else
            Response.Write("<script>window.close();</script>");
    }
    private void NewLetter()
    {
        lblLetterCreateDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        InitPageFields(false);
    }
    private void InitPageFields(bool isVisible)
    {
        btnPublish.Visible = isVisible;
        btnReturnSource.Visible = isVisible;
        lblPublishDate.Visible = isVisible;
        lblLetterPublishDate.Visible = isVisible;
        lblLetterUpdateDate.Visible = isVisible;
        lblUpdateDate.Visible = isVisible;
    }
    protected void btnPublish_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        int LetterID = int.Parse(ViewState["Letterid"].ToString());
        string UserName = Session["CurrentUserName"].ToString();
        objblSysTablesGeneral.PublishLetter(LetterID, UserName);
        SetJavascript();
        GetData();
    }
    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        UpdateLetter();
    }
    private void UpdateLetter()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        int LetterID = int.Parse(ViewState["Letterid"].ToString());
        string LetterBody = EditorMain.Content;
        string UserName = Session["CurrentUserName"].ToString();
        if (LetterID > 0) //update
        {
            objblSysTablesGeneral.UpdateLetterName(LetterID, inpLetterName.Text, UserName);
            objblSysTablesGeneral.UpdateLetterBody(LetterID, LetterBody, UserName);
            GetData();
        }
        else
        {
            ViewState["Letterid"] = objblSysTablesGeneral.AddLetter(inpLetterName.Text, LetterBody, UserName);
            SetJavascript();
            GetData();
        }
    }
    private void SetJavascript()
    {
        ltrJavascript.Text = "<script>if(window.opener!=null) window.opener.__doPostBack('refresh',null); </script>";
    }
    protected void btnReturnSource_Click(object sender, EventArgs e)
    {

    }
    protected void btnPreView_Click(object sender, EventArgs e)
    {
        UpdateLetter();
        ltrJavascript.Text = "<script>OpenPreviewLetter(" + ViewState["Letterid"].ToString() + ")</script>";
    }
   
}
