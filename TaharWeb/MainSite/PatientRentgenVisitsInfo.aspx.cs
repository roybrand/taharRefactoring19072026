using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;


public partial class MainSite_PatientRentgenVisitsInfo : System.Web.UI.Page
{
    private int ClinicCode;
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none;";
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
        
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 59, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        trNoRowsMesage.Visible = false;
        btnCreateRequirements.Visible = false;
        ViewState["SortOrder"] = "UnitCode";
        //HospitalCode = 120;
        if (Utils.isInteger(Request["RequestID"]))
        {
            ViewState["RequestID"] = Request["RequestID"];
            ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
            ViewState["Result"] = tblResult;
            // Get Urgen Taarif Type For request
            DataTable tblRequest = objblRequests.GetRequestGeneralInfo(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
            ViewState["UrgenTaarifType"] = tblRequest.Rows[0]["UrgenTaarifType"].ToString().Length > 0 ? tblRequest.Rows[0]["UrgenTaarifType"].ToString() : "0";


            if (tblResult.Rows.Count > 0)
            {
                inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
                inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
                ViewState["PatientData"] = tblResult;

            }

        }

    }

    protected void GetVisits()
    {
        dsUnitsForOrder.UnitsDataTable tblUnitsList = new dsUnitsForOrder.UnitsDataTable();
        ViewState["VisitsList"] = tblUnitsList;
        DateTime FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue;      

        string OtherMosdot = "";
        string OtherUnits = "";        
        bool isLogical = Session["isLogicalMosad"].ToString().Equals("1");

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
            objCasheManage.GetMosdotLogical();
        DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);

