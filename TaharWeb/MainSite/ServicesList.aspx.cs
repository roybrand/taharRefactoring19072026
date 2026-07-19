using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using BLLibrary;



using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using DALLibrary.DataSets;
using System.Text;
using System.Text.RegularExpressions;
using DALLibrary;

public partial class MainSite_LogServices : System.Web.UI.Page
{
    
    //Connection String from web.config File  
    //string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;
    //SqlConnection con;
    //SqlDataAdapter adapt;
    DataTable dt;
    DataSet ds;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ShowData();
            setDataCombo();
        }
    }
    protected void GetData()
    {
       
        blLogUtility objLogUtility = new blLogUtility();
        string hebServiceValue = "";
        if (cmbSearchHebService.SelectedValue != string.Empty &&  cmbSearchHebService.SelectedValue != "0")
            hebServiceValue = cmbSearchHebService.SelectedItem.Text;
       dt = objLogUtility.GetvLogServicesByParams(txtSearchService.Text, hebServiceValue, txtSearchMessage.Text, txtSearcFreeText.Text);
        if (dt.Rows.Count > 0)
        {
            GridResult.DataSource = dt;

            GridResult.DataBind();
        }
    }
    //ShowData method for Displaying Data in Gridview  
    protected void ShowData()
    {


        //blLogUtility objLogUtility = new blLogUtility();
        //dt = objLogUtility.GetvLogServices().Tables[0];
        //if (dt.Rows.Count > 0)
        //{
        //    GridResult.DataSource = dt;

        //    GridResult.DataBind();
        //}
        GetData();
    }

    protected void GridView1_RowEditing(object sender, System.Web.UI.WebControls.GridViewEditEventArgs e)
    {
        //NewEditIndex property used to determine the index of the row being edited.  
        GridResult.EditIndex = e.NewEditIndex;
        ShowData();
    }
    protected void GridView1_RowUpdating(object sender, System.Web.UI.WebControls.GridViewUpdateEventArgs e)
    {
        //Finding the controls from Gridview for the row which is going to update  
        Label id = GridResult.Rows[e.RowIndex].FindControl("lbl_Id") as Label;
        //TextBox service = GridResult.Rows[e.RowIndex].FindControl("txt_Service") as TextBox;
        //TextBox hebService = GridResult.Rows[e.RowIndex].FindControl("txt_HebService") as TextBox;
        //TextBox description = GridResult.Rows[e.RowIndex].FindControl("txt_Description") as TextBox;
        TextBox userMessage = GridResult.Rows[e.RowIndex].FindControl("txt_UserMessage") as TextBox;
        string updateUser = Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString();
       
        //con = new SqlConnection(cs);
        //con.Open();
        //updating the record  
        //SqlCommand cmd = new SqlCommand("Update LogServices set Service='" + service.Text + "',HebService='" + hebService.Text + "' where Id=" + Convert.ToInt32(id.Text), con);
        //cmd.ExecuteNonQuery();
        //con.Close();
        //Setting the EditIndex property to -1 to cancel the Edit mode in Gridview  
        blLogUtility objLogUtility = new blLogUtility();
        objLogUtility.UpdateLogService(Convert.ToInt32(id.Text),   userMessage.Text, updateUser);


        GridResult.EditIndex = -1;
        //Call ShowData method for displaying updated data  
        ShowData();
    }
    protected void GridView1_RowCancelingEdit(object sender, System.Web.UI.WebControls.GridViewCancelEditEventArgs e)
    {
        //Setting the EditIndex property to -1 to cancel the Edit mode in Gridview  
        GridResult.EditIndex = -1;
        ShowData();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            //GridResult.PageIndex = 0;
            //SetSearchParams();
            GetData();
            //ShowData();
        }
    }
    protected void cmbSearchHebService_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void setDataCombo()
    {
        DataTable tblHebService =  new DataTable();
        blLogUtility objLogUtility = new blLogUtility();
        tblHebService = objLogUtility.GetHebServices();
       
        //tblUpdateUsers = obj.GetUpdateUsersPerMosad(Session["isLogicalMosad"].Equals("0") ? 0 : int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpMosad.SelectedValue)).Tables[0];
        cmbSearchHebService.DataValueField = "RowId";
        cmbSearchHebService.DataTextField = "HebService";
        cmbSearchHebService.DataSource = tblHebService;//tblUpdateUsers;
        cmbSearchHebService.DataBind();
    }
    private bool ValidateField()
    {
        //string Error = "";
        //divMessage.Visible = false;

        //// checking fields
        //if (Error.Trim().Length > 0)
        //{
        //    divMessage.Visible = true;
        //    lblMessage.Text = Error;
        //    return false;
        //}

        return true;
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        //Session["RequestersSearchParams"] = null;
        ClearFields();
        ShowData();
    }
    private void ClearFields()
    {
        txtSearchService.Text = string.Empty;
        txtSearchMessage.Text = string.Empty;
        txtSearcFreeText.Text = string.Empty;
        //cmbSearchHebService.DataSource = null;
        cmbSearchHebService.SelectedIndex = -1;

        //blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        //DataSet dsDPTables = objblSysTablesRequests.GetRequesterSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()));
        //PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        //if (Session["RequestersSearchParams"] == null)
        //{
        //    PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestersManage", false, true, null);
        //    inpDept.Checked = false;
        //    inpPermanent.Checked = true;
        //    inpRequesterName.Text = "";
        //    SetSearchParams();
        //}
        //else
        //{
        //    DataRow tmpRow = (DataRow)Session["RequestersSearchParams"];
        //    PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestersManage", true, true, tmpRow);
        //}

        //grdResult.DataSource = null;
        //grdResult.DataBind();
        //tblPaging.Visible = false;
    }
}