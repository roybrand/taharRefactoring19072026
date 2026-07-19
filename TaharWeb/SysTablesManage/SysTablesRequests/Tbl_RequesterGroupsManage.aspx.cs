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

public partial class SysTablesManage_SysTablesRequests_Tbl_RequesterGroupsManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
        {
            lblError.Text = "";
            lblSuperGroupError.Text = "";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 46, 0, blSecurity.objQueryParams);
    }    
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "RequesterGroup";
        ViewState["SuperSortOrder"] = "SuperGroup";
        GetData();
        GetSuperGroupsData();
        ClearSuperGroupFields();
    }
    private void GetData()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataView vResult = new DataView(objblSysTablesRequests.GetAllRequesterGroups().Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (grdResult.EditIndex > -1) //update mode 
        {
            DropDownList sltTemp = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltSuperGroups");
            BindDataUtils.BuildComboBox(objblSysTablesRequests.GetAllRequesterSuperGroups().Tables[0], sltTemp, "SuperGroup", "GroupDesc", "SuperGroup", "");
            if (sltTemp.Items.Count > 0)
            {
                sltTemp.SelectedIndex = -1;
                sltTemp.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[1].ToString()).Selected = true;
            }
        }
    }
    private void GetSuperGroupsData()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataTable tblSuperGroups = objblSysTablesRequests.GetAllRequesterSuperGroups().Tables[0];
        DataView vResult = new DataView(tblSuperGroups);
        vResult.Sort = ViewState["SuperSortOrder"].ToString();
        grdSuperGroups.DataSource = vResult;
        grdSuperGroups.DataBind();
        BindDataUtils.BuildComboBox(tblSuperGroups, lstSuperGroups, "SuperGroup", "GroupDesc", "SuperGroup", "");
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidate(txtGroupDesc.Text))
        {
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            objblSysTablesRequests.AddRequesterGroup(txtGroupDesc.Text,int.Parse(lstSuperGroups.SelectedValue));
            GetData();
            if (grdSuperGroups.SelectedIndex > -1)
                if (lstSuperGroups.SelectedValue.Equals(grdSuperGroups.DataKeys[grdSuperGroups.SelectedIndex].Values[0].ToString()))
                    SetGroupsToSuperGroups();
            ClearFields();
        }
    }
    private bool FieldValidate(string Description)
    {
        if (Description.Trim().Length == 0)
        {
            lblError.Text = "אנא הזן שם קבוצה";
            return false;
        }
        return true;
    }
    private void ClearFields()
    {
        txtGroupDesc.Text = "";
        lstSuperGroups.SelectedIndex = 0;
    }
    private bool SuperGroupFieldValidate(string Description)
    {
        if (Description.Trim().Length == 0)
        {
            lblSuperGroupError.Text = "אנא הזן שם קבוצת על";
            return false;
        }
        return true;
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
        TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtGroupName");
        if (FieldValidate(txtTemp.Text))
        {
            int GroupCode = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
            DropDownList sltTemp = (DropDownList)grdResult.Rows[e.RowIndex].FindControl("sltSuperGroups");
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            objblSysTablesRequests.UpdateRequesterGroup(GroupCode, txtTemp.Text,int.Parse(sltTemp.SelectedValue));
            grdResult.EditIndex = -1;
            if (grdSuperGroups.SelectedIndex > -1)
                if (lstSuperGroups.SelectedValue.Equals(sltTemp.SelectedValue))
                    SetGroupsToSuperGroups();
            GetData();
            ClearFields();
        }
    }
   
    private void ClearSuperGroupFields()
    {
        txtSuperGroupsDesc.Text = "";
        tblSuperGroups.Visible = false;
    }
    private void SetGroupsToSuperGroups()
    {
        tblSuperGroups.Visible = true;
        Label lblName = (Label)grdSuperGroups.SelectedRow.FindControl("lblSuperGroupName");
        lblRequesterGroupsToSuper.Text = "קבוצות משויכות ל - " + lblName.Text;
        lblName.ForeColor = System.Drawing.Color.White;
        int SuperGroupCode = int.Parse(grdSuperGroups.DataKeys[grdSuperGroups.SelectedIndex].Values[0].ToString());
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataSet dsResult = objblSysTablesRequests.GetRequesterGroupsToSuperGroups(SuperGroupCode);
        BindDataUtils.BuildListBox(dsResult.Tables[0], lstRequesterGroupsToSuper, "RequesterGroup", "GroupDesc", "RequesterGroup", "");
    }
       
   
    private string[] GetDeliviriesArray(string StringList)
    {
        char[] delimiter = new char[1] { ',' };
        return StringList.Split(delimiter);
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }
  
    protected void grdSuperGroups_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdSuperGroups.PageIndex = e.NewPageIndex;
        GetSuperGroupsData();
    }
    protected void grdSuperGroups_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdSuperGroups.EditIndex = -1;
        GetSuperGroupsData();
    }
    protected void grdSuperGroups_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdSuperGroups.EditIndex = e.NewEditIndex;
        GetSuperGroupsData();
    }
    protected void grdSuperGroups_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtTemp = (TextBox)grdSuperGroups.Rows[e.RowIndex].FindControl("txtSuperGroupName");
        if (FieldValidate(txtTemp.Text))
        {
            int SuperGroupCode = int.Parse(grdSuperGroups.DataKeys[e.RowIndex].Values[0].ToString());
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            objblSysTablesRequests.UpdateRequesterSuperGroup(SuperGroupCode, txtTemp.Text);
            grdSuperGroups.EditIndex = -1;
            GetSuperGroupsData();
            ClearSuperGroupFields();
        }
    }
    protected void grdSuperGroups_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        grdSuperGroups.SelectedIndex = e.NewSelectedIndex;
        GetSuperGroupsData();
        SetGroupsToSuperGroups();
    }
    protected void grdSuperGroups_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SuperSortOrder"] = BindDataUtils.SetSortString(ViewState["SuperSortOrder"].ToString(), e.SortExpression);
        GetSuperGroupsData();
    }
    protected void btnAddSuperGroup_Click(object sender, ImageClickEventArgs e)
    {
        if (SuperGroupFieldValidate(txtSuperGroupsDesc.Text))
        {
            blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
            objblSysTablesRequests.AddRequesterSuperGroup(txtSuperGroupsDesc.Text);
            GetSuperGroupsData();
            ClearSuperGroupFields();
        }
    }
}
