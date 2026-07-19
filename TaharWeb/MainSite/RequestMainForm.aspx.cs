using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Drawing;
using BLLibrary;
using DALLibrary.DataSets;
using System.IO;


public partial class MainSite_RequestMainForm : System.Web.UI.Page
{    
    
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
       
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        if (!IsPostBack)
                FormInit();
            else
            {
                SetScriptsOnPage();
            }

        //RequirementInfo.OnPdfAssignmentCanceled  += RequirementInfo_PdfAssignmentCanceled;
    }


    //private void RequirementInfo_PdfAssignmentCanceled(
    //    object sender,
    //    EventArgs e)
    //{
    //    RequestRequirementsList.RefreshData();
    //}


    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult=0;
        blSecurity SessionTest = new blSecurity();
        var clientIP = Session["ClientIP"];
        if (clientIP != null)
        {
            SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        }
        if (SessionResult > 0)
        {
            Session.Abandon();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 24, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        //-----------------------
        // int zero = 0;
        // int result = 1 / zero;  // for check error only
        //------------------------
      

        blSecurity objblSecurity = new blSecurity();
        WriteToLog();

        bool isClali = Session["isLogicalMosad"].Equals("0");                        
        bool allowRequestersManage = objblSecurity.IsObjectPermittedForUser(btnRequester.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString(), "AllowRequestersManage");
        bool allowRequestersManageClalMosdi = objblSecurity.IsObjectPermittedForUser(btnRequester.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString(), "AllowRequestersManageWithClalMosdi");        

        ViewState["IsVisibleBtnRequester"] = isClali && allowRequestersManageClalMosdi || !isClali && allowRequestersManage;        
        btnRequester.Visible = bool.Parse(ViewState["IsVisibleBtnRequester"].ToString());                    

        ModalPopupExtender.Hide();
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["isCopy"] = "0";
        ViewState["CurrentRequestStatus"] = 1;
        ViewState["ConfirmDiscountPersonal"] = false;
        inpRequesterSearch.Attributes.Add("style", "display:none");
        inpPayRequesterSearch.Attributes.Add("style", "display:none");
        ViewState["VasarDeleted"] = 0;
        ViewState["OrderNumber"] = 0;


        if (Request["RequestID"]!=null)
        {
            ViewState["CurrentRequestID"]=Request["RequestID"];
            CheckRequestExists();
            //if (long.Parse(ViewState["CurrentRequestID"].ToString()) > 0 && inpTZNumber.Text != "")            
            //    objblSecurity.AddNewTZNumberLog(int.Parse(ViewState["GeneralMosad"].ToString()), long.Parse(inpTZNumber.Text), inpLastName.Text, Session["UserName"].ToString());

          
        }
        else
            Response.Redirect("RequestsManage.aspx");
        Session["isViewAsWindow"] = Request["isWindow"] != null ? Request["isWindow"] : "0";

      
        
    }    
   
    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (long.Parse(ViewState["CurrentRequestID"].ToString()) > 0)
        {
            ltrTabStyleScript.Text = CheckTabsForBorder();
            GetLettersHistory();

            btnDemographyLetter.Visible = true;
            CheckVasar();
        }
        GetReasons();
        if(!IsPostBack && Request["FromRequester"] != null)
            UpdateRequesterData();
       
        if (int.Parse(inpRequester.SelectedValue) > 0 || inpRequesterSearch.Text.Trim().Length > 0)
        {
            RequestDemographyInfo.SetRequesterSubServiceContext();
            RequestDemographyInfo.DisplayRequesterSub(true);
        }
        if (!IsPostBack)
        {
            CheckEntityLockingStatus();
        }
    }
    private string CheckTabsForBorder()
    {
        string Script;
        Script = "<script>";
        if (RequestDeptsInfo.isHasDebt())
        {
            Script += "__tab_ctl00_mainForm_TabMain_TabDept.style.border = \"solid 2px darkblue\";";
            Script += "__tab_ctl00_mainForm_TabMain_TabDept.style.height = \"12px\";";
        }

        if (RequestAddtionalRequests.isAdditonalRequest())
        {
            Script += "__tab_ctl00_mainForm_TabMain_TabAdditionalRequests.style.border = \"solid 2px red\";";
            Script += "__tab_ctl00_mainForm_TabMain_TabAdditionalRequests.style.height = \"12px\";";
        }
       Script += "</script>";
       return Script;
    }
    private void SetVisibleButtons(bool isRequestExists)
    {
        btnDelete.Visible = isRequestExists;
       
        btnPrint.Visible = isRequestExists;
        btnRejectLetter.Visible = isRequestExists;
        TabAttachments.Visible = isRequestExists;
        TabOthers.Visible = isRequestExists;
        TabRequirements.Visible = isRequestExists;
        TabStatusHistory.Visible = isRequestExists;
        TabThreatmentSteps.Visible = isRequestExists;
        inpRequestResons.Visible = isRequestExists;
        inpLetterHistory.Visible = isRequestExists;
        
    }
    private void CheckRequestExists()
    {
        //Session["isPsycRestriction"] = 0;
        ViewState["isPsycRestriction"] = 0;
        if (long.Parse(ViewState["CurrentRequestID"].ToString()) > 0) //exists request 
        {
            trDiscountHosp.Visible = false;
            SetVisibleButtons(true);
            SetDataOnPage(true);

            if(int.Parse(Session["MosadType"].ToString())==1)
                btnPrint.OnClientClick = "javascript:PrintRequest(" + ViewState["CurrentRequestID"].ToString() + ")";
            else
                btnPrint.OnClientClick = "javascript:PrintRequestFather(" + ViewState["CurrentRequestID"].ToString() + ")";
            
            btnCreateRequest.Visible = true;
            inpRequester.Enabled = false;            
            btnRequester.Visible = false;
            inpRequesterSearch.Attributes["style"] = "display: none";
            inpPayRequesterSearch.Attributes["style"] = "display: none";            
        }
        else if (int.Parse(ViewState["isCopy"].ToString()) == 0)// new request 
        {
            
            SetVisibleButtons(false);
            SetDataOnPage(false);
            RequestGeneralInfo.RequestID = 0;
            btnRequester.Visible = bool.Parse(ViewState["IsVisibleBtnRequester"].ToString());
            trPayRequester.Visible = false;
            btnCreateRequest.Visible = false;
            trDiscountHosp.Visible = false;
            inpDiscountHosp.Text = "-1";
        }
        else
        {
            PrepareToCopy();
        }
        
    }
    private void PrepareToCopy()
    {
        ViewState["isCopy"] = "0";
        SetVisibleButtons(false);
        RequestStatusHistory.RequestID = 0;
        RequestStatusHistory.RefreshData();
        RequestRequirementsList.RequestID = 0;
        RequestRequirementsList.OrderNumber = int.Parse(ViewState["OrderNumber"].ToString());
        RequestRequirementsList.RefreshData();
        RequestAttachments.RequestID = 0;
        RequestAttachments.SetNewRequestID();
        RequestThreatmentSteps.RequestID = 0;
        RequestThreatmentSteps.SetNewRequestID();
        RequestCostInfo.RequestID = 0;
        RequestCostInfo.SetNewRequestID();
        inpRequestDate.Text = "";
        inpRequestSignDate.Text = "";
        inpRequestSignTime.Text = "";
        inpRequesterGroup.Enabled = true;
        inpRequester.Enabled = true;
        inpPayRequester.Enabled = true;
        trPayRequester.Visible = inpRequesterGroup.SelectedValue.Equals("5");
        btnCopyRequest.Visible = false;
        dateRequestDate.EnabledOnClient = true;
        dateRequestSignDate.EnabledOnClient = true;

        string ErrorMessage = "";
        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
        if (tmpRow != null)
        {
            ViewState["BirthDate"] = tmpRow["BirthDate"].ToString();
            ViewState["DeathDate"] = tmpRow["DeathDate"].ToString();
        }
        else
        if (ErrorMessage.Length > 0)
        {
            ViewMessage();
            lblMessage.Text = ErrorMessage;
        }
        inpRequestTypingDate.Text = DateTime.Now.ToString("HH:mm dd/MM/yyyy");
        inpRequestSignDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
        inpRequestSignTime.Text = DateTime.Now.ToString("HH:mm");
        inpRequestTyper.Text = Session["UserFullName"].ToString();
        inpRequestNumber.Text = "";
        RequestGeneralInfo.RequestID = 0;
        RequestGeneralInfo.SetNewIDForCopy();

    }


    //eyal online production version
    private void SetDataOnPage(bool isRowExist)
    {
        blRequests objRequest = new blRequests();
        DataSet dsResult = new DataSet();
        int RequesterGroup = 0;
        if (isRowExist)
        {
            dsResult = objRequest.GetRequestGeneralProperites(long.Parse(ViewState["CurrentRequestID"].ToString()));
            RequesterGroup = int.Parse(dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString());
            RequestRequirementsList.RequestID = int.Parse(ViewState["CurrentRequestID"].ToString());
            RequestAddtionalRequests.RequestID = int.Parse(ViewState["CurrentRequestID"].ToString());
            RequestStatusHistory.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            RequestGeneralInfo.RequesterGroup = RequesterGroup;
            RequestGeneralInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            RequestAttachments.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            RequestDemographyInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            RequestThreatmentSteps.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            RequestCostInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
            ViewState["CurrentRequestStatus"] =  dsResult.Tables[0].Rows[0]["RequestStatusCode"]== System.DBNull.Value?0: int.Parse(dsResult.Tables[0].Rows[0]["RequestStatusCode"].ToString());
            RequestGeneralInfo.RequestStatus = short.Parse(ViewState["CurrentRequestStatus"].ToString());
            RequestRequirementsList.RequestStatus = short.Parse(ViewState["CurrentRequestStatus"].ToString());
            RequestRequirementsList.EndTreatmentComment = dsResult.Tables[0].Rows[0]["EndTreatmentComments"].ToString();
            RequestRequirementsList.ReceiveDataConfirm = dsResult.Tables[0].Rows[0]["ReceiveDataConfirm"].ToString();
            ViewState["VasarDeleted"] = dsResult.Tables[0].Rows[0]["isVasarDeleted"].ToString();
            ViewState["isPsycRestriction"] = int.Parse(dsResult.Tables[0].Rows[0]["PsychRestriction"].ToString());
            PsycoRestrictionMessage1.SetisPsyhoRestriction(int.Parse(dsResult.Tables[0].Rows[0]["PsychRestriction"].ToString()) == 1);
            int OrderIDClalit = 0;
            int.TryParse(dsResult.Tables[0].Rows[0]["OrderIDClalit"].ToString(), out OrderIDClalit);
            RequestRequirementsList.OrderNumber = OrderIDClalit;
            ViewState["OrderNumber"] = OrderIDClalit;

            string orderNumber = Request.QueryString["OrderNumberManage"];



            if (OrderIDClalit > 0 && string.IsNullOrEmpty(orderNumber))  // created from order 
            {
                tronlineOrderNumber.Visible = false;
                trBLOrderData.Visible = true;
                trBLOrderClalitData.Visible = true;
                inpOrderIDClalit.Text = OrderIDClalit.ToString();
                inpOrderNumber.Text = dsResult.Tables[0].Rows[0]["BLOrderNumber"].ToString() != "" ? dsResult.Tables[0].Rows[0]["BLOrderNumber"].ToString().Substring(0, dsResult.Tables[0].Rows[0]["BLOrderNumber"].ToString().Length - 2) : "";

            }
            else if (!string.IsNullOrEmpty(orderNumber))
            {
                tronlineOrderNumber.Visible = true;
                trBLOrderData.Visible = false;
                inpOrderNumberOnline.Text = orderNumber;
            }

        }

        DataSet dsDPTables = objRequest.GetRequestGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterGroup, long.Parse(ViewState["CurrentRequestID"].ToString()));
        PageBuilding.BindCombosAndListsToPage(pnlUpdate, dsDPTables);
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestMainForm", isRowExist, true, isRowExist ? dsResult.Tables[0].Rows[0] : null);
        trPayRequester.Visible = inpRequesterGroup.SelectedValue.Equals("5");
        if (Utils.isLong(inpTZNumber.Text))
        {
            RequestDemographyInfo.TZNumber = long.Parse(inpTZNumber.Text);
            RequestAddtionalRequests.TZNumber = long.Parse(inpTZNumber.Text);
        }
        else
        {
            RequestDemographyInfo.TZNumber = 0;
            RequestAddtionalRequests.TZNumber = 0;
        }
        if (isRowExist)
        {

            if (inpRequesterGroup.SelectedValue.Equals("1") || inpRequesterGroup.SelectedValue.Equals("20"))  // check debt for person othe other for person
                RequestDeptsInfo.ReloadData(long.Parse(inpTZNumber.Text));
            else
                RequestDeptsInfo.RequesterCode = inpRequester.SelectedValue != "" ? int.Parse(inpRequester.SelectedValue) : 0;

            RequestDemographyInfo.RequesterID = inpRequester.SelectedValue != "" ? int.Parse(inpRequester.SelectedValue) : 0;
            RequestGeneralInfo.TZNumber = long.Parse(inpTZNumber.Text);
            RequestGeneralInfo.SifratBikoret = int.Parse(inpCheckNumber.Text);
            RequestGeneralInfo.RequesterGroup = int.Parse(inpRequesterGroup.SelectedValue);


            dateRequestDate.EnabledOnClient = false;
            dateRequestSignDate.EnabledOnClient = false;
            btnCopyRequest.Visible = true;
            GetReasons();

            if (dsResult.Tables[0].Rows[0]["RequestStatusCode"].ToString().Equals("5"))
            {

                btnDelete.Visible = false;
                btnSave.Visible = false;
                btnCopyRequest.Visible = false;
                //btnDemographyLetter.Visible = false;
                btnOpenRejectLetter.Visible = false;

            }
            if (!inpDiscountHosp.Text.Equals("-1"))
            {
                trDiscountHosp.Visible = true;
                inpDiscountHosp.ReadOnly = true;
                btnConfirmDiscount.Visible = false;
            }

        }
        if (!isRowExist)
        {
            inpRequestTypingDate.Text = DateTime.Now.ToString("HH:mm dd/MM/yyyy");
            inpRequestSignDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            inpRequestSignTime.Text = DateTime.Now.ToString("HH:mm");
            inpRequestTyper.Text = Session["UserFullName"].ToString();
            RequestAddtionalRequests.RequestID = 0;

            if (int.Parse(Session["MosadType"].ToString()) == 2) // for hospital
            {
                try
                {
                    inpPopulationType.Items.Remove(inpPopulationType.Items.FindByValue("9"));   // remove company population
                }
                catch
                {


                }

            }
        }

        inpRequestSignTime.Visible = false;
        hidRequesterGroup.Value = inpRequesterGroup.SelectedValue;

    }


    
    private void GetReasons()
    {
        blRequests objblRequests = new blRequests();
        ViewState["Reasons"] = objblRequests.GetReasonsForRequest(long.Parse(ViewState["CurrentRequestID"].ToString())).Tables[0];
        grdReasons.DataSource = (DataTable)ViewState["Reasons"];
        grdReasons.DataBind();
        foreach (GridViewRow myRow in grdReasons.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkExist");
            chkTemp.Checked = int.Parse(grdReasons.DataKeys[myRow.RowIndex].Values[3].ToString()) == 1;
            if (int.Parse(grdReasons.DataKeys[myRow.RowIndex].Values[2].ToString()) == 0)
                myRow.Cells[0].Text = "<span class=mapgrandfather>V</span>";
        }
    }
    private void GetLettersHistory()
    {
        blRequests objblRequests = new blRequests();
        grdLetters.DataSource = objblRequests.GetLettersHistoryForRequest(long.Parse(ViewState["CurrentRequestID"].ToString())).Tables[0];
        grdLetters.DataBind();
        inpLetterHistory.Visible = grdLetters.Rows.Count > 0;
    }
    protected void inpRequesterGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        inpRequesterSearch.Text = "";
        inpPayRequesterSearch.Text = "";
        inpRequester.ToolTip = "";
        inpPayRequesterSearch.ToolTip = "";
        RequestDemographyInfo.ResetRequesterSub();
        RequestDemographyInfo.DisplayRequesterSub(false);
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue), long.Parse(ViewState["CurrentRequestID"].ToString()));
        inpRequesterGroup.SelectedIndex = -1;
        PageBuilding.BindCombosAndListsToPage(pnlUpdate, dsDPTables);
        inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;

        if ((CurrentGroup == "2" || CurrentGroup == "5" || CurrentGroup == "9") && Session["isLogicalMosad"].ToString().Equals("1"))
        {
            inpRequester.ClearSelection();
            inpRequester.Visible = false;
            inpRequesterSearch.Attributes["style"] = "display:inline";            
            inpRequesterSearchAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString() + ":" + Session["isLogicalMosad"].ToString() + ":" + CurrentGroup;
            

            if (CurrentGroup == "5")
            {
                inpPayRequester.ClearSelection();
                inpPayRequester.Visible = false;
                inpPayRequesterSearch.Attributes["style"] = "display:inline";
                inpPayRequesterSearchAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString() +":" + Session["isLogicalMosad"].ToString() + ":2";
            }
            else
            {
                inpPayRequester.Visible = true;
                inpPayRequesterSearch.Attributes["style"] = "display:none";
            }
        }
        else
        {
            inpRequester.Visible = true;
            inpPayRequester.Visible = true;
            inpRequesterSearch.Attributes["style"] = "display:none";
        }

        if (inpTZNumber.Text.Trim().Length > 0)
            RequestAddtionalRequests.TZNumber = long.Parse(inpTZNumber.Text);
        else
            RequestAddtionalRequests.TZNumber = 0;

        RequestDemographyInfo.RequesterGroup = int.Parse(inpRequesterGroup.SelectedValue);
        RequestDemographyInfo.ResetRequesterGroup();
        RefreshGeneralInfoTab(CurrentGroup);

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["global"] == null)
            objCasheManage.GetGlobalParams();

        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='PatientOtherGroup' or ParamCode='PatientsGroup'";
        bool isPatient = false;
        if (vGlobals.Count > 0)
        {
            isPatient = int.Parse(vGlobals[0]["ParamValue"].ToString()) == int.Parse(inpRequesterGroup.SelectedValue);
            if (!isPatient && vGlobals.Count > 1)
            {
                isPatient = int.Parse(vGlobals[1]["ParamValue"].ToString()) == int.Parse(inpRequesterGroup.SelectedValue);
            }

        }
        if (isPatient && inpRequester.Items.Count > 1)
            inpRequester.SelectedIndex = 1;
        btnRequester.Visible = inpRequesterGroup.SelectedIndex > 0;
        trPayRequester.Visible = inpRequesterGroup.SelectedValue.Equals("5");
        if (inpRequester.Items.Count > 2)
        {
            inpRequester.SelectedIndex = 0;
            inpRequester.Focus();
            inpRequester.Enabled = true;
        }
        else
        {
            inpTZNumber.Focus();
            inpRequester.Enabled = false;
            UpdateRequesterData();

        }
        //if (int.Parse(Session["MosadType"].ToString()) == 2 && int.Parse(ViewState["CurrentRequestID"].ToString()) == 0) // for hospital
        //{
        //    try
        //    {
        //        inpPopulationType.Items.Remove(inpPopulationType.Items.FindByValue("9"));   // remove company population
        //    }
        //    catch
        //    {


        //    }

        //}

        switch (int.Parse(inpRequesterGroup.SelectedValue))
        {
            case 9 :
                //if (Session["MosadType"].ToString().Equals("1"))
                //{
                    inpPopulationType.SelectedIndex = -1;
                    try
                    {
                        inpPopulationType.Items.FindByValue("9").Selected = true;
                        inpPopulationType.Enabled = false;
                    }

                    catch
                    { }
                //}
                break;
            case 3: inpPopulationType.SelectedIndex = -1;
                try
                {
                    inpPopulationType.Items.FindByValue("3").Selected = true;
                    inpPopulationType.Enabled = false;
                }
                catch
                { }
                break;
            case 4: inpPopulationType.SelectedIndex = -1;
                try
                {
                    inpPopulationType.Items.FindByValue("4").Selected = true;
                    inpPopulationType.Enabled = false;
                }
                catch
                { }
                break;
            default: inpPopulationType.SelectedIndex = 0;
                          inpPopulationType.Enabled = true; 
                          break;
        }
     
    }
    private void RefreshGeneralInfoTab(string CurrentGroup)
    {
        RequestGeneralInfo.RequesterGroup = int.Parse(CurrentGroup);
        RequestGeneralInfo.SetFormCombos(true);
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            //blRequests obj = new blRequests();
            //if (obj.IsRequestWithFormTypes(long.Parse(ViewState["CurrentRequestID"].ToString()), Session.SessionID))
            //{            
            SaveData();
            //}       
        }
        Session["LastRequestTime"] = DateTime.Now;    
    }
    private void SaveData()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        //if (int.Parse(ViewState["CurrentRequestID"].ToString())
        inpRequestDate.Text = Utils.BuildDate(inpRequestDate.Text);
        inpRequestSignDate.Text = Utils.BuildDate(inpRequestSignDate.Text);
        inpRequestSignTime.Text = Utils.BuildTime(inpRequestSignTime.Text);

        if (inpDiscountHosp.Text.Length == 0)
            inpDiscountHosp.Text = "-1";

        dsRequests.RequestsDataTable tblTemp = new dsRequests.RequestsDataTable();
        dsRequests.RequestsRow RequestsRow = tblTemp.NewRequestsRow();
        dsRequestAddress4Answers.RequestAddress4AnswersDataTable tblAnswer = new dsRequestAddress4Answers.RequestAddress4AnswersDataTable();
        dsRequestAddress4Answers.RequestAddress4AnswersRow RequestAddress4AnswersRow = tblAnswer.NewRequestAddress4AnswersRow();

        string Message = PageBuilding.CheckFieldsForPage(pnlMainUpdate, "RequestMainForm", (DataRow)RequestsRow);
        Message += RequestGeneralInfo.CheckFieldsOnPanel((DataRow)RequestsRow);
        Message += RequestDemographyInfo.CheckFieldsOnPanel((DataRow)RequestAddress4AnswersRow);
        Message += PageBuilding.CheckTimeField(inpRequestSignTime.Text);

        //Label RequestFormStatus = (Label)RequestGeneralInfo.FindControl("lblRequestFormStatus");
        //DropDownList ddlRequestFormStatus = (DropDownList)RequestGeneralInfo.FindControl("inpRequestFormStatus");
        //TextBox VSRReasonsDesc = (TextBox)RequestGeneralInfo.FindControl("inpRequestReasonDesc");        
        //CheckBoxList chkVSRRequestedReasons = (CheckBoxList)RequestGeneralInfo.FindControl("chkRequestedReason");                

        //if (!IsVSRReasonsSelected(ddlRequestFormStatus, chkVSRRequestedReasons))
        //{
        //    Message += "יש להזין סיבה לטופס שאינו תקין";            
        //}

        RequestsRow.isFormRequired = 0;   // test 
        //if (trDiscountHosp.Visible && !inpDiscountHosp.ReadOnly)
        //{
        //    if (!bool.Parse(ViewState["ConfirmDiscountPersonal"].ToString()))
        //    {
        //        Message += "יש לאשר הנחת פרסונל לפני יצירת הבקשה";
        //    }
        //}
        if (Message.Trim().Length > 0)  //error
        {
            ViewMessage();
            lblMessage.Text = Message;

        }
        else
        {

            btnDemographyLetter.Visible = true;
            blRequests objRequests = new blRequests();
            RequestsRow.UpdateUser = Session["UserName"].ToString();
            RequestsRow.FormType = 0;
            RequestsRow.FormStatus = 0;

            if (long.Parse(ViewState["CurrentRequestID"].ToString()) > 0)
            {
                RequestsRow.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
                objRequests.UpdateRequest(RequestsRow, Session.SessionID);

                if (RequestGeneralInfo.IsUrgencyChanged())
                {
                    DataTable tblRequirements = objRequests.GetRequestRequirementsForUrgency(RequestsRow.RequestID, (short)RequestsRow.UrgenTaarifType).Tables[0];

                    if (tblRequirements.Rows.Count > 0)
                    {

                        GeneralFunctions objFunc = new GeneralFunctions();
                        DateTime RecieveDate;
                        int DaysToReceive;
                        decimal NewUrgenTaarifPref;

                        for (int i = 0; i < tblRequirements.Rows.Count; i++)
                        {
                            objFunc.SetUrgenMekademToTarif(RequestsRow.UrgenTaarifType,
                                                            out RecieveDate,
                                                            out NewUrgenTaarifPref,
                                                            out DaysToReceive,
                                                            int.Parse(tblRequirements.Rows[i]["Mosad"].ToString()),
                                                            DateTime.Parse(tblRequirements.Rows[i]["CreateDate"].ToString()));

                            //objCreate.CreateRequirementsFromCommunityVisits(long.Parse(ViewState["RequestID"].ToString()), tblUnitsList, Session["UserName"].ToString(), inpFromDate.Text, inpToDate.Text, RecieveDate, DaysToReceive, UrgenTaarifPref, int.Parse(ViewState["UrgenTaarifType"].ToString()), i);

                            if (RequestsRow.UrgenTaarifType > 0)
                            {
                                objRequests.UpdateRequestRequirementsUrgency(long.Parse(tblRequirements.Rows[i]["RequirementID"].ToString()),
                                                                             RequestsRow.UrgenTaarifType,
                                                                             RecieveDate,
                                                                             DaysToReceive,
                                                                             decimal.Parse(tblRequirements.Rows[i]["MekademTaarif"].ToString()),
                                                                             NewUrgenTaarifPref);
                            }
                            else
                            {
                                objRequests.UpdateRequestRequirementsUrgency(long.Parse(tblRequirements.Rows[i]["RequirementID"].ToString()),
                                                                             RequestsRow.UrgenTaarifType,
                                                                             DateTime.Parse("1901-01-01"),
                                                                             0,
                                                                             decimal.Parse(tblRequirements.Rows[i]["MekademTaarif"].ToString()),
                                                                             1);
                            }
                        }
                    }
                }
                

                // update vasar error reasons                
                //RequestGeneralInfo.SaveCurrentReasons(long.Parse(ViewState["CurrentRequestID"].ToString()));

                RequestAddress4AnswersRow.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
                objRequests.CreateAddressToReceiveForRequest(RequestAddress4AnswersRow);
               
                
                if (int.Parse(ViewState["CurrentRequestStatus"].ToString()) != 4 && int.Parse(ViewState["CurrentRequestStatus"].ToString()) != 3)
                {
                    
                    objRequests.UpdateManualReasonsForRequest(long.Parse(ViewState["CurrentRequestID"].ToString()), BuildManualreasons());
                    // check requirements status problem 
                    DataView vCurrentReasons = new DataView((DataTable)ViewState["Reasons"]);
                    vCurrentReasons.RowFilter = "ReasonCode=4 and isManual=0";  // wrong requirements
                    if(vCurrentReasons.Count==0)
                         objRequests.UpdateRequestStatus(long.Parse(ViewState["CurrentRequestID"].ToString()), Session["UserName"].ToString());
                }
                SetDataOnPage(true);
                RequestStatusHistory.RefreshData();
                CheckRequestExists();
                ResetParamsForNewRequestInControls();
                int CheckCode = 0;
                string VasarErrorMessage = "";
                if (ctrVasarDeletedData.CheckVasarDeleted(inpTZNumber.Text + inpCheckNumber.Text, long.Parse(ViewState["CurrentRequestID"].ToString()), out CheckCode,out VasarErrorMessage))
                {
                    mpeVasarDelete.Show();

                }
                else if (CheckCode == 1)  // was deleted
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "vasarError", "alert('" + VasarErrorMessage + "');", true);
                }
               
            }
            else   //new request
            {
                RequestsRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
                RequestsRow.RequestYear = DateTime.Today.Year;
                RequestsRow.FormType = 0;
                RequestsRow.FormStatus = 0;

                RequestsRow.AgeAtRequest = Utils.CalculatePatientAge(ViewState["DeathDate"].ToString(), ViewState["BirthDate"].ToString());
                if (int.Parse(inpRequesterGroup.SelectedValue) != 1 && int.Parse(inpRequesterGroup.SelectedValue) != 20)
                {
                    RequestsRow.DiscountPersonal = 0;
                }

                ViewState["CurrentRequestID"] = objRequests.CreateRequest(RequestsRow);

                // update vasar error reasons
                RequestGeneralInfo.SetRequestIdToFormTypes(long.Parse(ViewState["CurrentRequestID"].ToString()),Session.SessionID, 1,1);
                //RequestGeneralInfo.SaveCurrentReasons(long.Parse(ViewState["CurrentRequestID"].ToString()));

                objRequests.AddRequestStatus(long.Parse(ViewState["CurrentRequestID"].ToString()), 1, 0, Session["UserName"].ToString());
                RequestAddress4AnswersRow.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
                objRequests.CreateAddressToReceiveForRequest(RequestAddress4AnswersRow);
                objRequests.UpdateRequestStatus(long.Parse(ViewState["CurrentRequestID"].ToString()), Session["UserName"].ToString());
                blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
                objblSysTablesRequests.UpdateLastDateCallToRequester(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequester.SelectedValue));
                RequestDeleteWin.UpdateRequestID(long.Parse( ViewState["CurrentRequestID"].ToString()));
                //inpRequesterSearch.Attributes["style"] = "display:none";
                //inpPayRequesterSearch.Attributes["style"] = "display:none";
                if (int.Parse(ViewState["isPsycRestriction"].ToString()) == 1)
                {
                    objRequests.UpdatePsycRestrictionRequestStatus(long.Parse(ViewState["CurrentRequestID"].ToString()), int.Parse(ViewState["isPsycRestriction"].ToString()), Session["UserName"].ToString());
                }
                int CheckCode = 0;
                string VasarErrorMessage = "";
                if (ctrVasarDeletedData.CheckVasarDeleted(inpTZNumber.Text + inpCheckNumber.Text, long.Parse(ViewState["CurrentRequestID"].ToString()), out CheckCode,out VasarErrorMessage))
                {
                    
                    mpeVasarDelete.Show();

                }
                else if (CheckCode == 1)  // was deleted
                {
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "vasarError", "alert('" + VasarErrorMessage + "');", true);
                }
                else
                    Response.Redirect("RequestMainForm.aspx?RequestID=" +  ViewState["CurrentRequestID"].ToString() + "&RequesterGroup=" + inpRequesterGroup.SelectedValue + "&Tznumber=" + inpTZNumber.Text);
               

            }
        }
       
    }
    private void ResetParamsForNewRequestInControls()
    {
        RequestAttachments.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestCostInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestDemographyInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestDemographyInfo.TZNumber = long.Parse(inpTZNumber.Text);
        RequestGeneralInfo.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestStatusHistory.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestThreatmentSteps.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestRequirementsList.RequestID = long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestStatusHistory.SetNewRequestID();
        RequestRequirementsList.SetNewRequestID();
        RequestAttachments.SetNewRequestID();
        RequestCostInfo.SetNewRequestID();
        RequestDemographyInfo.SetNewRequestID();
        RequestGeneralInfo.SetNewRequestID();
        RequestThreatmentSteps.SetNewRequestID();
    }
    private List<int> BuildManualreasons()
    { 
        List<int> Reasons=new List<int>();
        foreach (GridViewRow myRow in grdReasons.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkExist");
            if(chkTemp!=null)
                if (chkTemp.Checked)
                    Reasons.Add(int.Parse(grdReasons.DataKeys[myRow.RowIndex].Values[0].ToString()));
        }
        return Reasons;
    }

    protected void btnDemographyLetter_Click(object sender, EventArgs e)
    {

        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnDemographyLetter.ID.Replace("btn", "").Trim()).Tables[0];
        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "RequestID=" + ViewState["CurrentRequestID"].ToString();
            // Session["RequirmentLetterLevelID"] = ViewState["CurrentRequirementID"].ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            //RequirementInfo.RefreshData();
            //RequestCostInfo.UpdateAdditionalTarif(101);
        }

    }



    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {        
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        //  delete all form type for previouse patient 
        blRequests objFormTypes = new blRequests();
        objFormTypes.DeleteAllRequestFormType(Session.SessionID);

        if (Utils.isLong(inpTZNumber.Text))
        {            
          
            blSysTablesGeneral objGeneral = new blSysTablesGeneral();
            string Message = int.Parse(Session["MosadType"].ToString()) == 1 ? objGeneral.CheckTZInBlackList(long.Parse(inpTZNumber.Text)) : "";
            string ErrorMessage = "";

            if (Message.Length == 0)
            {                
                DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                DataRow tmpRow =null;

                //in this row he call inside GetPacientInformation to objblRequests.AddPersonToDemographyData(DemographyDataRow); which insert new row to demographictable
                tmpRow =  objDemographyInfo.GetPacientInformation(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
                if (tmpRow == null && int.Parse(Session["MosadType"].ToString()) == 2)
                {
                    ATDDemoInfo objATDInfo = new ATDDemoInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
                    tmpRow=objATDInfo.GetPacientInformation(long.Parse(inpTZNumber.Text), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(), out ErrorMessage);
                }

                if (tmpRow != null)
                {
                      // check vasar deleted 

                  
                   //   inpTZNumber.Text.Trim() + tmpRow["SifratBikoret"].ToString()


                    inpLastName.Text = tmpRow["FirstName"].ToString() + ' ' + tmpRow["LastName"].ToString();

                    if (long.Parse(ViewState["CurrentRequestID"].ToString()) == 0)
                    {
                        blSecurity objSecurity = new blSecurity();
                        objSecurity.AddNewTZNumberLog(int.Parse(ViewState["GeneralMosad"].ToString()), long.Parse(inpTZNumber.Text), inpLastName.Text, Session["UserName"].ToString());
                    }
                    tmpRow["TZNumber"] = inpTZNumber.Text; //  put TZ from text box and not from Service
                    inpCheckNumber.Text = tmpRow["SifratBikoret"].ToString();
                    ViewState["BirthDate"] = tmpRow["BirthDate"].ToString();
                    ViewState["DeathDate"] = tmpRow["DeathDate"].ToString();
                    ViewState["PersonalType"] = tmpRow["PersonalType"].ToString();
                    RequestDemographyInfo.TZNumber = long.Parse(tmpRow["TZNumber"].ToString());
                    RequestDemographyInfo.ReloadData();
                    RequestAddtionalRequests.TZNumber = long.Parse(tmpRow["TZNumber"].ToString());
                    RequestAddtionalRequests.ReloadData();
                    string tabStyelScript=CheckTabsForBorder();
                    if(tabStyelScript.Length>0)
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "borders", tabStyelScript, false);
                    //ltrTabStyleScript.Text = CheckTabsForBorder();
                    RequestGeneralInfo.TZNumber = long.Parse(tmpRow["TZNumber"].ToString());
                    RequestGeneralInfo.SifratBikoret = int.Parse(tmpRow["SifratBikoret"].ToString());
                    RefreshGeneralInfoTab(inpRequesterGroup.SelectedValue);

                    blRequests objRequest = new blRequests();
                    DataTable tblPerson = objRequest.GetPersonDemographyData(long.Parse(tmpRow["TZNumber"].ToString())).Tables[0];

                    string DeathDate = "";
                    string Zakay = "";
                    if (tblPerson.Rows.Count > 0)
                    {
                        Zakay = tblPerson.Rows[0]["ZakautDesc"].ToString();
                        int CurrentRequesterGroup = 0, ZAkautCode = 0;
                        int.TryParse(inpRequesterGroup.SelectedValue,out CurrentRequesterGroup);
                        int.TryParse(tblPerson.Rows[0]["ZakautCode"].ToString(), out ZAkautCode);
                        if (CurrentRequesterGroup == 0 || CurrentRequesterGroup == 1 || CurrentRequesterGroup == 20 || CurrentRequesterGroup == 2 || CurrentRequesterGroup == 7 || CurrentRequesterGroup == 22 || CurrentRequesterGroup == 6) //|| int.Parse(Session["MosadType"].ToString())==2)
                        {
                            switch (ZAkautCode)
                            {
                                case 1: inpPopulationType.SelectedIndex = -1;
                                    try
                                    {
                                        inpPopulationType.Items.FindByValue("1").Selected = true;
                                        inpPopulationType.Enabled = false;
                                    }
                                    catch
                                    { }
                                    break;
                                case 0: inpPopulationType.SelectedIndex = -1;
                                    try
                                    {
                                        inpPopulationType.Items.FindByValue("10").Selected = true;
                                        inpPopulationType.Enabled = false;
                                    }
                                    catch
                                    { }
                                    break;
                                default: inpPopulationType.SelectedIndex = 0;
                                    inpPopulationType.Enabled = true;
                                    break;
                            }      
                        }


                    }
                    if (DateTime.Parse(ViewState["DeathDate"].ToString()).CompareTo(DateTime.Parse("01/01/0001")) > 0)
                        DeathDate = DateTime.Parse(ViewState["DeathDate"].ToString()).ToString("dd/MM/yyyy");

                    string PatientAge = Utils.CalculatePatientAge(ViewState["DeathDate"].ToString(), ViewState["BirthDate"].ToString()).ToString().Replace(".00", "");
                    RequestGeneralInfo.SetTempPacientData(Zakay, RequestAddtionalRequests.isAdditonalRequest(), DeathDate, PatientAge);
                    CheckPersonalDiscount();
                    string HasDebt = "";

                    if (inpRequesterGroup.SelectedValue.Equals("1") || inpRequesterGroup.SelectedValue.Equals("20"))  // check debt for person othe other for person
                    {
                        HasDebt = RequestDeptsInfo.ReloadData(long.Parse(inpTZNumber.Text));

                        ltrTabStyleScript.Text = CheckTabsForBorder();

                        if (HasDebt.Length > 0)
                        {
                            ViewMessage();
                            lblMessage.Text = HasDebt;
                        }
                    }

                    if (Session["isLogicalMosad"].ToString().Equals("1"))
                    {
                        Message = objGeneral.CheckTZInMator(long.Parse(inpTZNumber.Text));
                        ViewMessage();
                        lblMessage.Text = Message;
                        lblMessage.ForeColor = Message.IndexOf("לא") > 0 ? Color.Green : Color.Red;
                    }
                }
                else
                {
                    ViewMessage();
                    if (ErrorMessage.Length > 0)
                    {
                        lblMessage.Text = ErrorMessage;
                    }
                    else
                        lblMessage.Text = "ת.ז. לא נכונה ";
                    inpLastName.Text = "";
                }
            }
            else
            {
                ViewMessage();
                lblMessage.Text = Message;
                inpTZNumber.Text = "";
                inpLastName.Text = "";
            }
        }
        else
        {
            ViewMessage();
            lblMessage.Text = "ת.ז. שגויה.אנא הזן מספר תקין";
            inpLastName.Text = "";
        }
       inpTZNumber.Focus();
      
    }
    private void CheckPersonalDiscount()
    {
        if (int.Parse(Session["MosadType"].ToString()) == 2 && int.Parse(ViewState["PersonalType"].ToString()) > 0 && long.Parse(ViewState["CurrentRequestID"].ToString()) == 0)  // for new request Only
        {

            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetMosdot();

            DataRow[] Mosad = ((DataTable)HttpContext.Current.Cache["mosdot"]).Select("Mosad=" + ViewState["GeneralMosad"].ToString());
            if (Mosad.Length > 0)
            {
                trDiscountHosp.Visible = int.Parse(Mosad[0]["DiscountPersonal"].ToString()) > 0;
                btnConfirmDiscount.Visible = false;
                inpDiscountHosp.ReadOnly = true;
                inpDiscountHosp.Text = Mosad[0]["DiscountPersonal"].ToString();
            }

        }

    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        long requestID = long.Parse(ViewState["CurrentRequestID"].ToString());        

        if (requestID > 0)
        {
            blSysTablesGeneral obj = new blSysTablesGeneral();
            //obj.UnlockEntity(1, requestID, Session["UserName"].ToString
            obj.UnlockEntity( Session["UserName"].ToString());

            RequestGeneralInfo.SetRequestIdToFormTypes(long.Parse(ViewState["CurrentRequestID"].ToString()), Session.SessionID, 0,0);
        }
        else
        {
            RequestGeneralInfo.SetRequestIdToFormTypes(long.Parse(ViewState["CurrentRequestID"].ToString()), Session.SessionID, 0, 1);
        }
        if (Session["PageNavigation"] != null)
        {
            dsSiteNavigation.NavigateURLDataTable tblURL = (dsSiteNavigation.NavigateURLDataTable)Session["PageNavigation"];
            DataRow[] Result = tblURL.Select("ToPageName='RequestMainForm'");
            if (Result.Length > 0)
            {
                Response.Redirect(Result[0]["PageURL"].ToString());

            }
        }

        if (Session["isViewAsWindow"].ToString().Equals("0"))
            Response.Redirect("RequestsManage.aspx");
        else
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "CLOSEWIN", "window.close();", true);
            Session["isViewAsWindow"] = "0";
        }

       
    }
    protected void inpRequester_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(ViewState["CurrentRequestID"].ToString()) == 0)
        {
            string requesterRowId = inpRequester.SelectedValue;
            string[] RequesterTooltip = GetRequesterAddress(requesterRowId);
            inpRequester.ToolTip = RequesterTooltip[0];
            RequestDemographyInfo.DisplayRequesterSub(int.Parse(RequesterTooltip[1]) > 0);
        }
        UpdateRequesterData();        
    }
    private void UpdateRequesterData()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        RequestDeptsInfo.RequesterCode = int.Parse(inpRequester.SelectedValue);
        string HasDebt="";
        if(!inpRequesterGroup.SelectedValue.Equals("1") && !inpRequesterGroup.SelectedValue.Equals("20"))
             HasDebt = RequestDeptsInfo.ReloadData(0);
        RequestGeneralInfo.RequesterID = int.Parse(inpRequester.SelectedValue);
        if (Utils.isLong(inpTZNumber.Text))
        {
            long TZNumber=0, CheckNumber = 0;
            long.TryParse(inpTZNumber.Text, out TZNumber);
            RequestGeneralInfo.TZNumber = TZNumber;
            long.TryParse(inpCheckNumber.Text, out CheckNumber);
            RequestGeneralInfo.SifratBikoret = CheckNumber;
        }
        RefreshGeneralInfoTab(inpRequesterGroup.SelectedValue);
        RequestGeneralInfo.SetRequesterFields(int.Parse(inpRequester.SelectedValue));
        ltrTabStyleScript.Text = CheckTabsForBorder();
       // ScriptManager.RegisterClientScriptBlock(pnlMainUpdate, pnlMainUpdate.GetType(), "tabstyle", CheckTabsForBorder(), false);
        if (HasDebt.Length > 0)
        {
            ViewMessage();
            lblMessage.Text = HasDebt;
        }
        RequestDemographyInfo.RequesterID = int.Parse(inpRequester.SelectedValue);
        RequestDemographyInfo.ResetRequester();
        RequestDemographyInfo.SetRequesterSubServiceContext();       
        inpTZNumber.Focus();
    }
    protected void inpRequestDate_TextChanged(object sender, EventArgs e)
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        inpRequestDate.Text = Utils.BuildDate(inpRequestDate.Text);
        try
        {
            if (DateTime.Parse(inpRequestDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''"+lblRequestDate.Text+"'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריך תקין לשדה ''" + lblRequestDate.Text + "''";
        }
        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            inpRequestDate.Text = "";
        }
       
    }

    protected void inpRequestSignDate_TextChanged(object sender, EventArgs e)
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        inpRequestSignDate.Text = Utils.BuildDate(inpRequestSignDate.Text);
        try
        {
            if (DateTime.Parse(inpRequestSignDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequestSignDate.Text + "'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריך תקין לשדה ''" + lblRequestSignDate.Text + "''";
        }
        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            inpRequestSignDate.Text = "";
        }
       
    }
    protected void inpRequestSignTime_TextChanged(object sender, EventArgs e)
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        inpRequestSignTime.Text = Utils.BuildTime(inpRequestSignTime.Text);
        DateTime tmpCheck = DateTime.MinValue;
        DateTime.TryParse(inpRequestSignTime.Text,out tmpCheck);
        if(tmpCheck==DateTime.MinValue)
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין ערך תקין לשדה ''" + lblRequestSignTime.Text + "''";
        }
        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            inpRequestSignDate.Text = "";
        }
       
    }
    private void SetScriptsOnPage()
    {
        //ltrTabStyleScript.Text = CheckTabsForBorder();
        ScriptManager.RegisterClientScriptBlock(pnlMainUpdate, pnlMainUpdate.GetType(), "tabstyle", CheckTabsForBorder(), false);
        string divScript="";
        if (int.Parse(inpRequesterGroup.SelectedValue.ToString()) == 5)
        {
            divScript = "  var pos = document.getElementById(\"" + inpRequestResons.ClientID + "\");var divR=document.getElementById(\"" + divReason.ClientID + "\"); if(divR!=null ) {divR.style.left = getPositionLeft(pos) +50; divR.style.top = getPositionTop(pos) + 20;}";
            divScript += " var divL=document.getElementById(\"" + divLetters.ClientID + "\"); if(divL!=null ) { divL.style.left = getPositionLeft(pos) + 50; divL.style.top = getPositionTop(pos) + 50;}" +
                   " var divReject = document.getElementById(\"" + divRejectComment.ClientID + "\"); if(divReject!=null) {  divReject.style.left = getPositionLeft(pos)+100 ; divReject.style.top = getPositionTop(pos) + 200;} ";
        }
        else
        {
            divScript = "  var pos = document.getElementById(\"" + inpRequestResons.ClientID + "\");var divR=document.getElementById(\"" + divReason.ClientID + "\"); if(divR!=null ) {divR.style.left = getPositionLeft(pos) -120; divR.style.top = getPositionTop(pos) + 20;}";
            divScript += " var divL=document.getElementById(\"" + divLetters.ClientID + "\"); if(divL!=null ) { divL.style.left = getPositionLeft(pos)-120; divL.style.top = getPositionTop(pos) + 50;}" +
                   " var divReject = document.getElementById(\"" + divRejectComment.ClientID + "\"); if(divReject!=null) {  divReject.style.left = getPositionLeft(pos)+100 ; divReject.style.top = getPositionTop(pos) + 200;} ";
        }
       
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "div", divScript, true);
    }

   
    protected void btnRejectLetter_Click(object sender, EventArgs e)
    {
        //if (inpRejectComments.Text.Trim().Length > 0)
        //{
            blRequests objblRequests = new blRequests();
            objblRequests.UpdateRejectComment(long.Parse(ViewState["CurrentRequestID"].ToString()), inpRejectComments.Text);
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters;
        int PayRequester=0;
        int.TryParse(inpPayRequester.SelectedValue, out PayRequester);   //  change for tryparse 11.09.17
            if (inpPayRequester.Visible && PayRequester > 0)
                tblLetters = objblSysTablesGeneral.GetLettersForAction("RejectLetterCourt").Tables[0];
            else
            {
                DataView vReasons = new DataView((DataTable)ViewState["Reasons"]);
                vReasons.RowFilter = "ReasonCode=9 and inRequest=1";  // wrong tz
                if(vReasons.Count==0)
                    tblLetters = objblSysTablesGeneral.GetLettersForAction(btnRejectLetter.ID.Replace("btn", "").Trim()).Tables[0];
                else
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("RejectLetterTZWrong").Tables[0];
            }
            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "RequestID=" + ViewState["CurrentRequestID"].ToString();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "openreject", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        //}
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
        lblMessage.ForeColor = Color.Red;        
    }
    protected void btnRequester_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("../SysTablesManage/SysTablesRequests/RequesterMainForm.aspx?RequesterRowID=" + inpRequester.SelectedValue + "&SourceRequestID=" + ViewState["CurrentRequestID"].ToString() + "&RequesterGroupDefault=" + inpRequesterGroup.SelectedValue);
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        CheckRequestExists();
        RequestRequirementsList.RefreshData();
        RequestStatusHistory.RefreshData();
        RequestCostInfo.RequestID=long.Parse(ViewState["CurrentRequestID"].ToString());
        RequestCostInfo.SetNewRequestID();
        CheckEntityLockingStatus();
    }
    protected void btnRefreshRequest_Click(object sender, EventArgs e)
    {
        CheckRequestExists();
        RequestRequirementsList.RefreshData();
        RequestStatusHistory.RefreshData();
    }
   
    protected void btnCopyRequest_Click(object sender, EventArgs e)
    {
        ViewState["isCopy"] = "1";
        ViewState["CurrentRequestID"] = "0";

        CheckRequestExists();
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        blRequests objblRequest = new blRequests();
        DataTable dtRequirementsCount = objblRequest.CheckRequestHasRequirements(long.Parse(ViewState["CurrentRequestID"].ToString())).Tables[0];
        if (dtRequirementsCount.Rows.Count > 0 && int.Parse(dtRequirementsCount.Rows[0]["NoOfRequirements"].ToString()) > 0)
        {
            lblMessage.Text = "לא ניתן למחוק בקשה שקיימות בה דרישות עם דרישות תשלום.";
            ViewMessage();
        }
        else
        {
            ModalPopupExtender.Show();            
        }
    }

    protected void btnCreateRequest_Click(object sender, EventArgs e)
    {
        
        
        lblMessage.Text = "";
        SaveData();
        if (lblMessage.Text.Trim().Length == 0)
        {
            Response.Redirect("RequestMainForm.aspx?RequestID=0");
        }
    }
    protected void btnpayRequester_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("../SysTablesManage/SysTablesRequests/RequesterMainForm.aspx?RequesterRowID=" + inpPayRequester.SelectedValue + "&SourceRequestID=" + ViewState["CurrentRequestID"].ToString() + "&RequesterGroupDefault=2");
    }

    protected void btnConfirmDiscount_Click(object sender, EventArgs e)
    {
        ViewState["ConfirmDiscountPersonal"] = true;
    }
    protected void inpDiscountHosp_TextChanged(object sender, EventArgs e)
    {
        if (Utils.isInteger(inpDiscountHosp.Text))
        {
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetMosdot();

            DataRow[] Mosad = ((DataTable)HttpContext.Current.Cache["mosdot"]).Select("Mosad=" + ViewState["GeneralMosad"].ToString());
            if (Mosad.Length > 0)
            {
                if (int.Parse(inpDiscountHosp.Text) != 0 && int.Parse(inpDiscountHosp.Text) != int.Parse(Mosad[0]["DiscountPersonal"].ToString()))
                {
                    inpDiscountHosp.Text = Mosad[0]["DiscountPersonal"].ToString();
                    lblMessage.Text = "באפשרותך להזין הנחה שנקבע למוסד או להזין 0";
                    inpDiscountHosp.Focus();
                    ViewMessage();
                }
            }
        }
        else
        {
            lblMessage.Text = "יש להזין ערך נומרי לשדה הנחת פרסונל";
            inpDiscountHosp.Text = "0";
            inpDiscountHosp.Focus();
            ViewMessage();
        }
    }

    //public bool IsVSRReasonsSelected(DropDownList ddlRequestFormStatus, CheckBoxList chkVSRRequestedReasons)
    //{
    //    blSysTablesRequests obj = new blSysTablesRequests();
    //    short formStatusIndication = 0;
    //    int selectedReasons = 0;

    //    formStatusIndication = obj.GetFormStatusIndication((short)ddlRequestFormStatus.SelectedIndex);

    //    foreach (ListItem item in chkVSRRequestedReasons.Items)
    //    {
    //        if (item.Selected)
    //        {
    //            selectedReasons++;
    //            break;
    //        }
    //    }

    //    return (ddlRequestFormStatus.SelectedIndex == 0 || formStatusIndication == 1 || formStatusIndication == 2 && selectedReasons > 0);        
    //}
    protected void inpRequesterSearch_TextChanged(object sender, EventArgs e)
    {
        CheckRequesterString();

        //TextBox txtRequesterRowId = (TextBox)sender;
        //string requesterCode = txtRequesterRowId.Text.Split(':')[0].ToString();
        //if (Utils.IsNumeric(requesterCode.Trim()))
        //{
        //    blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();            
        //    inpRequester.ClearSelection();
        //    DataTable tblSelectedRequester = objblSysTablesGeneral.GetRequesterByCode(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(requesterCode)).Tables[0];
        //    inpRequester.DataSource = tblSelectedRequester;
        //    inpRequester.DataBind();

        //    //ListItem item = new ListItem();
        //    //item.Value = requesterProps.Rows[0]["RequesterRowID"].ToString();
        //    //item.Text = requesterProps.Rows[0]["RequesterName"].ToString();
        //    //inpRequester.Items.Add(item);
        //    string requesterRowId = tblSelectedRequester.Rows[0]["RequesterRowID"].ToString();

        //    inpRequester.Items.FindByValue(requesterRowId.Trim()).Selected = true;

        //    //inpRequester.SelectedItem.Value = requesterProps.Rows[0]["RequesterRowID"].ToString();
        //    //inpRequester.DataTextField = requesterProps.Rows[0]["RequesterRowID"].ToString();
        //}
        //else
        //    if (!(requesterCode.Trim().Equals("")))
        //    {
        //        inpRequester.ClearSelection();
        //        lblMessage.Text = lblMessage.Text.Trim().Length > 0 ? "<br/>" : "";
        //        lblMessage.Text += "קוד גורם מבקש לא תקין";
        //        ViewMessage();
        //    }
    }

    protected void btnCheckRequester_Click(object sender, EventArgs e)
    {
        CheckRequesterString();
    }

    private void CheckRequesterString()
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";


        TextBox txtRequesterSearch = inpRequesterSearch;

        if (Utils.IsNumeric(txtRequesterSearch.Text.Split(':')[0].Trim()))
        {
            string requesterCode = txtRequesterSearch.Text.Split(':')[0].ToString();
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            inpRequester.ClearSelection();
            DataTable tblSelectedRequester = objblSysTablesGeneral.GetRequesterByCode(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(requesterCode)).Tables[0];
            inpRequester.DataSource = tblSelectedRequester;
            inpRequester.DataBind();
            
            string requesterRowId = tblSelectedRequester.Rows[0]["RequesterRowID"].ToString();

            inpRequester.Items.FindByValue(requesterRowId.Trim()).Selected = true;
            //RequestDemographyInfo.SetRequesterSubServiceContext();

            if (int.Parse(ViewState["CurrentRequestID"].ToString()) == 0)
            {
                string[] RequesterTooltip = GetRequesterAddress(requesterRowId);
                inpRequester.ToolTip = RequesterTooltip[0];
                inpRequesterSearch.ToolTip = inpRequester.ToolTip;

                RequestDemographyInfo.DisplayRequesterSub(int.Parse(RequesterTooltip[1]) > 0);
            }
            UpdateRequesterData();
            inpTZNumber.Focus();
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequester.Text + "'' לא תקין";
        }

        if (Error.Trim().Length > 0)
        {
            inpRequester.ClearSelection();
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = Error;
            inpRequesterSearch.Text = "";
            inpRequesterSearch.Focus();
        }

    }
    private string CheckRequesterStringOnSave()
    {
        string Error = "";

        if (Utils.IsNumeric(inpRequesterSearch.Text.Split(':')[0].Trim()))
        {
            Error = "";
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequester.Text + "'' לא תקין";
        }

        return Error;

    }

    protected void inpPayRequesterSearch_TextChanged(object sender, EventArgs e)
    {
        CheckPayRequesterString();        
    }
    protected void btnCheckPayRequester_Click(object sender, EventArgs e)
    {
        CheckPayRequesterString();
    }
    private void CheckPayRequesterString()
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

        TextBox txtPayRequesterSearch = inpPayRequesterSearch;

        if (Utils.IsNumeric(txtPayRequesterSearch.Text.Split(':')[0].Trim()))
        {
            string requesterCode = txtPayRequesterSearch.Text.Split(':')[0].ToString();
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            inpPayRequester.ClearSelection();
            DataTable tblSelectedRequester = objblSysTablesGeneral.GetRequesterByCode(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(requesterCode)).Tables[0];
            inpPayRequester.DataSource = tblSelectedRequester;
            inpPayRequester.DataBind();

            string requesterRowId = tblSelectedRequester.Rows[0]["RequesterRowID"].ToString();

            inpPayRequester.Items.FindByValue(requesterRowId.Trim()).Selected = true;
            inpPayRequester.ToolTip = GetRequesterAddress(requesterRowId)[0];
            inpPayRequesterSearch.ToolTip = inpPayRequester.ToolTip;            
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblPayRequester.Text + "'' לא תקין";
        }

        if (Error.Trim().Length > 0)
        {
            inpPayRequester.ClearSelection();
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = Error;
            inpPayRequesterSearch.Text = "";
            inpPayRequesterSearch.Focus();
        }

    }
    private string CheckPayRequesterStringOnSave()
    {
        string Error = "";

        if (Utils.IsNumeric(inpPayRequesterSearch.Text.Split(':')[0].Trim()))
        {
            Error = "";
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblPayRequester.Text + "'' לא תקין";
        }

        return Error;

    }

    private string[] GetRequesterAddress(string requesterRowId)
    {
        blSysTablesRequests obj = new blSysTablesRequests();
        DataTable tblRequesterProps = obj.GetRequesterProps(int.Parse(Session["UserMosad"].ToString()), int.Parse(requesterRowId)).Tables[0];

        string[] requesterAddressToolTip = new string[2];

        requesterAddressToolTip[0] = tblRequesterProps.Rows[0]["Street"].ToString() +
                                         tblRequesterProps.Rows[0]["House"].ToString() + ", " +
                                         tblRequesterProps.Rows[0]["CityName"].ToString() + " " +
                                         tblRequesterProps.Rows[0]["ZipCode"].ToString();
        requesterAddressToolTip[1] = tblRequesterProps.Rows[0]["HasDescendants"].ToString().Equals("") ? "0" : tblRequesterProps.Rows[0]["HasDescendants"].ToString();
        return requesterAddressToolTip;
    }

    private void CheckVasar()
    {
        if (Session["VasarWasDeleted"] != null)
            if (Session["VasarWasDeleted"].ToString().Equals("1") || Session["VasarWasDeleted"].ToString().Equals("2"))
        {
            Session["VasarWasDeleted"] = 0;
            Response.Redirect("RequestMainForm.aspx?RequestID=" + ViewState["CurrentRequestID"].ToString());
               
        }
    }
    private void CheckEntityLockingStatus()
    {
        // check if locked by other user 
        long requestID = 0;
        long.TryParse(ViewState["CurrentRequestID"].ToString(), out requestID);
        if (requestID > 0)
        {
            blSysTablesGeneral obj = new blSysTablesGeneral();
            string Message = "";
            if (obj.CheckIfEntityLocked(1, requestID, Session["UserName"].ToString(), out Message))
            {
                CloseAllUpdateButtons();
                lblMessage.Text = Message;
                ViewMessage();
            }
        }
    }
    private void CloseAllUpdateButtons()
    {
        btnConfirmDiscount.Visible = false;
        btnDelete.Visible = false;
        btnOpenRejectLetter.Visible = false;
        btnRejectLetter.Visible = false;
        btnSave.Visible = false;
        RequestGeneralInfo.HideControls();
        RequestRequirementsList.HideControls();
        
    }



    protected void grdLetters_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        HyperLink lnkForLetter = (HyperLink)e.Row.FindControl("lnkLetter");
        if (lnkForLetter != null)
        {
            if (grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString().Trim().Length > 0)
            {
                //lnkForLetter.NavigateUrl = "ViewDocFileFromOT.ashx?FileName=" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "&OT_GUID=" + grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString();
                //lnkForLetter.Target = "_blank";
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromOTService('" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "',"+ grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString() + ",1);";
                
            }
            else
            {
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromHistory(" + grdLetters.DataKeys[e.Row.RowIndex].Values["RowID"].ToString() + ")";

            }
        }
    }
}
