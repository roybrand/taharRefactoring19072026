using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;



public partial class MainSite_PatientCommunityVisitsInfo : System.Web.UI.Page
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
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 15, 0, blSecurity.objQueryParams);
    }
    public void BindSpecializationGroup()
    {
        
    }
    protected void lstSpecializationGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Get the selected values
        List<string> selectedValues = lstSpecializationGroup.Items.Cast<ListItem>()
            .Where(li => li.Selected)
            .Select(li => li.Value)
            .ToList();


        // Convert the selected values to a comma-separated string
        string selectedCodes = string.Join(",", selectedValues);

        blSysTablesRequirements objSysTables = new blSysTablesRequirements();
        DataTable professions = objSysTables.GetDoctorsPRofessions().Tables[0];


        DataTable specializationcodes = objSysTables.Getspecializationcode(selectedCodes).Tables[0];
        
        // Convert the specialization codes to a comma-separated string for filtering
        string specCodes = String.Join(",", specializationcodes.AsEnumerable().Select(row => row["specialization_code"].ToString()));



        // Filter the professions based on selected codes from lstSpecializationGroup
        DataView filteredProfessions = new DataView(professions);
        filteredProfessions.RowFilter = string.Format("MiktzoaCode IN ({0})", specCodes);


        // Update the inpProfesions datasource and bind it
        inpProfesions.DataSource = filteredProfessions;
        inpProfesions.DataBind();




        // You can now use the selected codes as needed, for example, log them or use them in a query
        // For demonstration, we'll just set a label text to show the selected codes
        //lblSelectedCodes.Text = "Selected Codes: " + selectedCodes;

        // You can also perform other actions with the selected codes here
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
            ViewState["RequestSignDate"] = tblRequest.Rows[0]["RequestSignDate"].ToString();
            ViewState["ZakautCode"] = tblRequest.Rows[0]["ZakautCode"].ToString();
            ViewState["RequesterGroup"] = tblRequest.Rows[0]["RequesterGroup"].ToString();

            ViewState["OrderRowID"] = Request["OrderRowID"]!=null ? Request["OrderRowID"]:"0"; // add orderrowID

            PsycoRestrictionMessage1.SetisPsyhoRestriction(int.Parse(tblRequest.Rows[0]["PsychRestriction"].ToString()) == 1);
            inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();
            inpUnitCode.Text = "0";
            if (tblResult.Rows.Count > 0)
            {
                inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
                inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
                ViewState["PatientData"] = tblResult;
                
            }

            blSysTablesRequirements objSysTables = new blSysTablesRequirements();
            inpProfesions.DataSource = objSysTables.GetDoctorsPRofessions().Tables[0];
            inpProfesions.DataBind();


            DataTable dt = objSysTables.GetSpecializationGroup().Tables[0];
            lstSpecializationGroup.DataSource = dt;
            lstSpecializationGroup.DataTextField = "description";
            lstSpecializationGroup.DataValueField = "code";
            lstSpecializationGroup.DataBind();

            DateTime RequestSignDate = new DateTime();
            DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);

            int ZakautCode, RequesterGroup;
            int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
            int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
         
            if ((RequesterGroup == 1 || RequesterGroup == 20) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))   ///ZakautCode == 1 &&   for all private 
            {
                lblFromDate.CssClass = "MapFatherRed";
                lblToDate.CssClass = "MapFatherRed";
            }
            if (long.Parse(ViewState["OrderRowID"].ToString()) > 0)
                CheckandSetOrderRowData();
        }

    }
    private void CheckandSetOrderRowData()
    {

        blBLOrdersManage objOrder = new blBLOrdersManage();
        DataTable tblRowResult = objOrder.GetBLOrderRowProps(long.Parse(ViewState["OrderRowID"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0];
        if (tblRowResult.Rows.Count > 0)
        {
            //dateFromDate.Enabled = false;
            //dataToDate.Enabled = false;
            //inpFromDate.ReadOnly = true;
            //inpToDate.ReadOnly = true;
            inpFromDate.Text = DateTime.Parse(tblRowResult.Rows[0]["FileFromDate"].ToString()).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Parse(tblRowResult.Rows[0]["FileToDate"].ToString()).ToString("dd/MM/yyyy");
            try
            {
                inpProfesions.SelectedIndex = -1;
                inpProfesions.Items.FindByValue(tblRowResult.Rows[0]["SugFile"].ToString()).Selected = true;
                //inpProfesions.Enabled = false;
                //btnClear.Enabled = false;
            }
            catch 
            {
                inpProfesions.SelectedIndex =0;

            }
            GetVisits();

        }
    }
   
    protected void GetVisits()
    {

        //updateProgressDiv.Attributes["style"] = "display:inline;";
        
        dsUnitsForOrder.UnitsDataTable tblUnitsList = new dsUnitsForOrder.UnitsDataTable();
        ViewState["VisitsList"] = tblUnitsList;
        DateTime FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue;
        DateTime ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        string OtherMosdot = "";
        string OtherUnits = "";
        int MosadCode = int.Parse(ViewState["GeneralMosad"].ToString());
        CacheManage objCasheManage = new CacheManage();
        bool isLogical = Session["isLogicalMosad"].ToString().Equals("1");
         if (HttpContext.Current.Cache["mosdottoLogical"] == null)
            objCasheManage.GetMosdotLogical();
        DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);

        string ErrorMessage = "";

        CommunityVisitsInfo objVisits = new CommunityVisitsInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataSet dsResult = objVisits.GetPatientVisits(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), FromDate, ToDate, out OtherMosdot, out OtherUnits,isLogical,vMosdotLogic,int.Parse(ViewState["GeneralMosad"].ToString()),int.Parse(inpUnitCode.Text), out ErrorMessage);

        //  RentgenVisitsInfo objRentgen = new RentgenVisitsInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        //  objRentgen.GetRentgenList(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), FromDate, ToDate, out OtherMosdot);
        if (ErrorMessage == "")
        {
            ViewState["Units"] = dsResult.Tables[0];
            ViewState["Visits"] = dsResult.Tables[1];
            SetUnits();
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
        else
        {
            lblOtherMosdot.Text = ErrorMessage;
        }


    }

    private string ConstructFilterFromSelection()
    {
        List<string> selectedIds = new List<string>();

        foreach (ListItem item in inpProfesions.Items)
        {
            if (item.Selected)
            {
                if (item.Value == "0")
                    return "";
                else
                {
                    // Assuming Id represents the value of the ListItem
                    selectedIds.Add(item.Value);
                }
            }
        }

        // Build the filter based on the selected Ids
        string filter = ""; // Start with an empty filter

        if (selectedIds.Count > 0)
        {
            // Assuming the stored procedure uses the "Id" field from tbl_professions
            filter = "DoctorProfessionCode IN ('" + string.Join("', '", selectedIds) + "')";
        }
        else if (inpProfesions.Items.Count < 90)
        {
            // If no items are selected and the total number of items is less than 90,
            // construct the filter for all values in inpProfesions.Items
            List<string> allIds = new List<string>();
            foreach (ListItem item in inpProfesions.Items)
            {
                allIds.Add(item.Value);
            }
            filter = "DoctorProfessionCode IN ('" + string.Join("', '", allIds) + "')";
        }

        return filter;
    }




    private void SetUnits()
    {

        DataTable tblResult = (DataTable)ViewState["Units"];
        DataView vResult=new DataView(tblResult);
        vResult.Sort = ViewState["SortOrder"].ToString();
        string selectedProfessions = "";

        selectedProfessions = ConstructFilterFromSelection();
        //linq - מודול שיכול לדבר עם קונקשן 
        if (!selectedProfessions.Equals(""))
        {
            vResult.RowFilter = selectedProfessions;
           // ViewState["VisitsList"] = vResult;
        }
        else
            vResult.RowFilter = "";
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
                chkTmp.Visible = int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[1].ToString()) == int.Parse(Session["UserMosad"].ToString()) || Session["isLogicalMosad"].ToString().Equals("1");
                chkTmp.Checked = bool.Parse(grdResult.DataKeys[myRow.RowIndex].Values[5].ToString());

            }
          //  grdResult.SelectedIndex = 0;
           // SetUnitstoVisit();


        }
        else
        {
            grdVisits.DataSource = null;
            grdVisits.DataBind();
        }

        grdVisits.Columns[2].Visible = false; // at this point we are hiding this column due to non-information - Yaron 01/04/2015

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
        }

    }
    private void SetUnitstoVisit()
    {
        DataView vVisits = new DataView((DataTable)ViewState["Visits"]);
        vVisits.RowFilter = "MainRowNumber=" + grdResult.DataKeys[grdResult.SelectedIndex].Values[2].ToString();
        grdVisits.DataSource = vVisits;
        grdVisits.DataBind();

    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
       

        grdVisits.DataSource = null;
        grdVisits.DataBind();
        GetVisits();

        List<string> SelectedItems = new List<string>();
        foreach (ListItem item in inpProfesions.Items)
        {
            if (item.Selected)
            {
                SelectedItems.Add(item.Text);
            }
        }

        string selctedvalues = string.Join(",", SelectedItems);
        filedchosen.Text = "הביקורים המוצגים מתייחסים להתמחות:" + selctedvalues;

        if (string.IsNullOrEmpty(selctedvalues) && inpProfesions.Items.Count == 90)
        {
            filedchosen.Text = "הביקורים המוצגים מתייחסים להתמחות: הכל";
        }
        else if (string.IsNullOrEmpty(selctedvalues) && inpProfesions.Items.Count < 90)
        {
            List<string> allItems = new List<string>();
            foreach (ListItem item in inpProfesions.Items)
            {
                allItems.Add(item.Text);
            }

            selctedvalues = string.Join(",", allItems);
            filedchosen.Text = "הביקורים המוצגים מתייחסים להתמחות:" + selctedvalues;
        }
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        // Clear text inputs and reset other controls
        inpFromDate.Text = "";
        inpToDate.Text = "";
        tdResult.Attributes["style"] = "width:580px;height:370px;";
        lblOtherMosdot.Text = "";
        btnCreateRequirements.Visible = false;

        // Clear the DataSource for GridViews and rebind them
        grdResult.DataSource = null;
        grdResult.DataBind();
        grdVisits.DataSource = null;
        grdVisits.DataBind();
        filedchosen.Text = "";
        // Reset input fields
        inpUnit.Text = "";
        inpUnitCode.Text = "0";

        // Clear selection in lstSpecializationGroup and reset inpProfesions
        lstSpecializationGroup.ClearSelection();
        ResetInpProfesions();

        // Assuming ResetInpProfesions fetches the original list and binds it
    }

    // This method assumes you have a way to fetch the original professions list
    private void ResetInpProfesions()
    {
        // Fetch the original professions data
        blSysTablesRequirements objSysTables = new blSysTablesRequirements();
        DataTable dtProfessions = objSysTables.GetDoctorsPRofessions().Tables[0];

        // Set DataSource to original professions data and bind
        inpProfesions.DataSource = dtProfessions;
        inpProfesions.DataTextField = "MiktzoaDesc";
        inpProfesions.DataValueField = "MiktzoaCode";
        inpProfesions.DataBind();
        inpProfesions.SelectedIndex = 0;
    }

    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        grdVisits.DataSource = null;
        grdVisits.DataBind();
        SetUnits();
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        DataTable tblResult = (DataTable)ViewState["Units"];
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        tblUnitsList.Clear();
      
            foreach (DataRow myRow in tblResult.Rows)
            {
                if (chkAll.Checked)
                {
                    dsUnitsForOrder.UnitsRow myFileRow = tblUnitsList.NewUnitsRow();
                    myFileRow.UnitCode = int.Parse(myRow["UnitCode"].ToString());
                    myFileRow.DoctorName = myRow["DoctorFullName"].ToString();
                    myFileRow.DoctorProfesion = myRow["DoctorProfessionDesc"].ToString();
                    myFileRow.RowID =  int.Parse(myRow["RowNumber"].ToString());
                    myFileRow.DoctorLicense = int.Parse(myRow["DoctorLicense"].ToString());
                    myFileRow.DoctorProfesionCode = int.Parse(myRow["DoctorProfessionCode"].ToString());
                    myFileRow.Mosad = int.Parse(myRow["Mosad"].ToString());
                    tblUnitsList.Rows.Add(myFileRow);
                    myRow["isChecked"] = true;
                   
                }
                else
                    myRow["isChecked"] = false;
                     
            }
        ViewState["VisitsList"] = tblUnitsList;
        ViewState["Units"]= tblResult;
        SetUnits();
        CheckBox tmpAllCheck = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        tmpAllCheck.Checked = chkAll.Checked;
    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        DataTable tblResult = (DataTable)ViewState["Units"];
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        int RealRowNumber=0;
        if (!tmpCheck.Checked)
        {
            for (int i = 0; i < tblUnitsList.Rows.Count; i++)
            {
                if (int.Parse(tblUnitsList.Rows[i]["RowID"].ToString()) == int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()))
                {
                    RealRowNumber=int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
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

            if (tblUnitsList.Select("RowID=" +int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString())).Length == 0)
            {
                dsUnitsForOrder.UnitsRow myFileRow = tblUnitsList.NewUnitsRow();
                myFileRow.UnitCode = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
                myFileRow.DoctorName = grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString();
                myFileRow.DoctorProfesion = grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString();
                myFileRow.RowID = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                RealRowNumber = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                myFileRow.DoctorLicense = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[6].ToString());
                myFileRow.DoctorProfesionCode = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[7].ToString());
                myFileRow.Mosad = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString());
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
        ViewState["Units"] = tblResult;
        SetUnits();
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        blRequirements objCreate = new blRequirements();

        GeneralFunctions objFunc = new GeneralFunctions();
       
       
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;
        objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()),DateTime.MinValue);

        //////   calculate tarif by dates range 24.03.19
        blSysTablesGeneral objGlob = new blSysTablesGeneral();
        DataTable tblGlobParam = objGlob.GetParamProps("YearsForDataForLowTarif").Tables[0];
        int YearBeforeForData = 0,ZakautCode,RequesterGroup;
        if (tblGlobParam.Rows.Count > 0)
            YearBeforeForData = int.Parse(tblGlobParam.Rows[0]["ParamValue"].ToString());
      
        int.TryParse(ViewState["ZakautCode"].ToString(),out ZakautCode);
        int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
        DateTime RequestSignDate,FromDate,ToDate, DateForTwoRequirements;
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
        DateTime.TryParse(inpFromDate.Text, out FromDate);
        DateTime.TryParse(inpToDate.Text, out ToDate);
        if (ToDate == DateTime.MinValue)
            ToDate = RequestSignDate;
        DateForTwoRequirements = RequestSignDate.AddYears(-YearBeforeForData);
        bool CreateTwoRequirements=false; //  false -regular ,true- two requirements befor 5 years and after 5 years


        if (FromDate > DateTime.MinValue && (RequesterGroup==1 || RequesterGroup==20) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))  ///ZakautCode == 1 &&   for all private 
            CreateTwoRequirements = DateForTwoRequirements <= ToDate && DateForTwoRequirements > FromDate; //  two requirements
                                                                                                           //////////////

        for (int i = 0; i < tblUnitsList.Rows.Count; i++)
        {
            if(CreateTwoRequirements)
            {
                // before 5 years
                objCreate.CreateRequirementsFromCommunityVisits(long.Parse(ViewState["RequestID"].ToString()), tblUnitsList, Session["UserName"].ToString(), DateForTwoRequirements.ToString("dd/MM/yyyy"), ToDate.ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()), i, long.Parse(ViewState["OrderRowID"].ToString()));
                // after 5 years
                objCreate.CreateRequirementsFromCommunityVisits(long.Parse(ViewState["RequestID"].ToString()), tblUnitsList, Session["UserName"].ToString(), FromDate.ToString("dd/MM/yyyy"), DateForTwoRequirements.AddDays(-1).ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()), i, long.Parse(ViewState["OrderRowID"].ToString()));
            }
            else
                objCreate.CreateRequirementsFromCommunityVisits(long.Parse(ViewState["RequestID"].ToString()), tblUnitsList, Session["UserName"].ToString(), inpFromDate.Text, inpToDate.Text, RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()),i, long.Parse(ViewState["OrderRowID"].ToString()));
        }

        // add Clicks Data Allow service 
        ClicksDataPatients obj = new ClicksDataPatients();
        string ErrorMessage = obj.SetPatientTZToClicks(long.Parse(inpTZNumber.Text), 1000, User.Identity.Name);
        if (ErrorMessage.Trim().Length > 0)
        {
            Session["ClicksDataError"] = "1";
        }
       
      
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }
    protected void btnCreateRequirements_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none";
        dsUnitsForOrder.UnitsDataTable tblUnitsList = (dsUnitsForOrder.UnitsDataTable)ViewState["VisitsList"];
        if (tblUnitsList.Rows.Count > 0)
        {
            int ZakautCode, RequesterGroup;
            int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
            int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
            DateTime RequestSignDate;
            DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);

            if (((RequesterGroup == 1 || RequesterGroup == 20)) && (inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))   ///ZakautCode == 1 &&   for all private 
            {
                lblMessage.Text = "נא לבחור טווח תאריכים ";
                divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";

            }
            else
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
       // SetUnitstoVisit();
    }
    protected void grdVisits_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdVisits.PageIndex = e.NewPageIndex;
       SetUnitstoVisit();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        SetUnits();
    }
    protected void lnkUnitCode_Click(object sender, EventArgs e)
    {
        LinkButton btnTmp=(LinkButton)sender;
        GridViewRow tmpRow=(GridViewRow)btnTmp.Parent.Parent;
        grdResult.SelectedIndex = tmpRow.RowIndex;
        SetUnitstoVisit();
    }
    protected void grdVisits_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label tmpPatientAbsent = (Label)e.Row.Cells[2].FindControl("lblPatientAbsent");
            if(tmpPatientAbsent.Text == "ל")
                tmpPatientAbsent.Text = "";
        }                
    }
  
    protected void btnCheckUnit_Click(object sender, EventArgs e)
    {
        CheckUnitString();
    }
    private void CheckUnitString()
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        if (inpUnit.Text.Trim().Length > 0)
        {
            if (Utils.IsNumeric(inpUnit.Text.Split(':')[0].Trim()))
            {
                inpUnitCode.Text = inpUnit.Text.Split(':')[0].ToString();

            }
            else
            {
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblUnit.Text + "'' לא תקין";
            }
        }
        else
            inpUnitCode.Text = "0";

        if (Error.Trim().Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = Error;
            inpUnit.Text = "";
            inpUnit.Focus();
        }

    }
}