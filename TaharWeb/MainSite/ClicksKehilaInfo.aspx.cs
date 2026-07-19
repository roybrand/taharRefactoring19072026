using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;

public partial class MainSite_ClicksKehilaInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
        {
            FormInit();
            GetVisits();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 2, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["RequestID"] = Request["RequestID"];
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        if (tblResult.Rows.Count > 0)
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
        DateTime FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.Today.AddYears(-60);
        DateTime ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
       // PhysioTherapyInfo objPhysioVisits = new PhysioTherapyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        //DataSet dsResult = objPhysioVisits.GetPatientPhysioTherapyInfo(long.Parse(inpTZNumber.Text), FromDate, ToDate, int.Parse(ViewState["Mosad"].ToString()));
        //ViewState["Units"] = dsResult.Tables[0];
        //ViewState["Visits"] = dsResult.Tables[1];

        trNoRowsMesage.Visible = true;//dsResult.Tables[0].Rows.Count == 0;
       // UnitsGrid();

    }
    //private void UnitsGrid()
    //{
    //    grdUnits.DataSource = (DataTable)ViewState["Units"];
    //    grdUnits.DataBind();
    //    if (grdUnits.Rows.Count > 0)
    //    {
    //        grdUnits.SelectedIndex = 0;
    //        SetVisitsToUnits();
    //    }
    //    else
    //    {
    //        grdVisits.DataSource = null;
    //        grdVisits.DataBind();
    //    }
    //}
    //private void SetVisitsToUnits()
    //{
    //    DataView vVisits = new DataView((DataTable)ViewState["Visits"]);
    //    vVisits.RowFilter = "UnitCode=" + grdUnits.DataKeys[grdUnits.SelectedIndex].Values[0].ToString();
    //    vVisits.Sort = "EntranceDate";
    //    grdVisits.DataSource = vVisits;
    //    grdVisits.DataBind();
    //}
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpFromDate.Text = "";
        inpToDate.Text = "";
        GetVisits();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetVisits();
    }
    //protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    grdUnits.PageIndex = e.NewPageIndex;
    //    GetVisits();
    //}

    //protected void grdUnits_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    SetVisitsToUnits();
    //}
    //protected void grdVisits_PageIndexChanging(object sender, GridViewPageEventArgs e)
    //{
    //    grdVisits.PageIndex = e.NewPageIndex;
    //    SetVisitsToUnits();
    //}
}