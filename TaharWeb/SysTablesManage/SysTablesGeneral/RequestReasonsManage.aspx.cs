using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class SysTablesManage_SysTablesGeneral_RequestReasonsManage : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 40, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "ReasonDesc";
        GetRequestStatuses(sltRequestStatus);
        GetData();
    }
    private void GetRequestStatuses(DropDownList tmpList)
    { 
        blSysTablesRequests objSysTables = new blSysTablesRequests();
        tmpList.DataTextField = "StatusDesc";
        tmpList.DataValueField = "StatusCode";
        tmpList.DataSource = objSysTables.GetAllRequestStatuses().Tables[0];
        tmpList.DataBind();
    }
    private void GetData()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataView vResult = new DataView(objSysTables.GetAllReasons().Tables[0]);

        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;  // data from table
        grdResult.DataBind();
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (myRow.RowIndex == grdResult.EditIndex) //edit mode
            {
                CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisManual");
                if (chkTemp != null)
                    chkTemp.Checked = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");
            }
            else  //view mode
            {
                Label lblTemp = (Label)myRow.FindControl("lblisManual");
                if (lblTemp != null)
                    lblTemp.Text = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1") ? "V" : "";
            }
        }
        if(grdResult.EditIndex>-1)
        {
            DropDownList tmpList = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltStatus");
            GetRequestStatuses(tmpList);
            tmpList.SelectedIndex = -1;
            try
            {
                tmpList.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[1].ToString()).Selected = true;
            }
            catch 
            {
               tmpList.SelectedIndex=0;
            }
        }

    }
    private void ClearFields()
    {

        txtReasonLetter.Text = "";
        txtReasonName.Text = "";
        lblError.Text = "";
        sltRequestStatus.SelectedIndex = 0;
        chkisManual.Checked = true;
    }
    private bool FieldValidity()
    {
        lblError.Text = "";

        if (txtReasonName.Text.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין סיבה";
            return false;
        }
        return true;
    }
    private bool GridFieldValidity(string Name)
    {
        lblError.Text = "";
        if (Name.Trim().Length == 0)
        {
            lblError.Text = "חובה להזין סיבה";
            return false;
        }

        return true;
    }
    protected void btnAdd_Click(object sender, ImageClickEventArgs e)
    {
        if (FieldValidity())
        {
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            int isManual = chkisManual.Checked ? 1 : 0;
            objSysTables.AddReason(txtReasonName.Text, int.Parse(sltRequestStatus.SelectedValue), isManual,txtReasonLetter.Text);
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
        TextBox txtTempLetter = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtNameLetter");
        CheckBox chkTemp = (CheckBox)grdResult.Rows[e.RowIndex].FindControl("chkisManual");
        DropDownList tmpList = (DropDownList)grdResult.Rows[e.RowIndex].FindControl("sltStatus");
        if (GridFieldValidity(txtTemp.Text))
        {
            int Code = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
            int isManual = chkTemp.Checked ? 1 : 0;
            blSysTablesGeneral objSysTables = new blSysTablesGeneral();
            objSysTables.UpdateReason(Code, txtTemp.Text, int.Parse(tmpList.SelectedValue),isManual,txtTempLetter.Text);
            grdResult.EditIndex = -1;
            GetData();
            
        }
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }
}