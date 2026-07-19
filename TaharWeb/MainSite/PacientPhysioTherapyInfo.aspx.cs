using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;


public partial class MainSite_PacientPhysioTherapyInfo : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none;";
        if (!IsPostBack)
        {
            FormInit();
           // GetVisits();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 14, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        trNoRowsMesage.Visible = false;
        btnCreateRequirements.Visible = false;
        ViewState["SortOrder"] = "UnitCode";
        ViewState["SortOrderDesc"] = "קוד יחידה בסדר עולה";
        ViewState["RequestID"] = Request["RequestID"];
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetPersonDemographyDataForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        // Get Urgen Taarif Type For request
        DataTable tblRequest = objblRequests.GetRequestGeneralInfo(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        ViewState["UrgenTaarifType"] = tblRequest.Rows[0]["UrgenTaarifType"].ToString().Length > 0 ? tblRequest.Rows[0]["UrgenTaarifType"].ToString() : "0";
        ViewState["RequestSignDate"] = tblRequest.Rows[0]["RequestSignDate"].ToString();
        ViewState["ZakautCode"] = tblRequest.Rows[0]["ZakautCode"].ToString();
        ViewState["RequesterGroup"] = tblRequest.Rows[0]["RequesterGroup"].ToString();
        ViewState["OrderRowID"] = Request["OrderRowID"] != null ? Request["OrderRowID"] : "0"; //  add order row id 

        PsycoRestrictionMessage1.SetisPsyhoRestriction(int.Parse(tblRequest.Rows[0]["PsychRestriction"].ToString()) == 1);

        if (tblResult.Rows.Count > 0)
        {
            inpPacientName.Text = tblResult.Rows[0]["FullName"].ToString();
            inpTZNumber.Text = tblResult.Rows[0]["TZNumber"].ToString();
        }

        DateTime RequestSignDate = new DateTime();
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);

        int ZakautCode, RequesterGroup;
        int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
        int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
      
        if ((RequesterGroup == 1 || RequesterGroup == 20) &&   GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))  ///ZakautCode == 1 &&   for all private 
        {

            lblFromDate.CssClass = "MapFatherRed";
            lblToDate.CssClass = "MapFatherRed";
        }
        if (long.Parse(ViewState["OrderRowID"].ToString()) > 0)
            CheckandSetOrderRowData();


    }
    protected void btnHospitals_Click(object sender, EventArgs e)
    {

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
            //btnClear.Enabled = false;
            GetVisits();
        }
    }

    private void GetVisits()
    {
        DateTime FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.Today.AddYears(-60);
        DateTime ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        PhysioTherapyInfo objPhysioVisits = new PhysioTherapyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));

        string OtherMosdot = "";
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
            objCasheManage.GetMosdotLogical();

        bool isLogical = Session["isLogicalMosad"].ToString().Equals("1");
        DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);

        string ErrorMessage = "";

        DataSet dsResult = objPhysioVisits.GetPatientPhysioTherapyInfo(long.Parse(inpTZNumber.Text), FromDate, ToDate, int.Parse(ViewState["Mosad"].ToString()), out OtherMosdot, int.Parse(ViewState["GeneralMosad"].ToString()), isLogical,vMosdotLogic,out ErrorMessage);

        if (ErrorMessage == "")
        {
            ViewState["Units"] = dsResult.Tables[0];
            ViewState["Visits"] = dsResult.Tables[1];
            if (OtherMosdot.Length > 0)
            {
                lblOtherMosdot.Text = "**קיימים ביקורים במחוזות אחרים: " + OtherMosdot;
            }
            else
                lblOtherMosdot.Text = "";

            if (dsResult.Tables[0].Rows.Count == 0)
            {
                trNoRowsMesage.Visible = true;
                tdResult.Attributes["style"] = "width:600px;height:340px";
                btnCreateRequirements.Visible = false;
            }
            else
            {
                btnCreateRequirements.Visible = true;
                trNoRowsMesage.Visible = false;
                tdResult.Attributes["style"] = "width:600px;height:360px";
            }
            UnitsGrid();
        }
        else
        {
            lblOtherMosdot.Text = ErrorMessage;
        }

    }
    private void UnitsGrid()
    {
        DataView vResult = new DataView((DataTable)ViewState["Units"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        //DataTable tblResult = (DataTable)ViewState["Units"];
        grdUnits.DataSource = vResult;
        grdUnits.DataBind();
        if (grdUnits.Rows.Count > 0)
        {
            foreach (GridViewRow myRow in grdUnits.Rows)
            {
                 CheckBox chkTmp = (CheckBox)myRow.FindControl("chkCheckForRequirement");
                 chkTmp.Visible = int.Parse(grdUnits.DataKeys[myRow.RowIndex].Values[1].ToString()) == int.Parse(Session["UserMosad"].ToString()) || Session["isLogicalMosad"].ToString().Equals("1");
                 chkTmp.Checked = bool.Parse(grdUnits.DataKeys[myRow.RowIndex].Values[2].ToString());

            }
          //  grdUnits.SelectedIndex = 0;
            //SetVisitsToUnits();
        }
        else
        {
            grdVisits.DataSource = null;
            grdVisits.DataBind();
        }
        
        if (vResult.Count == 0)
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
  
    private void SetVisitsToUnits()
    {
        DataView vVisits = new DataView((DataTable)ViewState["Visits"]);
        vVisits.RowFilter = "UnitCode=" + grdUnits.DataKeys[grdUnits.SelectedIndex].Values[0].ToString();
        vVisits.Sort = "EntranceDate DESC";
        grdVisits.DataSource = vVisits;
        grdVisits.DataBind();
    }

    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        DataTable tblResult = (DataTable)ViewState["Units"];
        foreach (DataRow myRow in tblResult.Rows)
        {
            if (chkAll.Checked)
            {
               
                myRow["isChecked"] = true;

            }
            else
                myRow["isChecked"] = false;

        }
      
        ViewState["Units"] = tblResult;
        UnitsGrid();
        CheckBox tmpAllCheck = (CheckBox)grdUnits.HeaderRow.FindControl("chkisAllChecked");
        tmpAllCheck.Checked = chkAll.Checked;
    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        DataTable tblResult = (DataTable)ViewState["Units"];
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        int RealRowNumber = int.Parse(grdUnits.DataKeys[tmpRow.RowIndex].Values[3].ToString());
        if (!tmpCheck.Checked)
        {
           
            foreach (DataRow myRow in tblResult.Rows)
            {
                if (int.Parse(myRow["VisitNumber"].ToString()) == RealRowNumber)
                {
                    myRow["isChecked"] = false;
                    break;
                }
            }
        }
        else
        {

            foreach (DataRow myRow in tblResult.Rows)
            {
                if (int.Parse(myRow["VisitNumber"].ToString()) == RealRowNumber)
                {
                    myRow["isChecked"] = true;
                    break;
                }
            }
        }

        ViewState["Units"] = tblResult;
        UnitsGrid();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpFromDate.Text = "";
        inpToDate.Text = "";
        //GetVisits();
        tdResult.Attributes["style"] = "width:580px;height:370px;";
        lblOtherMosdot.Text = "";
        btnCreateRequirements.Visible = false;
        grdUnits.DataSource = null;
        grdUnits.DataBind();
        grdVisits.DataSource = null;
        grdVisits.DataBind();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        string UnitsList = "", MosdotList = "";

        int ZakautCode, RequesterGroup;
        int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
        int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
        DateTime RequestSignDate;
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);

        if ((inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))  ///ZakautCode == 1 &&   for all private 
        {
            lblMessage.Text = "נא לבחור טווח תאריכים ";
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";

        }
        else
        {

            ViewState["UnitsList"] = UnitsList;
            ViewState["MosdotList"] = MosdotList;
            divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
        }
        
        grdVisits.DataSource = null;
        grdVisits.DataBind();
        GetVisits();

    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUnits.PageIndex = e.NewPageIndex;
        grdVisits.DataSource = null;
        grdVisits.DataBind();
       // SetVisitsToUnits();
    }

    protected void grdUnits_SelectedIndexChanged(object sender, EventArgs e)
    {
       // SetVisitsToUnits();
    }
    protected void grdVisits_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdVisits.PageIndex = e.NewPageIndex;
        SetVisitsToUnits();
    }
    protected void btnCreateRequirements_Click(object sender, EventArgs e)
    {
        string UnitsList = "",MosdotList="";
        divMessage.Attributes["style"] = "display:none";
        divYesNo.Attributes["style"] = "display:none";
        DataTable tblResult = (DataTable)ViewState["Units"];
        foreach (DataRow myRow in tblResult.Rows)
        {

            if (bool.Parse(myRow["isChecked"].ToString()))
            {
                UnitsList += UnitsList.Length > 0 ? "," + myRow["UnitCode"].ToString() : myRow["UnitCode"].ToString();
                MosdotList += MosdotList.Length > 0 ? "," + myRow["Mosad"].ToString() : myRow["Mosad"].ToString();
            }
        }

        if (UnitsList.Length > 0)
        {
            int ZakautCode, RequesterGroup;
            int.TryParse(ViewState["ZakautCode"].ToString(), out ZakautCode);
            int.TryParse(ViewState["RequesterGroup"].ToString(), out RequesterGroup);
            DateTime RequestSignDate;
            DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
         
            if (((RequesterGroup == 1 || RequesterGroup == 20)) && (inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0) &&   GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))  ///ZakautCode == 1 &&   for all private 
            {
                lblMessage.Text = "נא לבחור טווח תאריכים ";
                divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";

            }
            else
            {

                ViewState["UnitsList"] = UnitsList;
                ViewState["MosdotList"] = MosdotList;
                divYesNo.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;height:110px;width:400px;";
            }
        }
        else
        {
            lblMessage.Text = "ליצירת דרישות יש לסמן שורה אחת לפחות";
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
        }


    }

    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        string UnitsList = ViewState["UnitsList"].ToString();
        string MosdotList = ViewState["MosdotList"].ToString();
        blRequirements objCreate = new blRequirements();

        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        decimal UrgenTaarifPref;
        objFunc.SetUrgenMekademToTarif(int.Parse(ViewState["UrgenTaarifType"].ToString()), out RecieveDate, out UrgenTaarifPref, out DaysToReceive, int.Parse(ViewState["GeneralMosad"].ToString()), DateTime.MinValue);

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
        bool CreateTwoRequirements = false; //  false -regular ,true- two requirements befor 5 years and after 5 years

       
        if (FromDate > DateTime.MinValue && (RequesterGroup == 1 || RequesterGroup == 20) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))    ///ZakautCode == 1 &&   for all private 
             CreateTwoRequirements = DateForTwoRequirements <= ToDate && DateForTwoRequirements > FromDate; //  two requirements
        //////////////     

        if (CreateTwoRequirements)
        {
            // before 5 years
            objCreate.CreateRequirementsFromPhysioTherapy(long.Parse(ViewState["RequestID"].ToString()), UnitsList, Session["UserName"].ToString(), DateForTwoRequirements.ToString("dd/MM/yyyy"), ToDate.ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()), MosdotList, long.Parse(ViewState["OrderRowID"].ToString()));
            // after 5 years
            objCreate.CreateRequirementsFromPhysioTherapy(long.Parse(ViewState["RequestID"].ToString()), UnitsList, Session["UserName"].ToString(), FromDate.ToString("dd/MM/yyyy"), DateForTwoRequirements.AddDays(-1).ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()), MosdotList, long.Parse(ViewState["OrderRowID"].ToString()));
        }
        else
            objCreate.CreateRequirementsFromPhysioTherapy(long.Parse(ViewState["RequestID"].ToString()), UnitsList, Session["UserName"].ToString(), inpFromDate.Text, inpToDate.Text, RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()), MosdotList, long.Parse(ViewState["OrderRowID"].ToString()));

        // add Clicks Data Allow service 
        ClicksDataPatients obj = new ClicksDataPatients();
        string ErrorMessage = obj.SetPatientTZToClicks(long.Parse(inpTZNumber.Text), 1000, User.Identity.Name);
        if (ErrorMessage.Trim().Length > 0)
        {
            Session["ClicksDataError"] = "1";
        }

        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "if(parent.parent!=null) parent.parent.RefreshPage();parent.parent.GB_hide();", true);
    }
    protected void lnkUnitCode_Click(object sender, EventArgs e)
    {
        LinkButton btnTmp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTmp.Parent.Parent;
        grdUnits.SelectedIndex = tmpRow.RowIndex;
        SetVisitsToUnits();
    }
    protected void grdUnits_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdUnits, e.SortExpression, ViewState["SortOrder"].ToString());        
        UnitsGrid();
    }
}