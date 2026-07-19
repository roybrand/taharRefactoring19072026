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

public partial class SysTablesManage_Security_UserGroupsAndRightsManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
        {
            lblError.Text = "";
            lblPermissionError.Text = "";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 32, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "RightDesc";
        ViewState["PermissionSortOrder"] = "PermissionDesc";
        GetData();
        GetGroupsData();
        ClearGroupsFields();
    }
    private void GetData()
    {
        blSecurity objblSecurity = new blSecurity();
        DataView vResult = new DataView(objblSecurity.GetUSerRights().Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
    }
    private void GetGroupsData()
    {
        blSecurity objblSecurity = new blSecurity();
        DataView vResult = new DataView(objblSecurity.GetPermissionTypes().Tables[0]);
        vResult.Sort = ViewState["PermissionSortOrder"].ToString();
        grdGroups.DataSource = vResult;
        grdGroups.DataBind();
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidate(txtRightDesc.Text,txtRightCode.Text))
        {
            blSecurity objblSecurity = new blSecurity();
            objblSecurity.AddUserRight(txtRightCode.Text,txtRightDesc.Text);
            GetData();
            ClearFields();
        }
    }
    private bool FieldValidate(string Description,string RightCode)
    {
        if (Description.Trim().Length == 0)
        {
            lblError.Text = "אנא הזן תאור הרשאה";
            return false;
        }
        if (RightCode.Trim().Length == 0)
        {
            lblError.Text = "אנא הזן קוד הרשאה";
            return false;
        }
        return true;
    }
    private void ClearFields()
    {
        txtRightDesc.Text = "";
    }
    private bool GroupFieldValidate(string Description,string GroupCode)
    {
        if (Description.Trim().Length == 0)
        {
            lblPermissionError.Text = "אנא הזן תאור קבוצה";
            return false;
        }
        if (GroupCode.Trim().Length == 0)
        {
            lblPermissionError.Text = "אנא הזן קוד קבוצה";
            return false;
        }
        else
        {
            if (!Utils.isInteger(GroupCode))
            {
                lblPermissionError.Text = "יש להזין קוד קבוצה נומרי";
                return false;
            }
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
        TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtRightName");
        if (FieldValidate(txtTemp.Text, grdResult.DataKeys[e.RowIndex].Values[0].ToString()))
        {
            string RightCode = grdResult.DataKeys[e.RowIndex].Values[0].ToString();
            blSecurity objblSecurity = new blSecurity();
            objblSecurity.UpdateUserRight(RightCode, txtTemp.Text);
            grdResult.EditIndex = -1;
            GetData();
            ClearFields();
        }
    }
    protected void btnAddActivity_Click(object sender, ImageClickEventArgs e)
    {
        if (GroupFieldValidate(txtGroupDesc.Text,txtGroupType.Text))
        {
            blSecurity objblSecurity = new blSecurity();
            objblSecurity.AddPermissionType(int.Parse(txtGroupType.Text),txtGroupDesc.Text);
            GetGroupsData();
            ClearGroupsFields();
        }
    }
    protected void grdGroups_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtTemp = (TextBox)grdGroups.Rows[e.RowIndex].FindControl("txtPermissionDesc");
        if (GroupFieldValidate(txtTemp.Text, grdGroups.DataKeys[e.RowIndex].Values[0].ToString()))
        {
            int GroupCode = int.Parse(grdGroups.DataKeys[e.RowIndex].Values[0].ToString());
            blSecurity objblSecurity = new blSecurity();
            objblSecurity.UpdatePermissionType(GroupCode, txtTemp.Text);
            grdGroups.EditIndex = -1;
            GetGroupsData();
            ClearGroupsFields();
        }
    }
    protected void grdGroups_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdGroups.EditIndex = e.NewEditIndex;
        GetGroupsData();
    }
    protected void grdGroups_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdGroups.EditIndex = -1;
        GetGroupsData();
    }
 
    private void ClearGroupsFields()
    {
        txtGroupDesc.Text = "";
        tblRightsList.Visible = false;
        tblRightsToGroups.Visible = false;
        divButtons.Visible = false;
        grdGroups.AllowSorting = true;
    }
    private void SetRightsToGroups()
    {
        tblRightsList.Visible = true;
        tblRightsToGroups.Visible = true;
        divButtons.Visible = true;
        Label lblName = (Label)grdGroups.SelectedRow.FindControl("lblPermissionDesc");
        lblRightsToGroups.Text = "הרשאות משויכות ל - " + lblName.Text;
        lblName.ForeColor = System.Drawing.Color.White;
        int ActivityCode = int.Parse(grdGroups.DataKeys[grdGroups.SelectedIndex].Values[0].ToString());
        blSecurity objblSecurity = new blSecurity();
        DataSet dsResult = objblSecurity.GetRightsForPermission(ActivityCode);
        BindDataUtils.BuildListBox(dsResult.Tables[0], lstRightsToGroups, "RightCode", "RightDesc", "RightDesc", "");
        BindDataUtils.BuildListBox(dsResult.Tables[1], lstRights, "RightCode", "RightDesc", "RightDesc", "");
    }
 

    protected void btnAddAll_Click(object sender, EventArgs e)
    {
        if (lstRights.Items.Count > 0)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstRights.Items)
            {
                StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSecurity objblSecurity = new blSecurity();
            int GroupCode = int.Parse(grdGroups.DataKeys[grdGroups.SelectedIndex].Values[0].ToString());
            objblSecurity.AddRightForPermission(GroupCode, GetRightsArray(StringList));
            SetRightsToGroups();
        }
    }
    protected void btnAddChoosen_Click(object sender, EventArgs e)
    {
        if (lstRights.SelectedIndex > -1)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstRights.Items)
            {
                if (typesitem.Selected)
                    StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSecurity objblSecurity = new blSecurity();
            int GroupCode = int.Parse(grdGroups.DataKeys[grdGroups.SelectedIndex].Values[0].ToString());
            objblSecurity.AddRightForPermission(GroupCode, GetRightsArray(StringList));
            SetRightsToGroups();
        }
    }
    protected void btnRemoveChoosen_Click(object sender, EventArgs e)
    {
        if (lstRightsToGroups.SelectedIndex > -1)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstRightsToGroups.Items)
            {
                if (typesitem.Selected)
                    StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSecurity objblSecurity = new blSecurity();
            int GroupCode = int.Parse(grdGroups.DataKeys[grdGroups.SelectedIndex].Values[0].ToString());
            objblSecurity.DeleteRightForPermission(GroupCode, GetRightsArray(StringList));
            SetRightsToGroups();
        }

    }
    protected void btnRemoveAll_Click(object sender, EventArgs e)
    {
        if (lstRightsToGroups.Items.Count > 0)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstRightsToGroups.Items)
            {
                StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSecurity objblSecurity = new blSecurity();
            int GroupCode = int.Parse(grdGroups.DataKeys[grdGroups.SelectedIndex].Values[0].ToString());
            objblSecurity.DeleteRightForPermission(GroupCode, GetRightsArray(StringList));
            SetRightsToGroups();
        }
    }
    private string[] GetRightsArray(string StringList)
    {
        char[] delimiter = new char[1] { ',' };
        return StringList.Split(delimiter);
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }
    
    protected void grdGroups_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdGroups.PageIndex = e.NewPageIndex;
        GetGroupsData();
    }
  
    protected void grdGroups_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        grdGroups.SelectedIndex = e.NewSelectedIndex;
        GetGroupsData();
        SetRightsToGroups();
        grdGroups.AllowSorting = false;
    }
    protected void grdGroups_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["PermissionSortOrder"] = BindDataUtils.SetSortString(ViewState["PermissionSortOrder"].ToString(), e.SortExpression);
        GetGroupsData();

    }
}
