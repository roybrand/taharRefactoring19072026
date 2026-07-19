using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_RequirementUnitReminder : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Visible = false;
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
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 31, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["RequestID"] = Request["RequestID"];
        ViewState["RequirementID"] = Request["RequirementID"];
        ViewState["UnitCode"] = Request["UnitCode"];
        ViewState["UserName"] = Session["UserName"].ToString();
        dsRequirementReminders.RemindersDataTable tblTemp = new dsRequirementReminders.RemindersDataTable();
        ViewState["tblReminders"] = tblTemp;
        SetMainData();
        GetReminders();
        GetRequirements();
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = "<Requirements>";
        dsRequirementReminders.RemindersDataTable tblTemp = (dsRequirementReminders.RemindersDataTable)ViewState["tblReminders"];
        foreach (dsRequirementReminders.RemindersRow myRow in tblTemp.Rows)
        {
            RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' Comment='" + myRow.Comment + "' MerukazID='" + myRow.MerukazID + "'/>";
        }

        RequirementsIncludedXML += "</Requirements>";

        int ReminderPackNumber = 0;
        blRequirements objblRequirements = new blRequirements();
        ReminderPackNumber=objblRequirements.CreateReminders( ViewState["UserName"].ToString(), RequirementsIncludedXML);
       
        tblTemp.Rows.Clear();
        ViewState["tblReminders"] = tblTemp;
        GetReminders();
        GetRequirements();
      
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnSend.ID.Replace("btn", "").Trim()).Tables[0];
            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "ReminderPackNumber=" + ReminderPackNumber + "&Unitmail=" + inpUnitMail.Text + "&UnitFaxmail=" + inpUnitFaxMail.Text;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "refresh", "if (window.opener != null) { window.opener.__doPostBack('refresh',null);}", true);
         
            }
    }
    private void SetMainData()
    {
        blRequirements objRequirements = new blRequirements();
        DataSet dsResult = new DataSet();
        dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["RequirementID"].ToString()),0);
        ViewState["innerStatus"] = dsResult.Tables[0].Rows[0]["InnerStatus"].ToString();
        PageBuilding.SetFieldsDataOnPage(pnlUpdate, "RequirementInfo", true, true, dsResult.Tables[0].Rows[0]);
        BindDataUtils.BuildComboBox(objRequirements.GetDeliveryTypesForReminder().Tables[0], inpSendTypes, "DeliveryType", "DeliveryDesc", "", "");

    }
    private void GetReminders()
    {
        blRequirements objRequirements = new blRequirements();
        DataView vResult = new DataView(objRequirements.GetRemindersForRequestandUnit(long.Parse(ViewState["RequestID"].ToString()), int.Parse(ViewState["UnitCode"].ToString())).Tables[0]);
        vResult.Sort = "RequirementID,TizkoretDate";
        grdReminders.DataSource = vResult;
        grdReminders.DataBind();
        trNoRowsMesage.Visible = grdReminders.Rows.Count == 0;
        GridManipulationSetCheckForReminder();
    }
    private void GetRequirements()
    {
        blRequirements objRequirements = new blRequirements();
        DataView vResult = new DataView(objRequirements.GetRequirementsForReminder(long.Parse(ViewState["RequestID"].ToString()), int.Parse(ViewState["UnitCode"].ToString())).Tables[0]);
        vResult.Sort = "RequirementID";
        grdRequirements.DataSource = vResult;
        grdRequirements.DataBind();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdReminders.PageIndex = e.NewPageIndex;
        GetReminders();
    }
    protected void grdRequirements_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdRequirements.PageIndex = e.NewPageIndex;
        GetRequirements();
    }
    protected void chkToRemind_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        dsRequirementReminders.RemindersDataTable tblTemp = (dsRequirementReminders.RemindersDataTable)ViewState["tblReminders"];
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdRequirements.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
                tblTemp.AddRemindersRow(long.Parse(grdRequirements.DataKeys[tmpRow.RowIndex].Values[0].ToString()), "", int.Parse(grdRequirements.DataKeys[tmpRow.RowIndex].Values[1].ToString()));
        }
        else
        {
            foreach (dsRequirementReminders.RemindersRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdRequirements.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    break;
                }
            }
        }
        ViewState["tblReminders"] = tblTemp;
        GridManipulationSetCheckForReminder();
    }
    private void GridManipulationSetCheckForReminder()
    {
        dsRequirementReminders.RemindersDataTable tblTemp = (dsRequirementReminders.RemindersDataTable)ViewState["tblReminders"];
        foreach (GridViewRow myRow in grdRequirements.Rows)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdRequirements.DataKeys[myRow.RowIndex].Values[0].ToString());
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkToRemind");
            chkTemp.Checked = Row.Length > 0;
        }
        if (tblTemp.Rows.Count > 0)
        {
            btnSend.Enabled = true;
            inpSendTypes.Enabled = true;
        }
        else
        {
            btnSend.Enabled = false;
            inpSendTypes.Enabled = false;
        }
    }
    protected void inpComments_TextChanged(object sender, EventArgs e)
    {
        TextBox tmpText = (TextBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpText.Parent.Parent;
        dsRequirementReminders.RemindersDataTable tblTemp = (dsRequirementReminders.RemindersDataTable)ViewState["tblReminders"];
        foreach (dsRequirementReminders.RemindersRow myRow in tblTemp.Rows)
        {
            if (myRow.RequirementID == long.Parse(grdRequirements.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
            {
                myRow.Comment = tmpText.Text;
                break;
            }
        }
        
        ViewState["tblReminders"] = tblTemp;
    }
}
