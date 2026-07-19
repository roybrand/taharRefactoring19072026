using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;

public partial class Controls_PrintPatientClinicsVisitsInfo : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        bool isPreview = Request["isTest"] != null ? true : false;
        if (isPreview)
        {

            grdUnits.Visible = false;
        }
        else
        {
            grdUnits.Visible = true;
            BuildData();
        }

    }
    private void BuildData()
    {
        if (Request["ParamsList"] != null)
        {
            char[] delimiter = new char[1] { ';' };
            string[] ParamsArray = Request["ParamsList"].Split(delimiter);
            long RequestID = 0;

            for (int i = 0; i < ParamsArray.Length; i++)
            {
                if (ParamsArray[i].ToLower().IndexOf("requestid") > -1)
                {
                    string[] ParamValue = ParamsArray[i].Split(new char[1] { '=' });
                    try
                    {
                        RequestID = long.Parse(ParamValue[1]);
                    }
                    catch
                    {

                    }
                }
            }
            if (RequestID > 0)
            {
                BuildData(RequestID);

            }

        }

    }
    private void BuildData(long RequestID)
    {


        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();

        ViewState["RequestID"] = RequestID;
        ViewState["TZNUmber"] = 0;

        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            ViewState["TZNUmber"] = tblResult.Rows[0]["TZNumber"].ToString();
            DateTime DeathDate;
            DateTime.TryParse(tblResult.Rows[0]["DeathDate"].ToString(), out DeathDate);
            ViewState["DeathDate"] = DeathDate;
        }

        GetVisits();
    }

    private void GetVisits()
    {
       // ClinicHistoryInfo objClinicVisits = new ClinicHistoryInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        ClinicHistoryInfoNew objClinicVisits = new ClinicHistoryInfoNew(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        int ClinicsQty = 0;
        int ErrorCode = 0;
        string ErrorMessage = "";
        DataSet dsResult = objClinicVisits.GetPatientClinics(long.Parse(ViewState["TZNUmber"].ToString()), int.Parse(ViewState["Mosad"].ToString()), out ClinicsQty, out ErrorCode,out ErrorMessage);
        ViewState["Units"] = dsResult.Tables[0];
        trNoRowsMesage.Visible = true;
        if (dsResult.Tables[0].Rows.Count == 0)
        {
            if (ErrorMessage.Length > 0)
                lblSearchResult.Text = ErrorMessage;
            else
                lblSearchResult.Text = ErrorCode == 0 ? "לא נמצאו מרפאות בתחום המבוקש" : "הראה שגיאה בשליפת נתוני מרפאות משירות.אנא נסה שוב ";

        }
        else
        {

            lblSearchResult.Text = "רשימת מרפאות אם";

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
        if (grdUnits.Rows.Count > 0 && ((DateTime)ViewState["DeathDate"]) > DateTime.MinValue)
            if (((DateTime)ViewState["DeathDate"]) == DateTime.Parse(grdUnits.DataKeys[grdUnits.Rows.Count - 1].Values[2].ToString())) // last row
            {

                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[3].Text = "תאריך פטירה";
                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[3].Font.Bold = true;
                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[4].Text = "";
                grdUnits.Rows[grdUnits.Rows.Count - 1].Cells[5].Text = "";
            }

    }


}