using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;
using DALLibrary.DataSets;

// not in use from 04.08.13  new page is MainSite_PatientHospitalVisits
public partial class MainSite_PatientHospitalsVisits : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divYesNo.Attributes["style"] = "display:none;";
        divYesNoFull.Attributes["style"] = "display:none;";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        if (!IsPostBack)
        {
            FormInit();
          //  GetVisits();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 16, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        btnViewMoreData.Enabled = false;
        trNoRowsMesage.Visible = false;
        btnCreate.Enabled = false;
        ViewState["RequestID"] = Request["RequestID"];
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["AllChecked"] = false;
        ViewState["AllMoreChecked"] = false;
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        btnCreatFullCase.Visible = false;
        if(tblResult.Rows.Count>0)
        {
            inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
            inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
        }
        
    }
    protected void btnHospitals_Click(object sender, EventArgs e)
    {
       
    }
    private void GetVisits()
    {
       // DateTime FromDate=inpFromDate.Text.Trim().Length>0?DateTime.Parse(inpFromDate.Text) :DateTime.Today.AddYears(-60);
       // DateTime ToDate=inpToDate.Text.Trim().Length>0?DateTime.Parse(inpToDate.Text) :DateTime.Today;
       // HospitalVisits objHospitalVisits = new HospitalVisits(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
       // DataTable dsResult = objHospitalVisits.GetPatientHospitalVisits(long.Parse(inpTZNumber.Text), FromDate, ToDate, int.Parse(ViewState["Mosad"].ToString()),0);
       // ViewState["Visits"] = dsResult;
       //// ViewState["Units"] = dsResult.Tables[1];

       // trNoRowsMesage.Visible = dsResult.Rows.Count == 0;
        
       // VisitsGrid();

    }
    private void VisitsGrid()
    {
        DataView vResult=new DataView((DataTable)ViewState["Visits"]);
        if(inpVisitType.SelectedIndex>0)
            vResult.RowFilter = "SystemCode=" + inpVisitType.SelectedValue;
        else
            vResult.RowFilter="";
     
        grdVisits.DataSource = vResult;
        grdVisits.DataBind();
        btnCreatFullCase.Visible = inpVisitType.SelectedIndex > 0 && grdVisits.Rows.Count > 0;
        if (grdVisits.Rows.Count > 0)
        {
            CheckBox AllCheck = (CheckBox)grdVisits.HeaderRow.FindControl("chkisAllChecked");
            CheckBox AllMoreCheck = (CheckBox)grdVisits.HeaderRow.FindControl("chkisAllMoreChecked");
            if (inpVisitType.SelectedIndex > 1)
            {
                btnViewMoreData.Visible = false;
                AllMoreCheck.Visible = false;

            }
            else
            {
                btnViewMoreData.Visible = true;
                AllMoreCheck.Visible = true;
            }
            AllCheck.Checked = (bool)ViewState["AllChecked"];

            AllMoreCheck.Checked = (bool)ViewState["AllMoreChecked"];
            foreach (GridViewRow gridRow in grdVisits.Rows)
            {
                if (!grdVisits.DataKeys[gridRow.RowIndex].Values[1].ToString().Equals("1"))
                {
                    CheckBox chkTemp = (CheckBox)gridRow.FindControl("chkMoreData");
                    chkTemp.Visible = false;
                }

            }
            grdVisits.SelectedIndex = 0;
            tblResult.Visible = true;
           
            SetUnitstoVisit();
        }
        else
        {
            grdUnits.DataSource = null;
            grdUnits.DataBind();
            tblResult.Visible = false;
        }
    }
    private void SetUnitstoVisit()
    {
        DataView vUnits = new DataView((DataTable)ViewState["Units"]);
        vUnits.RowFilter = "VisitNumber='" + grdVisits.DataKeys[grdVisits.SelectedIndex].Values[0].ToString()+"'";
        grdUnits.DataSource = vUnits;
        grdUnits.DataBind();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpFromDate.Text = "";
        inpToDate.Text = "";
        inpVisitType.SelectedIndex = 0;
        ViewState["AllChecked"] = false;
        ViewState["AllMoreChecked"] = false;
        grdUnits.DataSource = null;
        grdUnits.DataBind();
        grdVisits.DataSource = null;
        grdVisits.DataBind();
        btnViewMoreData.Enabled = false;
        trNoRowsMesage.Visible = false;
        btnCreate.Enabled = false;
        //GetVisits();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["AllChecked"] = false;
        ViewState["AllMoreChecked"] = false;
        GetVisits();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdVisits.PageIndex = e.NewPageIndex;
        VisitsGrid();
    }
   
    protected void grdUnits_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUnits.PageIndex = e.NewPageIndex;
        SetUnitstoVisit();
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        ViewState["AllChecked"] = chkAll.Checked;
        
        DataTable Visits = (DataTable)ViewState["Visits"];
        foreach (DataRow VisitRow in Visits.Rows)
        {
            if (inpVisitType.SelectedIndex == 0)
            {
                VisitRow["isChoosen"] = chkAll.Checked;
                if(chkAll.Checked)
                    VisitRow["isMoreData"] = chkAll.Checked;
            }
            else if (int.Parse(VisitRow["SystemCode"].ToString()) == inpVisitType.SelectedIndex)
            {
                VisitRow["isChoosen"] = chkAll.Checked;
                if (int.Parse(VisitRow["SystemCode"].ToString()) == 1)   // ispuz
                {
                    VisitRow["isMoreData"] = chkAll.Checked;
                }
            }

        }
        ViewState["Visits"] = Visits;
        btnCreate.Enabled = (Visits.Select("isChoosen=True")).Length > 0;
        VisitsGrid();
        
    }
    protected void chkisAllMoreChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkTemp = (CheckBox)sender;
        ViewState["AllMoreChecked"] = chkTemp.Checked;
        DataTable Visits = (DataTable)ViewState["Visits"];
        foreach (DataRow VisitRow in Visits.Rows)
        {
            if ((bool)VisitRow["isChoosen"] == chkTemp.Checked || !(bool)VisitRow["isChoosen"]) 
                 VisitRow["isMoreData"] = chkTemp.Checked;
        }
        ViewState["Visits"] = Visits;
        btnViewMoreData.Enabled = (Visits.Select("isMoreData=True")).Length > 0;

        VisitsGrid();
       
    }
    protected void chkChoose_CheckedChanged(object sender, EventArgs e)
    {

        CheckBox chkTemp = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)chkTemp.Parent.Parent;
        string VisitNumber = grdVisits.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        DataTable Visits= (DataTable)ViewState["Visits"];
        foreach (DataRow VisitRow in Visits.Rows)
        {
            if (VisitRow["VisitNumber"].ToString().Equals(VisitNumber))
            {
                VisitRow["isChoosen"] = chkTemp.Checked;
                if (int.Parse(VisitRow["SystemCode"].ToString()) == 1 && chkTemp.Checked)   // ispuz
                {
                    VisitRow["isMoreData"] = chkTemp.Checked;
                }
                break;
            }
        }
        ViewState["Visits"] = Visits;
        btnCreate.Enabled = (Visits.Select("isChoosen=True")).Length > 0;
        VisitsGrid();
    }
    protected void chkMoreData_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkTemp = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)chkTemp.Parent.Parent;
        string VisitNumber = grdVisits.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        DataTable Visits = (DataTable)ViewState["Visits"];
        foreach (DataRow VisitRow in Visits.Rows)
        {
            if (VisitRow["VisitNumber"].ToString().Equals(VisitNumber))
            {
                if ((bool)VisitRow["isChoosen"] == chkTemp.Checked || !(bool)VisitRow["isChoosen"]) 
                    VisitRow["isMoreData"] = chkTemp.Checked;
                break;
            }
        }
        ViewState["Visits"] = Visits;
        btnViewMoreData.Enabled = (Visits.Select("isMoreData=True")).Length > 0;
       
        VisitsGrid();
    }
    protected void lnkVisits_Click(object sender, EventArgs e)
    {
        LinkButton lnkChoose = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkChoose.Parent.Parent;
        grdVisits.SelectedIndex = tmpRow.RowIndex;
        SetUnitstoVisit();
    }
    protected void btnViewMoreData_Click(object sender, EventArgs e)
    {
        getAdditionalProps();
    }
    private void getAdditionalProps()
    {
        HospitalVisits objHospitalVisits = new HospitalVisits(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        ViewState["Units"] = objHospitalVisits.GetPatientHospitalVisitsMoreData(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()),
                                               (DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsDataTable)ViewState["Units"],
                                               (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"], 71600);   // for test
        VisitsGrid();
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        if(inpVisitType.SelectedIndex==0 ||inpVisitType.SelectedIndex==1)
             getAdditionalProps();
        string VisitsXML = "<Visits>";
        string UnitsXML = "<Units>";
        DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits = (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"];
        DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsDataTable tblUnits = (DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsDataTable)ViewState["Units"];
        foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
        {
            if (myRow.isChoosen)
            {
                if (myRow.SystemCode == int.Parse(inpVisitType.SelectedValue) || int.Parse(inpVisitType.SelectedValue) == 0)
                {
                    VisitsXML += "<Visit VisitNumber='" + myRow.VisitNumber + "' SystemCode='" + myRow.SystemCode + "' />";
                    DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsRow[] Units = (DALLibrary.DataSets.dsHospitalVisits.VisitsInUnitsRow[])tblUnits.Select("VisitNumber='" + myRow.VisitNumber + "'");
                    for (int i = 0; i < Units.Length; i++)
                    {
                        DateTime StateDate, IvhunDate;
                        DateTime.TryParse(Units[i].StateDate, out StateDate);
                        DateTime.TryParse(Units[i].IvhunDate, out IvhunDate);

                        UnitsXML += "<Unit VisitNumber='" + myRow.VisitNumber + "' UnitCode='" + Units[i].UnitCode +
                                                         "' EntranceDate='" + Units[i].EntranceDate.ToString("MM/dd/yyyy") +
                                                         "' ExitDate='" + Units[i].ExitDate.ToString("MM/dd/yyyy") + "' StateStatusCode='" + Units[i].StateStatusCode +
                                                         "' StateDate='" + StateDate.ToString("MM/dd/yyyy") + "' IvhunStatusCode='" + Units[i].IvhunStatusCode +
                                                         "' IvhunDate='" + IvhunDate.ToString("MM/dd/yyyy") + "' PlacementCode='" + Units[i].PlacementCode + "' SystemCode='" + myRow.SystemCode + "'/>";
                    }
                }
            }

        }

        VisitsXML += "</Visits>";
        UnitsXML += "</Units>";

        blRequirements objblRequirements = new blRequirements();
//        objblRequirements.CreateRequirementsFromHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXML, UnitsXML, long.Parse(ViewState["RequestID"].ToString()));
      
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
    }
    protected void btnCreatFullCase_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNoFull.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
    }

    protected void btnYesFull_Click(object sender, EventArgs e)
    {
        string VisitsXML = "<Visits>";
       
        DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits = (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"];
        foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
        {
           
                if (myRow.SystemCode == int.Parse(inpVisitType.SelectedValue))
                {
                    VisitsXML += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                }
          

        }

        VisitsXML += "</Visits>";
      

        blRequirements objblRequirements = new blRequirements();
      //  objblRequirements.CreateRequirementsForFullHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXML, long.Parse(ViewState["RequestID"].ToString()),int.Parse(inpVisitType.SelectedValue));

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }

    protected void grdUnits_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}
