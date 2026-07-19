using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class SysTablesManage_SysTablesGeneral_MorServicesManage : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 60, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["SortOrder"] = "ServiceName";
        blSysTablesGeneral objPhoneAreas = new blSysTablesGeneral();
       
        GetData();
    }

    private void GetData()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataView vResult = new DataView(objSysTables.GetMorServices().Tables[0]);

        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;  // data from table
        grdResult.DataBind();
        if (grdResult.EditIndex > -1)
        {
           
            try
            {
                CheckBox chkisActive = (CheckBox)grdResult.Rows[grdResult.EditIndex].FindControl("chkisActive");
                chkisActive.Checked = grdResult.DataKeys[grdResult.EditIndex].Values[2].ToString().Equals("1");
            }
            catch
            {

            }


        }
        foreach (GridViewRow grdRow in grdResult.Rows)
        {
            LinkButton lnkTemp = (LinkButton)grdRow.FindControl("lnkButton");
            lnkTemp.Visible = grdResult.DataKeys[grdRow.RowIndex].Values[3].ToString().Equals("1");
        }



    }
    private void ClearFields()
    {

        txtServiceName.Text = "";
        lblError.Text = "";
       
    }
    private bool FieldValidity()
    {
        lblError.Text = "";

        if (txtServiceName.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין שם שירות";
            return false;
        }
    
        return true;
    }
    private bool GridFieldValidity(string Name)
    {
        lblError.Text = "";

        if (Name.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין שם שירות";
            return false;
        }
       
        return true;
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidity())
        {
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.UpdateMorServices(0, txtServiceName.Text, Session["UserName"].ToString(), 1);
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
       
        int isActive = ((CheckBox)grdResult.Rows[e.RowIndex].FindControl("chkisActive")).Checked == true ? 1 : 0;

        if (GridFieldValidity(txtTemp.Text))
        {
            int RowID = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());

            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.UpdateMorServices(RowID, txtTemp.Text, Session["UserName"].ToString(), isActive);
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
        inpServiceName.Text = grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString();
        ViewState["CurrentRowID"] = grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        GetHistoryData();
    }
    private void GetHistoryData()
    {
        blSysTablesGeneral objFiles = new blSysTablesGeneral();
        DataSet dsFileTypes = objFiles.GetMorServicesHistory(int.Parse(ViewState["CurrentRowID"].ToString()));
       
        grdUserFileTypes.DataSource = dsFileTypes.Tables[0];
        grdUserFileTypes.DataBind();
        ModalPopupProps.Show();
    }

    protected void btnExit_Click(object sender, EventArgs e)
    {
        ModalPopupProps.Hide();
    }
}