        RentgenVisitsInfo objVisits = new RentgenVisitsInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));        
        DataSet dsResult = objVisits.GetPatientVisits(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), FromDate, out OtherMosdot, out OtherUnits, isLogical, vMosdotLogic, int.Parse(ViewState["GeneralMosad"].ToString()));

        ViewState["RentgenInstitutes"] = dsResult.Tables[0];
        ViewState["RentgenInstituteVisits"] = dsResult.Tables[1];

        //ViewState["Visits"] = dsResult.Tables[1];

        SetRentgenInstitutes();
        if (OtherMosdot.Length > 0)
        {
            lblOtherMosdot.Text = "**קיימים ביקורים במחוזות אחרים: " + OtherMosdot;
        }
        else
            lblOtherMosdot.Text = "";
        if (OtherUnits.Length > 0)
        {
            lblOtherMosdot.Text += ";  יחידות עם קוד יחידה שלא קיים: " + OtherUnits;
        }

    }
    private void SetRentgenInstitutes()
    {
        DataTable tblResult = (DataTable)ViewState["RentgenInstitutes"];
        DataView vResult = new DataView(tblResult);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        //if (grdResult.Rows.Count > 0)
        //{
        //    foreach (GridViewRow myRow in grdResult.Rows)
        //    {
        //        CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
        //        chkTmp.Visible = int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[1].ToString()) == int.Parse(Session["UserMosad"].ToString());
        //        chkTmp.Checked = bool.Parse(grdResult.DataKeys[myRow.RowIndex].Values[5].ToString());
        //    }           
        //}
       

        if (tblResult.Rows.Count == 0)
        {
            trNoRowsMesage.Visible = true;
            tdResult.Attributes["style"] = "width:580px;height:350px;";
            btnCreateRequirements.Visible = false;

        }
        else
        {
            btnCreateRequirements.Visible = true;
            trNoRowsMesage.Visible = false;
            tdResult.Attributes["style"] = "width:580px;height:370px;";
            SetRentgenInstituteVisits(0);
        }
    }

    private void SetRentgenInstituteVisits(int RowNumber)
    {
        RowNumber = RowNumber == 0 ? 1 : RowNumber;
        DataTable tblVisits = ((DataTable)ViewState["RentgenInstituteVisits"]); //.Select("RowNumber = " + RowNumber).CopyToDataTable();
        DataView vVisits = new DataView(tblVisits);
        vVisits.RowFilter = "RowNumber = " + RowNumber;
        //vVisits.Sort = ViewState["SortOrder"].ToString();
        grdVisits.DataSource = vVisits;
        grdVisits.DataBind();

        //if (grdResult.Rows.Count > 0)
        //{
        //    foreach (GridViewRow myRow in grdResult.Rows)
        //    {
        //        CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
        //        chkTmp.Visible = int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[1].ToString()) == int.Parse(Session["UserMosad"].ToString());
        //        chkTmp.Checked = bool.Parse(grdResult.DataKeys[myRow.RowIndex].Values[5].ToString());
        //    }           
        //}


        if (tblVisits.Rows.Count == 0)
        {
            trNoRowsMesage.Visible = true;
            tdResult.Attributes["style"] = "width:580px;height:350px;";
            btnCreateRequirements.Visible = false;
        }
        else
        {
            btnCreateRequirements.Visible = true;
            trNoRowsMesage.Visible = false;
            tdResult.Attributes["style"] = "width:580px;height:370px;";
        }
    }
   

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetVisits();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpFromDate.Text = "";
        tdResult.Attributes["style"] = "width:580px;height:370px;";
        lblOtherMosdot.Text = "";
        btnCreateRequirements.Visible = false;
        grdResult.DataSource = null;
        grdResult.DataBind();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        SetRentgenInstitutes();
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        DataTable tblResult = (DataTable)ViewState["RentgenInstitutes"];
        
        //dsRentgenInstitutes.RentgenInstitutesDataTable tblInstitutesList = 
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        tblUnitsList.Clear();

        foreach (DataRow myRow in tblResult.Rows)
        {
            if (chkAll.Checked)
            {
                dsUnitsForOrder.UnitsRow myFileRow = tblUnitsList.NewUnitsRow();
                myFileRow.UnitCode = int.Parse(myRow["UnitCode"].ToString());
                myFileRow.DoctorName = null;
                myFileRow.DoctorProfesion = null;
                myFileRow.RowID = int.Parse(myRow["RowNumber"].ToString());
                myFileRow.DoctorLicense = 0;
                myFileRow.DoctorProfesionCode = 0;
                myFileRow.Mosad = int.Parse(myRow["Mosad"].ToString());                
                tblUnitsList.Rows.Add(myFileRow);
                myRow["isChecked"] = true;
            }
            else
                myRow["isChecked"] = false;

        }
        ViewState["VisitsList"] = tblUnitsList;
        ViewState["RentgenInstitutes"] = tblResult;
        SetRentgenInstitutes();
        CheckBox tmpAllCheck = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        tmpAllCheck.Checked = chkAll.Checked;
    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        DataTable tblResult = (DataTable)ViewState["RentgenInstitutes"];
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        int RealRowNumber = 0;
        if (!tmpCheck.Checked)
        {
            for (int i = 0; i < tblUnitsList.Rows.Count; i++)
            {
                if (int.Parse(tblUnitsList.Rows[i]["RowID"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()))
                {
                    RealRowNumber = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                    tblUnitsList.Rows[i].Delete();
                    break;
                }
            }
            foreach (DataRow myRow in tblResult.Rows)
            {
                if (int.Parse(myRow["RowNUmber"].ToString()) == RealRowNumber)
                {
                    myRow["isChecked"] = false;
                    break;
                }
            }
        }
        else
        {

            if (tblUnitsList.Select("RowID=" + int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString())).Length == 0)
            {
                dsUnitsForOrder.UnitsRow myFileRow = tblUnitsList.NewUnitsRow();
                myFileRow.UnitCode = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
                myFileRow.DoctorName = grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString();
                myFileRow.DoctorProfesion = grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString();
                myFileRow.RowID = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                RealRowNumber = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                myFileRow.DoctorLicense = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[6].ToString());
                myFileRow.DoctorProfesionCode = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[7].ToString());
                tblUnitsList.Rows.Add(myFileRow);

                foreach (DataRow myRow in tblResult.Rows)
                {
                    if (int.Parse(myRow["RowNUmber"].ToString()) == RealRowNumber)
                    {
                        myRow["isChecked"] = true;
                        break;
                    }
                }
            }
        }

        ViewState["VisitsList"] = tblUnitsList;
        ViewState["RentgenInstitutes"] = tblResult;
        SetRentgenInstitutes();
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        blRequirements objCreate = new blRequirements();

        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;
        objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.MinValue);

       // objCreate.CreateRequirementsFromCommunityVisits(long.Parse(ViewState["RequestID"].ToString()), tblUnitsList, Session["UserName"].ToString(), inpFromDate.Text, inpToDate.Text, RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }
    protected void btnCreateRequirements_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none";
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        if (tblUnitsList.Rows.Count > 0)
        {
            divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        else
        {
            lblMessage.Text = "ליצירת דרישות יש לסמן שורה אחת לפחות";
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
        }

    }
    protected void grdResult_SelectedIndexChanged(object sender, EventArgs e)
    {
        // SetRentgenInstitutestoVisit();
    }
  
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        SetRentgenInstitutes();
    }
    protected void lnkUnitCode_Click(object sender, EventArgs e)
    {
        LinkButton tmpUnitCode = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)tmpUnitCode.Parent.Parent;
        int rowIndex = gvr.RowIndex;
        ViewState["gvRowIndex"] = rowIndex;

        int RowNumber = int.Parse(grdResult.DataKeys[gvr.RowIndex].Values[0].ToString());

        if (ViewState["RowNumber"] != null)
        {
            if (RowNumber != int.Parse(ViewState["RowNumber"].ToString())) 
                //&& int.Parse(ViewState["RowNumber"].ToString()) != 0)
            {
                SetRentgenInstituteVisits(RowNumber);
            }
        }

        ViewState["RowNumber"] = RowNumber;
    }
    protected void grdVisits_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int rowIndex = e.Row.RowIndex;
            ViewState["gvRowIndex"] = rowIndex;
            long ProcedureID = long.Parse(grdResult.DataKeys[rowIndex].Values[1].ToString());
            DataTable tblVisitEvents = ((DataTable)ViewState["RentgenVisitEvents"]).Select("ProcedureID = " + ProcedureID).CopyToDataTable();
            DropDownList tmpVisitEvents = (DropDownList)e.Row.FindControl("inpVisitEvents");
            BindDataUtils.BuildComboBox(tblVisitEvents, tmpVisitEvents, "EventTypeCode", "EventTypeName", "EventTypeName", "");
        }
    }
}