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

public partial class SysTablesManage_SysTableFiles_Tbl_SugDeliveryManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
        else
        {
            lblError.Text = "";
            lblActivityError.Text = "";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 33, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "DeliveryType";
        ViewState["ActivitySortOrder"] = "ActivityCode";
        GetData();
        GetActivityData();
        ClearActivityFields();
    }
    private void GetData()
    {
        blSysTableFiles objblSysTableFiles = new blSysTableFiles();
        DataView vResult = new DataView(objblSysTableFiles.GetAllDeliveryTypes().Tables[0]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
    }
    private void GetActivityData()
    {
        blSysTableFiles objblSysTableFiles = new blSysTableFiles();
        DataView vResult = new DataView(objblSysTableFiles.GetDeliveryActivityTypes().Tables[0]);
        vResult.Sort = ViewState["ActivitySortOrder"].ToString(); 
        grdActivities.DataSource = vResult;
        grdActivities.DataBind();
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidate(txtDEliveryDesc.Text))
        {
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            objblSysTableFiles.AddDeliveryType(txtDEliveryDesc.Text);
            GetData();
            ClearFields();
        }
    }
    private bool FieldValidate(string Description)
    {
        if (Description.Trim().Length == 0)
        {
            lblError.Text = "אנא הזן תאור משלוח";
            return false;
        }
        return true;
    }
    private void ClearFields()
    {
        txtDEliveryDesc.Text = "";
    }
    private bool ActivityFieldValidate(string Description)
    {
        if (Description.Trim().Length == 0)
        {
            lblActivityError.Text = "אנא הזן תאור פעילות";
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
        TextBox txtTemp = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtDeliveryName");
        if (FieldValidate(txtTemp.Text))
        {
            int DeliveryCode = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            objblSysTableFiles.UpdateDeliveryType(DeliveryCode, txtTemp.Text);
            grdResult.EditIndex = -1;
            GetData();
            ClearFields();
        }
    }
    protected void btnAddActivity_Click(object sender, ImageClickEventArgs e)
    {
        if (ActivityFieldValidate(txtActivityDesc.Text))
        {
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            objblSysTableFiles.AddDeliveryActivityType(txtActivityDesc.Text);
            GetActivityData();
            ClearActivityFields();
        }
    }
    protected void grdActivities_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        TextBox txtTemp = (TextBox)grdActivities.Rows[e.RowIndex].FindControl("txtActivityName");
        if (ActivityFieldValidate(txtTemp.Text))
        {
            int ActivityCode = int.Parse(grdActivities.DataKeys[e.RowIndex].Values[0].ToString());
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            objblSysTableFiles.UpdateDeliveryActivityType(ActivityCode, txtTemp.Text);
            grdActivities.EditIndex = -1;
            GetActivityData();
            ClearActivityFields();
        }
    }
    protected void grdActivities_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdActivities.EditIndex = e.NewEditIndex;
        GetActivityData();
    }
    protected void grdActivities_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdActivities.EditIndex = -1;
        GetActivityData();
    }
    protected void grdActivities_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdActivities.PageIndex = e.NewPageIndex;
        GetActivityData();
    }
    private void ClearActivityFields()
    {
        txtActivityDesc.Text = "";
        tblDeliveryList.Visible = false;
        tblDEliveryToActivities.Visible = false;
        divButtons.Visible = false;
        grdActivities.AllowSorting = true;
    }
    private void SetDeliveriesToActivites()
    {
        tblDeliveryList.Visible = true;
        tblDEliveryToActivities.Visible = true;
        divButtons.Visible = true;
        Label lblName=(Label)grdActivities.SelectedRow.FindControl("lblActivityName");
        lblDEliveryToActivities.Text = "צורות משלוח משויכות ל - " + lblName.Text;
        lblName.ForeColor = System.Drawing.Color.White;
        int ActivityCode = int.Parse(grdActivities.DataKeys[grdActivities.SelectedIndex].Values[0].ToString());
        blSysTableFiles objblSysTableFiles = new blSysTableFiles();
        DataSet dsResult = objblSysTableFiles.GetDeliveriesForActivityType(ActivityCode);
        BindDataUtils.BuildListBox(dsResult.Tables[0], lstDEliveryToActivities, "DeliveryType", "DeliveryDesc", "DeliveryType", "");
        BindDataUtils.BuildListBox(dsResult.Tables[1], lstDeliveryTypes, "DeliveryType", "DeliveryDesc", "DeliveryType", "");
    }
    protected void grdActivities_SelectedIndexChanging(object sender, GridViewSelectEventArgs e)
    {
        grdActivities.SelectedIndex = e.NewSelectedIndex;
        GetActivityData();
        SetDeliveriesToActivites();
        grdActivities.AllowSorting = false;
    }

    protected void btnAddAll_Click(object sender, EventArgs e)
    {
        if (lstDeliveryTypes.Items.Count > 0)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstDeliveryTypes.Items)
            {
                StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            int ActivityCode = int.Parse(grdActivities.DataKeys[grdActivities.SelectedIndex].Values[0].ToString());
            objblSysTableFiles.AddDeliveryTypeForActivity(ActivityCode, GetDeliviriesArray(StringList));
            SetDeliveriesToActivites();
        }
    }
    protected void btnAddChoosen_Click(object sender, EventArgs e)
    {
        if (lstDeliveryTypes.SelectedIndex > -1)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstDeliveryTypes.Items)
            {
                if(typesitem.Selected)
                    StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            int ActivityCode = int.Parse(grdActivities.DataKeys[grdActivities.SelectedIndex].Values[0].ToString());
            objblSysTableFiles.AddDeliveryTypeForActivity(ActivityCode, GetDeliviriesArray(StringList));
            SetDeliveriesToActivites();
        }
    }
    protected void btnRemoveChoosen_Click(object sender, EventArgs e)
    {
        if (lstDEliveryToActivities.SelectedIndex>-1)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstDEliveryToActivities.Items)
            {
                if (typesitem.Selected)
                    StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            int ActivityCode = int.Parse(grdActivities.DataKeys[grdActivities.SelectedIndex].Values[0].ToString());
            objblSysTableFiles.DeleteDeliveryTypeForActivity(ActivityCode, GetDeliviriesArray(StringList));
            SetDeliveriesToActivites();
        }
        
    }
    protected void btnRemoveAll_Click(object sender, EventArgs e)
    {
        if (lstDEliveryToActivities.Items.Count > 0)
        {
            string StringList = "";
            foreach (ListItem typesitem in lstDEliveryToActivities.Items)
            {
                StringList += StringList.Length > 0 ? "," + typesitem.Value : typesitem.Value;
            }
            blSysTableFiles objblSysTableFiles = new blSysTableFiles();
            int ActivityCode = int.Parse(grdActivities.DataKeys[grdActivities.SelectedIndex].Values[0].ToString());
            objblSysTableFiles.DeleteDeliveryTypeForActivity(ActivityCode, GetDeliviriesArray(StringList));
            SetDeliveriesToActivites();
        }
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
    protected void grdActivities_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["ActivitySortOrder"] = BindDataUtils.SetSortString(ViewState["ActivitySortOrder"].ToString(), e.SortExpression);
        GetActivityData();
    }
}
