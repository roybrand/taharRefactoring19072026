using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class SysTablesManage_SysTableFiles_Tbl_SugFileManage : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 34, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "FileType";
        GetSystems();
    }
    private void GetSystems()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        BindDataUtils.BuildComboBox(objSysTables.GetAllDataFromSingleTable(sltTbl_SugSystem.ID.Remove(0, 3)).Tables[0], sltTbl_SugSystem, "SystemCode", "SystemDescription", "SystemCode", "");
        if (sltTbl_SugSystem.Items.Count > 0)
        {
            sltTbl_SugSystem.SelectedIndex = 0;
            GetDataForTable();
        }
    }
    private void GetDataForTable()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataView vResult = new DataView( objSysTables.GetFileTypesForSystem(int.Parse(sltTbl_SugSystem.SelectedValue.ToString())).Tables[0]);
            vResult.Sort = ViewState["SortOrder"].ToString();
            grdResult.DataSource = vResult;  // data from table
            grdResult.DataBind();
    }
    protected void sltTablesList_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["SortOrder"] = "FileType";
        GetDataForTable();
    }
   
    //private bool FieldValidity()
    //{
    //    lblError.Text = "";
    //    if (txtCode.Enabled)
    //    {
    //        if (!Utils.isInteger(txtCode.Text))
    //        {
    //            lblError.Text = "יש להזין ערך נומרי לשדה קוד";
    //            return false;
    //        }
    //        if (txtCode.Text.Trim().Length == 0)
    //        {
    //            lblError.Text = "יש להזין ערך לשדה קוד";
    //            return false;
    //        }
    //    }
    //    if (txtDesc.Text.Trim().Length == 0)
    //    {
    //        lblError.Text = "חובה להזין תאור";
    //        return false;
    //    }
    //    return true;
    //}
    //private bool GridFieldValidity(string Name)
    //{
    //    lblError.Text = "";
    //    if (Name.Trim().Length == 0)
    //    {
    //        lblError.Text = "חובה להזין תאור";
    //        return false;
    //    }

    //    return true;
    //}
    //protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    //{
    //    if (FieldValidity())
    //    {
    //        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
    //        objSysTables.AddFileType(int.Parse(sltTbl_SugSystem.SelectedValue.ToString()),int.Parse(txtCode.Text), txtDesc.Text);
    //        ClearFields();
    //        GetDataForTable();
    //    }
    //}
    //protected void grdResult_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    //{
    //    grdResult.EditIndex = -1;
    //    GetDataForTable();
    //}
    //protected void grdResult_RowUpdating(object sender, GridViewUpdateEventArgs e)
    //{
    //    TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtName");
    //    if (GridFieldValidity(txtTemp.Text))
    //    {
    //        string Code = grdResult.DataKeys[e.RowIndex].Values[0].ToString();
    //        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
    //        objSysTables.UpdateFileType(int.Parse(sltTbl_SugSystem.SelectedValue.ToString()), int.Parse(Code), txtTemp.Text);
    //        grdResult.EditIndex = -1;
    //        GetDataForTable();
    //        ClearFields();
    //    }
    //}
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetDataForTable();
    }
    protected void grdResult_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdResult.EditIndex = e.NewEditIndex;
        GetDataForTable();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetDataForTable();
    }
   
   
}