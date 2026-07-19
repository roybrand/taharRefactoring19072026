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
using System.Web.UI.HtmlControls;

public partial class MainSite_PatientHospitalVisits : System.Web.UI.Page
{
    public static string ScrollPos = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();
        SessionCheck();
        divYesNo.Attributes["style"] = "display:none;";
        divYesNoFull.Attributes["style"] = "display:none;";
        divYesNoLetterVisits.Attributes["style"] = "display:none;";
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
        trNoRowsMesage.Visible = false;
        //btnCreate.Enabled = false;
        ViewState["RequestID"] = Request["RequestID"];
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["AllChecked"] = false;
        ViewState["AllMoreChecked"] = false;
        ViewState["SortOrder"] = "EntranceDate desc";
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];

        // Get Urgen Taarif Type For request
        DataTable tblRequest = objblRequests.GetRequestGeneralInfo(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        ViewState["UrgenTaarifType"] = tblRequest.Rows[0]["UrgenTaarifType"].ToString().Length > 0 ? tblRequest.Rows[0]["UrgenTaarifType"].ToString() : "0";
        ViewState["RequestSignDate"] = tblRequest.Rows[0]["RequestSignDate"].ToString();
        ViewState["ZakautCode"] = tblRequest.Rows[0]["ZakautCode"].ToString();
        ViewState["RequesterGroup"] = tblRequest.Rows[0]["RequesterGroup"].ToString();

        PsycoRestrictionMessage1.SetisPsyhoRestriction(int.Parse(tblRequest.Rows[0]["PsychRestriction"].ToString()) == 1);
        btnCreatFullCase.Visible = false;
        if (tblResult.Rows.Count > 0)
        {
            inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
            inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
        }

    }

    private void GetVisits()
    {
        DateTime FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.Today.AddYears(-60);
        DateTime ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        HospitalVisits objHospitalVisits = new HospitalVisits(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));

        string ErrorMessage = "";
        DataTable dsResult = objHospitalVisits.GetPatientHospitalVisits(long.Parse(inpTZNumber.Text), FromDate, ToDate, int.Parse(ViewState["Mosad"].ToString()), 71600,out ErrorMessage);
        if (ErrorMessage.Length == 0)
        {
            foreach (DataRow MyRow in dsResult.Rows)
            {
                MyRow["EntranceDate"] = DateTime.Parse(MyRow["EntranceDate"].ToString()) != DateTime.MinValue ? MyRow["EntranceDate"] : DBNull.Value;
                MyRow["ExitDate"] = DateTime.Parse(MyRow["ExitDate"].ToString()) != DateTime.MinValue ? MyRow["ExitDate"] : DBNull.Value;
                MyRow["EntranceDateUnit"] = DateTime.Parse(MyRow["EntranceDateUnit"].ToString()) != DateTime.MinValue ? MyRow["EntranceDateUnit"] : DBNull.Value;
                MyRow["ExitDateUnit"] = DateTime.Parse(MyRow["ExitDateUnit"].ToString()) != DateTime.MinValue ? MyRow["ExitDateUnit"] : DBNull.Value;
            }
            ViewState["Visits"] = dsResult;



            VisitsGrid();
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblSearchResult.Text = ErrorMessage;
        }

    }
    private void VisitsGrid()
    {
        int NotAllowVisits = 0;
        bool isButtonsVisible = true;
        DataView vResult = new DataView((DataTable)ViewState["Visits"]);
        if (inpVisitType.SelectedIndex > 0)
            vResult.RowFilter = "SystemCode=" + inpVisitType.SelectedValue;
        else
            vResult.RowFilter = "";
        vResult.Sort = ViewState["SortOrder"].ToString();
        trNoRowsMesage.Visible = vResult.Count == 0;
        grdVisits.DataSource = vResult;
        grdVisits.DataBind();
        btnCreatFullCase.Visible = grdVisits.Rows.Count > 0;
        if (grdVisits.Rows.Count > 0)
        {

            DataView vMizurResult = new DataView(GetPatientMizurData());

            CheckBox AllCheck = (CheckBox)grdVisits.HeaderRow.FindControl("chkisAllChecked");
            string tmpVisitNumber = "";
            AllCheck.Checked = (bool)ViewState["AllChecked"];
            foreach (GridViewRow gridRow in grdVisits.Rows)
            {
                if (tmpVisitNumber.Equals(grdVisits.DataKeys[gridRow.RowIndex].Values[0].ToString()))
                {
                    CheckBox chkTemp = (CheckBox)gridRow.FindControl("chkChoose");
                    chkTemp.Visible = false;
                }
                else
                {
                    tmpVisitNumber = grdVisits.DataKeys[gridRow.RowIndex].Values[0].ToString();
                }
                if (int.Parse(grdVisits.DataKeys[gridRow.RowIndex].Values[9].ToString()) > 0)
                {
                    // LinkButton lnkTemp = (LinkButton)grdVisits.Rows[gridRow.RowIndex].FindControl("lnkVisits");
                    grdVisits.Rows[gridRow.RowIndex].Cells[1].BackColor = System.Drawing.Color.Red;
                    grdVisits.Rows[gridRow.RowIndex].Cells[1].ToolTip = "ביקור חסוי";
                }
                else if (int.Parse(grdVisits.DataKeys[gridRow.RowIndex].Values[10].ToString()) == 0)
                {
                    NotAllowVisits++;
                    CheckBox chkTemp = (CheckBox)gridRow.FindControl("chkChoose");
                    chkTemp.Visible = false;
                    grdVisits.Rows[gridRow.RowIndex].Cells[1].BackColor = System.Drawing.Color.Yellow;
                    grdVisits.Rows[gridRow.RowIndex].Cells[1].ToolTip = "לא היה ביקור בפועל";
                }
                else if (Boolean.Parse(grdVisits.DataKeys[gridRow.RowIndex].Values[11].ToString()) == true)
                {
                    NotAllowVisits++;
                    CheckBox chkTemp = (CheckBox)gridRow.FindControl("chkChoose");
                    chkTemp.Visible = false;
                    grdVisits.Rows[gridRow.RowIndex].Cells[1].BackColor = System.Drawing.Color.Orange;
                    grdVisits.Rows[gridRow.RowIndex].Cells[1].ToolTip = "קוד יחידה שגוי או לא קיים ";
                }
                LinkButton lnkMizur = (LinkButton)gridRow.FindControl("lnkSystemCodeDesc");
                Label lblMizur= (Label)gridRow.FindControl("inpSystemCodeDesc");
                vMizurResult.RowFilter= "admissionNumber='"+grdVisits.DataKeys[gridRow.RowIndex].Values["VisitNumber"].ToString()+"'";
                // has mizur data for visit
                if (vMizurResult.Count > 0)
                {
                    lblMizur.Visible = false;
                    lnkMizur.Visible = true;
                }
                else
                {
                    lblMizur.Visible = true;
                    lnkMizur.Visible = false;
                }
            }

            grdVisits.SelectedIndex = 0;
            tblResult.Visible = true;
            CheckBox chkAllTemp = (CheckBox)grdVisits.HeaderRow.FindControl("chkisAllChecked");
            if (vResult.Count == NotAllowVisits)
            {
                isButtonsVisible = false;
                chkAllTemp.Visible = false;
            }
            else
            {
                isButtonsVisible = true;
                chkAllTemp.Visible = true;
            }

        }
        else
        {
            isButtonsVisible = false;
            tblResult.Visible = false;
        }
        if (isButtonsVisible)
        {
            btnCreate.Visible = true;
            btnVisitsHospLetter.Visible = true;
            btnCreatFullCase.Visible = true;
        }
        else
        {
            btnCreate.Visible = false;
            btnVisitsHospLetter.Visible = false;
            btnCreatFullCase.Visible = false;
        }
    }
    private DataTable GetPatientMizurData()
    {
        blRequirements objATD = new blRequirements();
        long TZNumber = 0;
        long.TryParse(inpTZNumber.Text, out TZNumber);
        return objATD.GetPatientMizurData(int.Parse(ViewState["Mosad"].ToString()), TZNumber, "").Tables[0];
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpFromDate.Text = "";
        inpToDate.Text = "";
        inpVisitType.SelectedIndex = 0;
        ViewState["AllChecked"] = false;

        grdVisits.DataSource = null;
        grdVisits.DataBind();
        trNoRowsMesage.Visible = false;
        // btnCreate.Enabled = false;
        //GetVisits();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        ViewState["AllChecked"] = false;
        trNoRowsMesage.Visible = false;
        //btnCreate.Enabled = false;
        GetVisits();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdVisits.PageIndex = e.NewPageIndex;
        VisitsGrid();
    }


    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        ViewState["AllChecked"] = chkAll.Checked;

        DataTable Visits = (DataTable)ViewState["Visits"];
        foreach (DataRow VisitRow in Visits.Rows)
        {
            if (int.Parse(VisitRow["isAppeared"].ToString()) > 0)
            {
                if (inpVisitType.SelectedIndex == 0)
                {
                    VisitRow["isChoosen"] = chkAll.Checked;
                    if (chkAll.Checked)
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

        }
        ViewState["Visits"] = Visits;
        //    btnCreate.Enabled = (Visits.Select("isChoosen=True")).Length > 0;
        VisitsGrid();

    }
    protected void chkChoose_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkTemp = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)chkTemp.Parent.Parent;
        string VisitNumber = grdVisits.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        string SystemCodeDesc = ((Label)tmpRow.FindControl("inpSystemCodeDesc")).Text;

        DataTable Visits = (DataTable)ViewState["Visits"];
        foreach (DataRow VisitRow in Visits.Rows)
        {
            if (VisitRow["VisitNumber"].ToString().Equals(VisitNumber) && VisitRow["SystemCodeDesc"].ToString().Equals(SystemCodeDesc))
            {
                VisitRow["isChoosen"] = chkTemp.Checked;
                break;
            }
        }
        ViewState["Visits"] = Visits;
        btnCreate.Enabled = (Visits.Select("isChoosen=True")).Length > 0;
        VisitsGrid();
    }






    private bool BuildCheckedVisits()
    {
        if (ViewState["Visits"] == null)
            return false;
        else
        {
            DataTable Visits = (DataTable)ViewState["Visits"];
            string VisitTemp = "";
            foreach (GridViewRow myRow in grdVisits.Rows)
            {

                CheckBox chkTemp = (CheckBox)myRow.FindControl("chkChoose");
                string VisitNumber = grdVisits.DataKeys[myRow.RowIndex].Values[0].ToString();
                if (!VisitTemp.Equals(VisitNumber))
                {
                    foreach (DataRow VisitRow in Visits.Rows)
                    {
                        if (VisitRow["VisitNumber"].ToString().Equals(VisitNumber))
                        {
                            VisitRow["isChoosen"] = chkTemp.Checked;

                        }
                    }
                    VisitTemp = VisitNumber;
                }
            }
            ViewState["Visits"] = Visits;
            return (Visits.Select("isChoosen=True")).Length > 0;
        }
    }

    protected void btnYesSave_Click(object sender, EventArgs e)
    {

        string VisitsXML = "<Visits>", VisitsXMLLowTaarif = "<Visits>";
        string UnitsXML = "<Units>", UnitsXMLLowTaarif = "<Units>";
        string CurrentVisitNumber = "";
        DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits = (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"];

        //////   calculate tarif by dates range 24.03.19
        blSysTablesGeneral objGlob = new blSysTablesGeneral();
        DataTable tblGlobParam = objGlob.GetParamProps("YearsForDataForLowTarif").Tables[0];
        int YearBeforeForData = 0, ZakautCode, RequesterGroup;
        bool ishasLastYears = false, ishasOtherYears = false;
        if (tblGlobParam.Rows.Count > 0)
            YearBeforeForData = int.Parse(tblGlobParam.Rows[0]["ParamValue"].ToString());

        int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
        int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
        DateTime RequestSignDate, FromDate, ToDate, DateForTwoRequirements;
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
        DateTime.TryParse(inpFromDate.Text, out FromDate);
        DateTime.TryParse(inpToDate.Text, out ToDate);
        if (ToDate == DateTime.MinValue)
            ToDate = RequestSignDate;
        DateForTwoRequirements = RequestSignDate.AddYears(-YearBeforeForData);

      

        foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
        {
            if (myRow.isChoosen)
            {
                if (myRow.SystemCode == int.Parse(inpVisitType.SelectedValue) || int.Parse(inpVisitType.SelectedValue) == 0)
                {
                    if (!CurrentVisitNumber.Equals(myRow.VisitNumber))
                    {
                        if ((RequesterGroup == 1 || RequesterGroup == 20) && myRow.EntranceDate >= DateForTwoRequirements && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022)) // last 5 years ZakautCode == 1 && 
                        {
                                VisitsXMLLowTaarif += "<Visit VisitNumber='" + myRow.VisitNumber + "' SystemCode='" + myRow.SystemCode + "' />";
                                ishasLastYears = true;

                        }
                        else
                        {
                            VisitsXML += "<Visit VisitNumber='" + myRow.VisitNumber + "' SystemCode='" + myRow.SystemCode + "' />";
                            ishasOtherYears = true;
                        }

                        CurrentVisitNumber = myRow.VisitNumber;
                    }
                    if (myRow.VisitNumber.Equals(CurrentVisitNumber))
                    {
                        DateTime StateDate, IvhunDate;

                        DateTime.TryParse(myRow.StateDate, out StateDate);
                        DateTime.TryParse(myRow.IvhunDate, out IvhunDate);
                        string strEntranceDate, strExitDate, strStateDate, strIvhunDate;
                        try
                        {
                            strEntranceDate = myRow.EntranceDateUnit.ToString("MM/dd/yyyy");
                        }
                        catch
                        {

                            strEntranceDate = "";
                        }
                        try
                        {
                            strExitDate = myRow.ExitDateUnit.ToString("MM/dd/yyyy");
                        }
                        catch
                        {

                            strExitDate = "";
                        }



                        strStateDate = StateDate == DateTime.MinValue ? "" : StateDate.ToString("MM/dd/yyyy");
                        strIvhunDate = IvhunDate == DateTime.MinValue ? "" : IvhunDate.ToString("MM/dd/yyyy");

                        if ((RequesterGroup == 1 || RequesterGroup == 20) && myRow.EntranceDate >= DateForTwoRequirements && ishasLastYears)  // last 5 years ZakautCode == 1 && 
                            UnitsXMLLowTaarif += "<Unit VisitNumber='" + myRow.VisitNumber + "' UnitCode='" + myRow.UnitCode +
                                                         "' EntranceDate='" + strEntranceDate +
                                                         "'  ExitDate='" + strExitDate + "' StateStatusCode='" + myRow.StateStatusCode +
                                                         "' StateDate='" + strStateDate + "' IvhunStatusCode='" + myRow.IvhunStatusCode +
                                                         "' IvhunDate='" + strIvhunDate + "' PlacementCode='" + myRow.PlacementCode + "' SystemCode='" + myRow.SystemCode + "' ConfidenceVisit='" + myRow.ConfidentialVisit + "'/>";
                        else
                            UnitsXML += "<Unit VisitNumber='" + myRow.VisitNumber + "' UnitCode='" + myRow.UnitCode +
                                                       "' EntranceDate='" + strEntranceDate +
                                                       "'  ExitDate='" + strExitDate + "' StateStatusCode='" + myRow.StateStatusCode +
                                                       "' StateDate='" + strStateDate + "' IvhunStatusCode='" + myRow.IvhunStatusCode +
                                                       "' IvhunDate='" + strIvhunDate + "' PlacementCode='" + myRow.PlacementCode + "' SystemCode='" + myRow.SystemCode + "' ConfidenceVisit='" + myRow.ConfidentialVisit + "'/>";

                    }
                }
            }

        }

       
        blRequirements objblRequirements = new blRequirements();
        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;
        objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.MinValue);


        if (ishasLastYears)  //  for low taarif last 5 years
        {
            VisitsXMLLowTaarif += "</Visits>";
            UnitsXMLLowTaarif += "</Units>";
            objblRequirements.CreateRequirementsFromHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXMLLowTaarif, UnitsXMLLowTaarif, long.Parse(ViewState["RequestID"].ToString()), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));
        }

        if (ishasOtherYears)
        {
            VisitsXML += "</Visits>";
            UnitsXML += "</Units>";
            objblRequirements.CreateRequirementsFromHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXML, UnitsXML, long.Parse(ViewState["RequestID"].ToString()), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));
        }

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }

    protected void btnCreate_Click(object sender, EventArgs e)
    {
        CheckBox chkAll;

        if (grdVisits.HeaderRow == null)
        {
            chkAll = new CheckBox();
            chkAll.Checked = false;
        }
        else
            chkAll = (CheckBox)grdVisits.HeaderRow.FindControl("chkisAllChecked");
        bool isChecked = true;
        if (!chkAll.Checked)
        {
            isChecked = BuildCheckedVisits();
        }
        if (isChecked)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
            divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = "יש לסמן לפחות ביקור אחד ליצירת דרישות";
        }
    }
    protected void btnCreatFullCase_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNoFull.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
    }

    protected void btnYesFull_Click(object sender, EventArgs e)
    {
        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;

        
        //////   calculate tarif by dates range 24.03.19
        blSysTablesGeneral objGlob = new blSysTablesGeneral();
        DataTable tblGlobParam = objGlob.GetParamProps("YearsForDataForLowTarif").Tables[0];
        int YearBeforeForData = 0, ZakautCode, RequesterGroup;
        if (tblGlobParam.Rows.Count > 0)
            YearBeforeForData = int.Parse(tblGlobParam.Rows[0]["ParamValue"].ToString());

        int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
        int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
        DateTime RequestSignDate, FromDate, ToDate, DateForTwoRequirements;
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
        DateTime.TryParse(inpFromDate.Text, out FromDate);
        DateTime.TryParse(inpToDate.Text, out ToDate);
        if (ToDate == DateTime.MinValue)
            ToDate = RequestSignDate;
        DateForTwoRequirements = RequestSignDate.AddYears(-YearBeforeForData);
       

       objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.MinValue);
        if (inpVisitType.SelectedIndex > 0)   // special system type
        {
            string VisitsXML = "<Visits>", VisitsXMLLowTaarif= "<Visits>";
            string CurrentVisitNumber = "";
            bool ishasLastYears = false,ishasOtherYears=false;
            DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits = (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"];
            if ((RequesterGroup == 1 || RequesterGroup == 20))   // ZakautCode == 1 && 
            {
                foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
                {

                    if (myRow.SystemCode == int.Parse(inpVisitType.SelectedValue))
                    {
                        if (!CurrentVisitNumber.Equals(myRow.VisitNumber))
                        {
                            if (myRow.EntranceDate >= DateForTwoRequirements && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))  // last 5 years
                            {
                                ishasLastYears = true;
                                VisitsXMLLowTaarif += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                            }
                            else
                            {
                                ishasOtherYears = true;
                                VisitsXML += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                            }
                            CurrentVisitNumber = myRow.VisitNumber;
                        }
                    }


                }

            }
            else
            foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
            {

                if (myRow.SystemCode == int.Parse(inpVisitType.SelectedValue))
                {
                        if (!CurrentVisitNumber.Equals(myRow.VisitNumber))
                        {
                            ishasOtherYears = true;
                            VisitsXML += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                            CurrentVisitNumber = myRow.VisitNumber;
                        }
                }


            }

            VisitsXML += "</Visits>";
            VisitsXMLLowTaarif += "</Visits>";

            blRequirements objblRequirements = new blRequirements();
            if (ishasLastYears)  //  for low taarif last 5 years
                objblRequirements.CreateRequirementsForFullHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXMLLowTaarif, long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpVisitType.SelectedValue), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));

            if (ishasOtherYears)
                objblRequirements.CreateRequirementsForFullHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXML, long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpVisitType.SelectedValue), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));

        }
        else  // all system types 
        {

            for (int i = 1; i < inpVisitType.Items.Count; i++)
            {
                string VisitsXML = "<Visits>", VisitsXMLLowTaarif = "<Visits>";
                string CurrentVisitNumber = "";
                string InnerXML = "",InnerXMLLow="";
                DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits = (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"];
                if ((RequesterGroup == 1 || RequesterGroup == 20)) //ZakautCode == 1 &&
                {
                    foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
                    {

                        if (myRow.SystemCode == int.Parse(inpVisitType.Items[i].Value))
                        {
                            if (!CurrentVisitNumber.Equals(myRow.VisitNumber))
                            {
                                if (myRow.EntranceDate >= DateForTwoRequirements)  // last 5 years
                                {
                                    InnerXMLLow += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                                }
                                else
                                {

                                    InnerXML += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                                }
                                CurrentVisitNumber = myRow.VisitNumber;
                            }
                        }


                    }

                }
                else
                    foreach (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsRow myRow in tblVisits.Rows)
                    {

                        if (myRow.SystemCode == int.Parse(inpVisitType.Items[i].Value))
                        {
                            if (!CurrentVisitNumber.Equals(myRow.VisitNumber))
                            {

                                InnerXML += "<Visit VisitNumber='" + myRow.VisitNumber + "'  EntranceDate='" + myRow.EntranceDate.ToString("MM/dd/yyyy") + "' ExitDate='" + myRow.ExitDate.ToString("MM/dd/yyyy") + "' />";
                                CurrentVisitNumber = myRow.VisitNumber;
                            }
                        }


                    }


                VisitsXML += InnerXML + "</Visits>";
                VisitsXMLLowTaarif+= InnerXMLLow + "</Visits>";
                if (InnerXMLLow.Length > 0)
                {
                    blRequirements objblRequirements = new blRequirements();
                    objblRequirements.CreateRequirementsForFullHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXMLLowTaarif, long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpVisitType.Items[i].Value), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));
                }

                if (InnerXML.Length > 0)
                {
                    blRequirements objblRequirements = new blRequirements();
                    objblRequirements.CreateRequirementsForFullHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), VisitsXML, long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpVisitType.Items[i].Value), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));
                }

            }

        }



        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }


    protected void btnVisitsHospLetter_Click(object sender, EventArgs e)
    {
        CheckBox chkAll;

        if (grdVisits.HeaderRow == null)
        {
            chkAll = new CheckBox();
            chkAll.Checked = false;
        }
        else
            chkAll = (CheckBox)grdVisits.HeaderRow.FindControl("chkisAllChecked");
        bool isChecked = true;
        if (!chkAll.Checked)
        {
            isChecked = BuildCheckedVisits();
        }
        if (isChecked)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
            divYesNoLetterVisits.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        else
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = "יש לסמן לפחות ביקור אחד ליצירת מכתב";
        }
    }

    protected void btnYesLetter_Click(object sender, EventArgs e)
    {
        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;

        objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.MinValue);
        DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable tblVisits = (DALLibrary.DataSets.dsHospitalVisits.HospitalVisitsDataTable)ViewState["Visits"];
        Session["VisitsForLetter"] = ViewState["Visits"];
        // for future using 
        //string VisitTypesXML = "<VisitTypes>";
        //string InnerXML = "";
        //if (inpVisitType.SelectedIndex > 0)   // special system type
        //{
        //    InnerXML += "<VisitType Code='" + inpVisitType.SelectedValue + "' />";
        //}
        //else
        //{
        //    for (int i = 1; i < 4; i++)
        //    {
        //        InnerXML += "<VisitType Code='" + i.ToString() + "' />";
        //    }
        //}
        //VisitTypesXML += InnerXML + "</VisitTypes>";
        blRequirements objblRequirements = new blRequirements();
        ViewState["CurrentRequirementID"] = objblRequirements.CreateRequirementsForLetterHospitalVisits(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), inpFromDate.Text.Trim(), inpToDate.Text.Trim(), long.Parse(ViewState["RequestID"].ToString()), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()));
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters;

        tblLetters = objblSysTablesGeneral.GetLettersForAction(btnVisitsHospLetter.ID.Replace("btn", "").Trim()).Tables[0];

        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "RequirementID=" + ViewState["CurrentRequirementID"].ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
        }

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }

    protected void grdVisits_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        VisitsGrid();
    }

    protected void lnkSystemCodeDesc_Click(object sender, EventArgs e)
    {
        LinkButton lnkMisur = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkMisur.Parent.Parent;
        long TZNumber = 0;
        string VisitNumber=grdVisits.DataKeys[tmpRow.RowIndex].Values["VisitNumber"].ToString();
        long.TryParse(inpTZNumber.Text, out TZNumber);
        if (TZNumber > 0 && VisitNumber.Length > 0)
        {
            ctrHospitalMizurData.GetMizurData(TZNumber, VisitNumber,int.Parse(ViewState["Mosad"].ToString()));
            ModalHospitalMizurData.Show();
        }
    }
}