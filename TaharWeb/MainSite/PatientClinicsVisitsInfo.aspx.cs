using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;


public partial class MainSite_PatientClinicsVisitsInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
        {
            FormInit();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 48, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["DeathDate"] = DateTime.MinValue;
        if (Request["RequestID"] != null)
        {
            ViewState["RequestID"] = Request["RequestID"];

            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
                inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
                ViewState["DeathDate"] = tblResult.Rows[0]["DeathDate"].ToString().Trim().Length > 0 ? DateTime.Parse(tblResult.Rows[0]["DeathDate"].ToString()) : DateTime.MinValue;
            }
        }
        else
        {
            ViewState["RequestID"] = "0";
            ViewState["TZNUmber"] = Request["TZNumber"];
            blRequests objblRequests = new blRequests();
            DataTable tblPatient = objblRequests.GetPersonDemographyData(long.Parse(ViewState["TZNUmber"].ToString())).Tables[0];
            if (tblPatient.Rows.Count > 0)
            {
                inpPacientName.Text = tblPatient.Rows[0]["FullName"].ToString();
                inpTZNumber.Text = tblPatient.Rows[0]["TZNumber"].ToString();
                ViewState["DeathDate"] = tblPatient.Rows[0]["DeathDate"].ToString().Trim().Length > 0 ? DateTime.Parse(tblPatient.Rows[0]["DeathDate"].ToString()) : DateTime.MinValue;
            }
        }
        GetVisits();  
    }

    private void GetVisits()
    {
        //ClinicHistoryInfo objClinicVisits = new ClinicHistoryInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        ClinicHistoryInfoNew objClinicVisits = new ClinicHistoryInfoNew(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        int ClinicsQty;
        int ErrorCode = 0;
        string ErrorMessage = "";
        DataSet dsResult = objClinicVisits.GetPatientClinics(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), out ClinicsQty, out ErrorCode,out ErrorMessage);
        ViewState["Units"] = dsResult.Tables[0];

        if (dsResult.Tables[0].Rows.Count == 0)
        {
            trNoRowsMesage.Visible = true;
            if (ErrorMessage.Length > 0)
                lblSearchResult.Text = ErrorMessage;
            else
                lblSearchResult.Text = ErrorCode == 0 ? "לא נמצאו מרפאות בתחום המבוקש" : "הראה שגיאה בשליפת נתוני מרפאות משירות.אנא נסה שוב ";

            tdResult.Attributes["style"] = "width:500px;height:370px";

        }
        else
        {

            trNoRowsMesage.Visible = true;
            lblSearchResult.Text = " נמצאו " + ClinicsQty + " מרפאות אם למבוטח. ";
            if (ClinicsQty > dsResult.Tables[0].Rows.Count)
                lblSearchResult.Text += " מוצגות " + dsResult.Tables[0].Rows.Count + " מרפאות בלבד";
            tdResult.Attributes["style"] = "width:500px;height:370px";
        }
        UnitsGrid();

    }
    private void UnitsGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["Units"]);
        vResult.Sort = "EnterDate";
        grdUnits.DataSource = vResult;
        grdUnits.DataBind();
        foreach (GridViewRow myRow in grdUnits.Rows)
        {
            if (DateTime.Parse(grdUnits.DataKeys[myRow.RowIndex].Values[2].ToString()) == DateTime.MinValue)
                myRow.Cells[0].Text = "";
            if (int.Parse(grdUnits.DataKeys[myRow.RowIndex].Values[0].ToString()) == 0)
            {
                myRow.Cells[1].Text = "";
                myRow.Cells[3].Text = "לא שייך לכללית";
                myRow.Cells[2].Text = "";
            }
        }
        if (grdUnits.Rows.Count > 0)
            if (((DateTime)ViewState["DeathDate"]) == DateTime.Parse(grdUnits.DataKeys[grdUnits.Rows.Count - 1].Values[2].ToString())) // last row
            {

                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[3].Text = "תאריך פטירה";
                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[3].ForeColor = System.Drawing.Color.Red;
                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[3].Font.Bold = true;

                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[4].Text = "";
                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[5].Text = "";

            }

    }

    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUnits.PageIndex = e.NewPageIndex;
        GetVisits();
    }



}