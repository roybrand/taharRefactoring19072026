using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;


public partial class SysTablesManage_SysTablesGeneral_FileManagersManage : System.Web.UI.Page
{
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
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 55, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["SortOrder"] = "WorkerName";
        blSysTablesGeneral objPhoneAreas = new blSysTablesGeneral();
        ViewState["FaxAreas"] = objPhoneAreas.GetPhoneAreas().Tables[0];
        sltFaxPrefix.DataSource = (DataTable)ViewState["FaxAreas"];
        sltPhonePrefix.DataSource = (DataTable)ViewState["FaxAreas"];
        sltFaxPrefix.DataBind();
        sltPhonePrefix.DataBind();
        GetData();
    }

    private void GetData()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataView vResult = new DataView(objSysTables.GetAllFileManageWorkersForMosad(int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0]);
   
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;  // data from table
        grdResult.DataBind();
        if (grdResult.EditIndex > -1)
        {
            DropDownList sltAreas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("grdPhonePref");
            DropDownList sltFAXAreas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("grdFaxPref");
            sltAreas.DataSource = (DataTable)ViewState["FaxAreas"];
            sltAreas.DataBind();
            sltFAXAreas.DataSource = (DataTable)ViewState["FaxAreas"];
            sltFAXAreas.DataBind();

            sltAreas.SelectedIndex = -1;
            try
            {
                sltAreas.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[2].ToString().Trim()).Selected = true;
            }
            catch
            {


            }
            sltFAXAreas.SelectedIndex = -1;
            try
            {
                sltFAXAreas.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[1].ToString().Trim()).Selected = true;
            }
            catch
            {


            }
            try
            {
                CheckBox chkisActive = (CheckBox)grdResult.Rows[grdResult.EditIndex].FindControl("chkisActive");
                chkisActive.Checked = grdResult.DataKeys[grdResult.EditIndex].Values[4].ToString().Equals("1");
            }
            catch 
            {
               
            }
            

        }
        
        

    }
    private void ClearFields()
    {

        txtCopiername.Text = "";
        lblError.Text = "";
        txtFax.Text = "";
        txtMail.Text = "";
        txtPhone.Text = "";
        sltFaxPrefix.SelectedIndex = 0;
        sltPhonePrefix.SelectedIndex = 0;
    }
    private bool FieldValidity()
    {
        lblError.Text = "";

        if (txtCopiername.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין שם גורם מטפל";
            return false;
        }
        if (txtUserName.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין שם משתמש של גורם מטפל";
            return false;
        }
        if (txtMail.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין מייל לגורם";
            return false;
        }
        return true;
    }
    private bool GridFieldValidity(string Name, string Mail, string UserName)
    {
        lblError.Text = "";

        if (Name.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין שם גורם מטפל";
            return false;
        }
        if (UserName.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין שם משתמש של גורם מטפל";
            return false;
        }
        if (Mail.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין מייל לגורם";
            return false;
        }
        return true;
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidity())
        {
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.AddFileManageWorkers(int.Parse(ViewState["GeneralMosad"].ToString()), txtCopiername.Text, txtMail.Text
                                                        ,txtPhone.Text,sltPhonePrefix.SelectedValue,txtFax.Text,sltFaxPrefix.SelectedValue,txtUserName.Text);
            ClearFields();
            GetData();
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetData();
    }
    protected void grdResult_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdResult.EditIndex = e.NewEditIndex;
        GetData();
    }
    protected void grdResult_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdResult.EditIndex = -1;
        GetData();
    }
    protected void grdResult_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtName");
        TextBox Mail = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtMail");
        TextBox Phone = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtPhone");
        TextBox Fax = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtFax");
        TextBox txtUserTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtuserName");
        string PhonePref = ((DropDownList)grdResult.Rows[e.RowIndex].FindControl("grdPhonePref")).SelectedValue;
        string FaxPref = ((DropDownList)grdResult.Rows[e.RowIndex].FindControl("grdFaxPref")).SelectedValue;
        int isActive = ((CheckBox)grdResult.Rows[e.RowIndex].FindControl("chkisActive")).Checked==true?1 :0;

        if (GridFieldValidity(txtTemp.Text, Mail.Text,txtUserTemp.Text))
        {
            int RowID = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
            
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.UpdateFileManageWorkers(RowID, txtTemp.Text, Mail.Text, Phone.Text, PhonePref, Fax.Text, FaxPref, isActive, txtUserTemp.Text);
            grdResult.EditIndex = -1;
            GetData();
            ClearFields();
        }
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }

    protected void lnkButton_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        inpGoremMetapel.Text = grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString();
        ViewState["CurrentRowID"] = grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        GetWorkerFileData();
    }
    private void GetWorkerFileData()
    {
        blSysTablesGeneral objFiles = new blSysTablesGeneral();
        DataSet dsFileTypes = objFiles.GetAllFileTypesForWorkers(int.Parse(ViewState["CurrentRowID"].ToString()));
        sltAllFileTypes.DataSource = dsFileTypes.Tables[1];
        sltAllFileTypes.DataBind();
        trFileTypes.Visible = sltAllFileTypes.Items.Count > 0;
        grdUserFileTypes.DataSource = dsFileTypes.Tables[0];
        grdUserFileTypes.DataBind();
        ModalPopupProps.Show();
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {

    }
    protected void btnAddType_Click(object sender, ImageClickEventArgs e)
    {
        blSysTablesGeneral objFiles = new blSysTablesGeneral();
        objFiles.AddFileTypesToWorker(int.Parse(ViewState["CurrentRowID"].ToString()),int.Parse(sltAllFileTypes.SelectedValue));
        GetWorkerFileData();
    }
    protected void grdUserFileTypes_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        blSysTablesGeneral objFiles = new blSysTablesGeneral();
        objFiles.RemoveFileTypeFromWorker(int.Parse(ViewState["CurrentRowID"].ToString()), int.Parse(grdUserFileTypes.DataKeys[e.RowIndex].Values[0].ToString()));
        GetWorkerFileData();
    }
}