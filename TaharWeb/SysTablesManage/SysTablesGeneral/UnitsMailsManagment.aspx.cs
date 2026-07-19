using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using BLLibrary;
using System.Configuration;

public partial class SysTablesManage_SysTablesGeneral_UnitsMailsManagment : System.Web.UI.Page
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
       Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 42, 0, blSecurity.objQueryParams);
   }
    private void FormInit()
    {
        WriteToLog();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["SortOrder"] = "UnitCode";
        ViewState["UnitCode"] = 0;
        inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();
        GetData();
        blSysTablesGeneral objPhoneAreas=new blSysTablesGeneral();
        ViewState["PhonesAreas"] = objPhoneAreas.GetPhoneAreas().Tables[0];
    }

    private void GetData()
    {
        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        DataView vResult = new DataView( objSysTables.GetAllUnitsPerMosadForMails(int.Parse(ViewState["GeneralMosad"].ToString()),int.Parse(ViewState["UnitCode"].ToString()),int.Parse(sltUpdateType.SelectedValue),int.Parse(Session["isLogicalMosad"].ToString())==1).Tables[0]);

        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;  // data from table
        grdResult.DataBind();
        if (grdResult.EditIndex > -1)
        {
            DropDownList sltFaxAreas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltFaxPrefix");
            sltFaxAreas.DataSource = (DataTable)ViewState["PhonesAreas"];
            sltFaxAreas.DataBind();

            sltFaxAreas.SelectedIndex = -1;
            try
            {
                sltFaxAreas.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[1].ToString().Trim()).Selected = true;
            }
            catch 
            {
                
               
            }

            DropDownList sltPhone1Areas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltPhonePrefix1");
            sltPhone1Areas.DataSource = (DataTable)ViewState["PhonesAreas"];
            sltPhone1Areas.DataBind();

            sltPhone1Areas.SelectedIndex = -1;
            try
            {
                sltPhone1Areas.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[3].ToString().Trim()).Selected = true;
            }
            catch
            {


            }

            DropDownList sltPhone2Areas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltPhonePrefix2");
            sltPhone2Areas.DataSource = (DataTable)ViewState["PhonesAreas"];
            sltPhone2Areas.DataBind();

            sltPhone2Areas.SelectedIndex = -1;
            try
            {
                sltPhone2Areas.Items.FindByValue(grdResult.DataKeys[grdResult.EditIndex].Values[4].ToString().Trim()).Selected = true;
            }
            catch
            {


            }                        
        }
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (!grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().ToLower().Equals("autoupdate"))
                myRow.Cells[1].Text = myRow.Cells[1].Text.Trim() + "<span style=\"color:red;font-weight:bold\">**<span>";
        }
        lblComment.Visible = grdResult.Rows.Count > 0;

        blSecurity objblSecurity = new blSecurity();
        grdResult.Columns[0].Visible = objblSecurity.IsObjectPermittedForUser("grdResultCommandField", Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());        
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
        TextBox txtMail = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtEmail");
        TextBox txtContact = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtContactName");
        TextBox txtInterFax = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtInterFax");
        TextBox txtPhone1 = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtPhone1");
        TextBox txtPhone2 = (TextBox)grdResult.Rows[e.RowIndex].FindControl("txtPhone2");


        int Code = int.Parse(grdResult.DataKeys[e.RowIndex].Values[0].ToString());
        DropDownList sltFaxAreas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltFaxPrefix");
        DropDownList sltPhone1Areas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltPhonePrefix1");
        DropDownList sltPhone2Areas = (DropDownList)grdResult.Rows[grdResult.EditIndex].FindControl("sltPhonePrefix2");        

        blSysTablesGeneral objSysTables = new blSysTablesGeneral();
        objSysTables.UpdateUnitForMail(Code, txtMail.Text, txtContact.Text, txtInterFax.Text.Trim(), sltFaxAreas.SelectedValue, txtPhone1.Text.Trim(), sltPhone1Areas.SelectedValue, txtPhone2.Text.Trim(), sltPhone2Areas.SelectedValue, Session["UserName"].ToString());
        grdResult.EditIndex = -1;
        GetData();
       
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpClinic.Text = "";
        ViewState["UnitCode"] = 0;
        sltUpdateType.SelectedIndex = 0;
        GetData();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        char[] delimiter = new char[] { ':' };
        string[] UnitProp = inpClinic.Text.Split(delimiter);
        ViewState["UnitCode"] = 0;
        if (UnitProp.Length == 2)
        {
            int UnitCode = 0;
            int.TryParse(UnitProp[0].Trim(), out UnitCode);
            ViewState["UnitCode"] = UnitCode;
        }
        grdResult.PageIndex = 0;
        GetData();
       
    }
}