using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;
using DALLibrary.DataSets;


public partial class MainSite_RequirementFatherMainForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;";
        divAutoCloseDTM.Attributes["style"] = "position:absolute;top:200px;left:450px;width:400px;height:160px;display:none";
        ltrJavascript.Text = "";
        if (!IsPostBack)
            FormInit();
        else
        {
            if (RequirementListForDiscount.isWinOpen())
                ModalPopupDiscount.Show();
            //divRequrementsDiscount.Attributes["style"] = "display:none";
            SetScriptsOnPage();
            if (Request["__EVENTTARGET"].Equals("refresh"))
                RefreshControlData();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 53, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        blSecurity objSecurity = new blSecurity();
        blSysTablesGeneral objSysTablesGeneral = new blSysTablesGeneral();
        WriteToLog();
        ViewState["isNew"] = 0;
        ViewState["RequirementStatus"] = 0;
        ViewState["innerStatus"] = 0;
        ViewState["RequestID"] = 0;
        ViewState["UnitCode"] = 0;
        ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
        ViewState["isInternal"] = Request["Internal"] != null ? Request["Internal"] : "0";
        ViewState["DoctorLicense"] = 0;
        ViewState["tblSugDeleteReasons"] = objSysTablesGeneral.GetSugDeleteReasons().Tables[0];
        ViewState["PaymentTypeAccordingTo"] = 0;

        inpSugDeleteReasons.DataSource = (DataTable)ViewState["tblSugDeleteReasons"];
        inpSugDeleteReasons.DataValueField = "DeleteReasonCode";
        inpSugDeleteReasons.DataTextField = "DeleteReasonDesc";

        inpSugDeleteReasons.DataBind();

        if (Request["RequirementID"] != null || Request["RequestID"] != null)
        {
            ViewState["CurrentRequirementID"] = Request["RequirementID"] != null ? Request["RequirementID"] : Request["RequestID"];
            ViewState["isNew"] = Request["RequirementID"] != null ? 0 : 1;
            CheckRequirementExists();            
            objSecurity.AddNewTZNumberLog(int.Parse(Session["UserMosad"].ToString()), long.Parse(inpTZNumber.Text), inpPacientName.Text, Session["UserName"].ToString());                       
        }
        else
            Response.Write("<script>window.close()</script>");        
    }

    

    private void CheckRequirementExists()
    {
        if (long.Parse(ViewState["CurrentRequirementID"].ToString()) > 0 && ViewState["isNew"].ToString().Equals("0")) //exists requirement
        {

            SetDataOnPage(true);
            RequirementInfo.isInternal = int.Parse(ViewState["isInternal"].ToString());
            RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            SetVisibleButtons(true);
        }
        else // new requirement
        {

            SetDataOnPage(false);
            RequirementInfo.RequirementID = 0;
            RequirementInfo.isInternal = int.Parse(ViewState["isInternal"].ToString());
            RequirementInfo.RequestID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            SetVisibleButtons(false);
        }

        // Add by Yaron for requirement logical delete
        int sugDeleteReason = inpSugDeleteReasons.Text.Trim().Length > 0 ? int.Parse(inpSugDeleteReasons.Text) : 0;
        btnYesLogicalDelete.Enabled = sugDeleteReason != 0;
    }
    private void SetDataOnPage(bool isRowExist)
    {
        PsycoRestrictionMessage1.SetisPsyhoRestriction(false);
        blRequirements objRequirements = new blRequirements();
        blRequests objRequest = new blRequests();
        DataSet dsResult = new DataSet();
        if (isRowExist)
        {
            dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["CurrentRequirementID"].ToString()), 0);
            ViewState["RequirementStatus"] = dsResult.Tables[0].Rows[0]["Status"].ToString();
            ViewState["isInternal"] = dsResult.Tables[0].Rows[0]["isInternal"].ToString();
            ViewState["innerStatus"] = dsResult.Tables[0].Rows[0]["InnerStatus"].ToString();
            ViewState["RequestID"] = dsResult.Tables[0].Rows[0]["RequestID"].ToString();
            btnPayment.Attributes["onclick"] = "javascript:OpenDTMPropsWin(" + dsResult.Tables[0].Rows[0]["DTMNumber"].ToString() + ","+dsResult.Tables[0].Rows[0]["DTMStatus"].ToString()+")";
            //btnPayment.Attributes["onclick"] = "return GB_showCenter('תשלום דרישה', this.href,600,990)";
           // btnPayment.HRef = "../MainSite/DTMRequirements.aspx?fromReq=1&DTMCode=" + dsResult.Tables[0].Rows[0]["DTMNumber"].ToString() + "&DTMStatus=" + dsResult.Tables[0].Rows[0]["DTMStatus"].ToString(); 
            ViewState["DTMNumber"] = dsResult.Tables[0].Rows[0]["DTMNumber"].ToString();
            if (ViewState["DTMNumber"].ToString().Trim().Length == 0)
                ViewState["DTMNumber"] = 0;
            //btnPayment.Attributes["onclick"] = "javascript:OpenPaymentWin(" + dsResult.Tables[0].Rows[0]["RequestID"].ToString() + ")";
            ViewState["UnitCode"] = dsResult.Tables[0].Rows[0]["UnitCode"].ToString();
            ViewState["isDiscountExists"] = dsResult.Tables[0].Rows[0]["isDiscountExists"].ToString();
            ViewState["isRunDiscountProccess"] = dsResult.Tables[0].Rows[0]["isRunDiscountProccess"].ToString();
            ViewState["isPayForNotExists"] = dsResult.Tables[0].Rows[0]["isPayForNotExists"].ToString();
            ViewState["isPrivateRequesterGroup"] = dsResult.Tables[0].Rows[0]["isPrivateRequesterGroup"].ToString();
            ViewState["PayRequesterID"] = dsResult.Tables[0].Rows[0]["PayRequesterRowID"].ToString();
            ViewState["isBirthLetter"] = dsResult.Tables[0].Rows[0]["isBirthLetter"].ToString();
            ViewState["SystemCode"] = dsResult.Tables[0].Rows[0]["SystemCode"].ToString();
            ViewState["RemainToPay"] = dsResult.Tables[0].Rows[0]["RemainToPay"].ToString();
            ViewState["DoctorLicense"] = dsResult.Tables[0].Rows[0]["DoctorLicenseNumber"].ToString();
            ViewState["RequesterID"] = dsResult.Tables[0].Rows[0]["RequesterRowID"].ToString();
            ViewState["PaymentTypeAccordingTo"] = dsResult.Tables[0].Rows[0]["PaymentTypeAccordingTo"].ToString();
            ViewState["RequestStatus"] = dsResult.Tables[0].Rows[0]["RequestStatus"].ToString();
            ViewState["RequesterGroup"] = dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString();
            PsycoRestrictionMessage1.SetisPsyhoRestriction(int.Parse(dsResult.Tables[0].Rows[0]["PsychRestriction"].ToString()) == 1);
        }
      
        PageBuilding.SetFieldsDataOnPage(pnlUpdate, "RequirementFatherInfo", true, true, dsResult.Tables[0].Rows[0]);
        RequirementInfo.RequestSignDate = inpSignDate.Text;

        if (inpRequester.Text.Length > 22)
        {
            inpRequester.ToolTip = inpRequester.Text;
            inpRequester.Text = inpRequester.Text.Substring(0, 22) + "...";
        }

    }
    private void SetVisibleButtons(bool isRequestExists)
    {
        btnOpenRejectLetter.Visible = isRequestExists;
        
        //Added by Yaron for logical delete 11/10/2015
        //btnDeleteRequirement.Visible = isRequestExists;
        btnDeleteRequirement.Visible = isRequestExists && short.Parse(ViewState["innerStatus"].ToString()) == 99;
        btnDeleteLogicalRequirement.Visible = isRequestExists && short.Parse(ViewState["innerStatus"].ToString()) != 99;


        btnPayRequest.Attributes["style"] = "display:none";
        btnReminder.Visible = false;
        btnMerukazPayRequest.Attributes["style"] = "display:none";
        btnSetDiscount.Visible = false;
        //btnPayment.Visible = false;
        //divbtnPayment.Visible = btnPayment.Visible;
        btnCloseAfterZikuy.Visible = false;



        if (isRequestExists)
        {
            if (int.Parse(ViewState["DTMNumber"].ToString()) > 0)
            {
                divbtnPayment.Visible = true;
                btnPayment.Visible = divbtnPayment.Visible;
            }
            else
            {
                divbtnPayment.Visible = false;
                btnPayment.Visible = divbtnPayment.Visible;
            }
            if (int.Parse(ViewState["RequirementStatus"].ToString()) == 4)
            {
                btnOpenRejectLetter.Visible = false;
                btnDeleteRequirement.Visible = false;                
                btnDeleteLogicalRequirement.Visible = false; // Added by Yaron for logical delete 11/10/2015
                btnPayRequest.Visible = false;
                btnReminder.Visible = false;
                btnMerukazPayRequest.Visible = false;
                btnAllRequirementPayMerukaz.Visible = false;
                btnSetDiscount.Visible = false;
                //btnPayment.Visible = false;
              //  divbtnPayment.Visible = btnPayment.Visible;
                btnCloseAfterZikuy.Visible = false;
                btnSave.Visible = false;
            }
            else
            {
                RequirementInfo.SetButtons(int.Parse(ViewState["innerStatus"].ToString()));
                //if (int.Parse(ViewState["innerStatus"].ToString()) == 5 || int.Parse(ViewState["innerStatus"].ToString()) == 94)   // send payment request 
                //{

                //    btnPayment.Visible =  true;
                //    divbtnPayment.Visible = btnPayment.Visible;
                //}
                //else 
                if (int.Parse(ViewState["innerStatus"].ToString()) == 4)   // file received
                {
                    // btnPayRequest.Attributes["style"] = "display:inline";
                    if (int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()) == 2 && int.Parse(ViewState["RequestStatus"].ToString()) != 6)
                        btnMerukazPayRequest.Attributes["style"] = "display:inline";

                    btnSetDiscount.Visible = int.Parse(ViewState["RequestStatus"].ToString()) != 6 || Session["isLogicalMosad"].ToString().Equals("1");
                    // btnPayRequest.Attributes["style"] = "display:inline";
                    //if (int.Parse(ViewState["isPrivateRequesterGroup"].ToString()) == 0)
                    //    btnMerukazPayRequest.Attributes["style"] = "display:inline";

                }
                else if (int.Parse(ViewState["innerStatus"].ToString()) == 25) // file not found
                {
                    if (int.Parse(ViewState["isPayForNotExists"].ToString()) == 1)
                    {
                        btnSetDiscount.Visible = int.Parse(ViewState["RequestStatus"].ToString()) != 6 || Session["isLogicalMosad"].ToString().Equals("1");
                        if (int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()) == 2 && int.Parse(ViewState["RequestStatus"].ToString()) != 6)
                            btnMerukazPayRequest.Attributes["style"] = "display:inline";
                    }
                }
                else if (int.Parse(ViewState["innerStatus"].ToString()) == 23 || int.Parse(ViewState["innerStatus"].ToString()) == 5 || int.Parse(ViewState["innerStatus"].ToString()) == 6 || int.Parse(ViewState["innerStatus"].ToString()) == 94) // for payment
                {

                    btnOpenRejectLetter.Visible = false;
                   // btnPayment.Visible =  true;
                   // divbtnPayment.Visible = btnPayment.Visible;
                }
                else if (int.Parse(ViewState["innerStatus"].ToString()) == 7 || int.Parse(ViewState["innerStatus"].ToString()) == 13 || int.Parse(ViewState["innerStatus"].ToString()) == 100 || int.Parse(ViewState["innerStatus"].ToString()) == 101 || int.Parse(ViewState["innerStatus"].ToString()) == 103) // closed payed or for free or debt
                {
                    btnOpenRejectLetter.Visible = false;

                }

                else if (int.Parse(ViewState["innerStatus"].ToString()) == 32) // zikuy)
                {
                    btnCloseAfterZikuy.Visible = true;
                    btnOpenRejectLetter.Visible = false;
                }
            }
        }
      
    }
    protected void btnReminder_Click(object sender, EventArgs e)
    {

    }

    protected void btnPayRequest_Click(object sender, EventArgs e)
    {
        //set inner status send to unit (code 2 )
        blRequirements objRequirements = new blRequirements();
        //objRequirements.UpdateRequirementInnerStatus(long.Parse(ViewState["CurrentRequirementID"].ToString()), 5, Session["UserName"].ToString());
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.RefreshData();
        SetDataOnPage(true);
        SetVisibleButtons(true);
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters;
        Session["isCreateDTM"] = 1;
        if (int.Parse(ViewState["PayRequesterID"].ToString()) > 0)
            tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestCourt").Tables[0];
        else if(int.Parse(Session["MosadType"].ToString())==1)
            tblLetters = objblSysTablesGeneral.GetLettersForAction(btnPayRequest.ID.Replace("btn", "").Trim()).Tables[0];
        else
            tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestHosp").Tables[0];
        if (tblLetters.Rows.Count > 0)
        {
            
            Session["CurrentDTMCode"] = long.Parse(ViewState["DTMNumber"].ToString());
            string ParamList = "RequestID=" + ViewState["RequestID"].ToString() + ";requesterid=" + ViewState["RequesterID"].ToString();// +"&Unitmail=" + RequirementInfo.GetUnitMail();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "'); ", true);
        }
        ModalPopupDiscount.Hide();
        //divRequrementsDiscount.Attributes["style"] = "position:absolute;width:820px;height:350px;left: 20px;top:20px;display:none";

    }
    protected void btnMerukOrder_Click(object sender, EventArgs e)
    {
        //set inner status send to unit (code 2 )
        blRequirements objRequirements = new blRequirements();
        objRequirements.UpdateRequirementInnerStatus(long.Parse(ViewState["CurrentRequirementID"].ToString()), 90, Session["UserName"].ToString());
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.RefreshData();
        SetDataOnPage(true);
        SetVisibleButtons(true);
        ViewMessage();
        lblMessage.Text = "הדרישה ממתינה להזמנה מרוכזת";
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
         double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            //divRequrementsDiscount.Attributes["style"] = "display:none";
            ModalPopupDiscount.Hide();
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
            divYesNo.Attributes["style"] = "position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;";
            dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
            dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

            // Added by Yaron for logical delete
            // begin
            dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
            dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();
            // end

            string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)RequirementsRow);
            if (Message.Trim().Length > 0)  //error
            {
                ViewMessage();
                lblMessage.Text = Message;
            }
            else
            {
                CacheManage objCache = new CacheManage();
                if (HttpContext.Current.Cache["units"] == null)
                    objCache.GetUnits();

                DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
                vClinics.RowFilter = "UnitCode=" + RequirementsRow.UnitCode;
                if (vClinics.Count > 0)
                {
                    RequirementsRow.MosadCode = int.Parse(vClinics[0]["Mosad"].ToString());
                } 
                blRequirements objblRequirements = new blRequirements();
                if (int.Parse(ViewState["isNew"].ToString()) > 0 || objblRequirements.GetStatusByInnerStatus(RequirementsRow.InnerStatus) == 1)   //open or meukav 
                {
                    //SaveData(RequirementsRow);
                    SaveData(RequirementsRow, RequirementsAdditionalFieldsRow);
                }
                else
                {

                    DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
                    if ((RequirementsRow.InnerStatus == 8 || RequirementsRow.InnerStatus == 16) && vResult.Count == 1)
                        divYesNo.Attributes["style"] = "position:absolute;width:400px;height:100px;display:inline; top:100px;left:300px;";
                    else
                    {
                        //SaveData(RequirementsRow);
                        SaveData(RequirementsRow, RequirementsAdditionalFieldsRow);
                    }
                }
            }
        }
        Session["LastRequestTime"] = DateTime.Now; 
    }
    
    // This function should be replaced with the "SaveData" function below it, once it would be finished
    private void SaveData(dsRequirements.RequirementsRow RequirementsRow)
    {
        blRequirements objRequirements = new blRequirements();


        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.CreateUser = Session["UserName"].ToString();
        //if (int.Parse(ViewState["isNew"].ToString()) > 0)//new requeirement 
        //{

        //    RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
        //    RequirementsRow.Status = 1;
        //    RequirementsRow.InnerStatus = RequirementInfo.GetFirstinnerStatus();
        //    // blRequirements.RequirementsRow.PaymentType = 1;
        //    RequirementsRow.DoctorLicenseNumber = 0;
        //    RequirementsRow.isAutoLetterDevelope = 0;
        //    RequirementsRow.RequestID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        //    //blRequests.RequestsRow.RequestYear = DateTime.Today.Year;
        //    RequirementsRow.DiscountPersent = int.Parse(ViewState["discountPercent"].ToString());
        //    RequirementsRow.isInternal = RequirementInfo.GetisInternalValue();

        //    ViewState["CurrentRequirementID"] = objRequirements.CreateRequirement(RequirementsRow);
        //    if (long.Parse(ViewState["CurrentRequirementID"].ToString()) > 0)
        //    {
        //        ViewState["isNew"] = "0";
        //        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        //        RequirementInfo.SetNewRequirementID();
        //        //RequirementInfo.SetAdditionalTarifs();
        //    }
        //    // SetRefreshScript();




        //}
        //else
       // {
            RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
            //blRequirements.RequirementsRow.PaymentType = 1;
            RequirementsRow.DoctorLicenseNumber = int.Parse(ViewState["DoctorLicense"].ToString());
            RequirementsRow.isAutoLetterDevelope = 0;
            RequirementsRow.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            RequirementsRow.FileFromDate = DateTime.MinValue;
            RequirementsRow.FileToDate = DateTime.MinValue;
            RequirementsRow.CommentToUnit = "";
            RequirementsRow.CommentToRequester = "";
            RequirementsRow.SugMirpaaMikumFileGroup = 0;
           // RequirementsRow.CopierCode = 0;
            RequirementInfo.UpdateTaarif();

            blRequests objRequest = new blRequests();
            DataSet dsResult = new DataSet();
            dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["CurrentRequirementID"].ToString()), 0);
            RequirementsRow.MainTarifCost = decimal.Parse(dsResult.Tables[0].Rows[0]["BasicCost"].ToString());
            RequirementsRow.PaymentType = int.Parse(dsResult.Tables[0].Rows[0]["PaymentType"].ToString());

            objRequirements.UpdateRequirement(RequirementsRow);
            //RequirementInfo.SetAdditionalTarifs();


      //  }

        
        CheckRequirementExists();
        RequirementInfo.RefreshData();

    }
    private void SaveData(dsRequirements.RequirementsRow RequirementsRow, dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow)
    {
        blRequirements objRequirements = new blRequirements();


        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.CreateUser = Session["UserName"].ToString();
        //if (int.Parse(ViewState["isNew"].ToString()) > 0)//new requeirement 
        //{

        //    RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
        //    RequirementsRow.Status = 1;
        //    RequirementsRow.InnerStatus = RequirementInfo.GetFirstinnerStatus();
        //    // blRequirements.RequirementsRow.PaymentType = 1;
        //    RequirementsRow.DoctorLicenseNumber = 0;
        //    RequirementsRow.isAutoLetterDevelope = 0;
        //    RequirementsRow.RequestID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        //    //blRequests.RequestsRow.RequestYear = DateTime.Today.Year;
        //    RequirementsRow.DiscountPersent = int.Parse(ViewState["discountPercent"].ToString());
        //    RequirementsRow.isInternal = RequirementInfo.GetisInternalValue();

        //    ViewState["CurrentRequirementID"] = objRequirements.CreateRequirement(RequirementsRow);
        //    if (long.Parse(ViewState["CurrentRequirementID"].ToString()) > 0)
        //    {
        //        ViewState["isNew"] = "0";
        //        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        //        RequirementInfo.SetNewRequirementID();
        //        //RequirementInfo.SetAdditionalTarifs();
        //    }
        //    // SetRefreshScript();




        //}
        //else
        // {
        RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
        //blRequirements.RequirementsRow.PaymentType = 1;
        RequirementsRow.DoctorLicenseNumber = int.Parse(ViewState["DoctorLicense"].ToString());
        RequirementsRow.isAutoLetterDevelope = 0;
        RequirementsRow.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementsRow.FileFromDate = DateTime.MinValue;
        RequirementsRow.FileToDate = DateTime.MinValue;
        RequirementsRow.CommentToUnit = "";
        RequirementsRow.CommentToRequester = "";
        RequirementsRow.SugMirpaaMikumFileGroup = 0;
        // RequirementsRow.CopierCode = 0;
        RequirementInfo.UpdateTaarif();

        blRequests objRequest = new blRequests();
        DataSet dsResult = new DataSet();
        dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["CurrentRequirementID"].ToString()), 0);
        RequirementsRow.MainTarifCost = decimal.Parse(dsResult.Tables[0].Rows[0]["BasicCost"].ToString());
        RequirementsRow.PaymentType = int.Parse(dsResult.Tables[0].Rows[0]["PaymentType"].ToString());

        objRequirements.UpdateRequirement(RequirementsRow);
        //RequirementInfo.SetAdditionalTarifs();


        //  }


        CheckRequirementExists();
        RequirementInfo.RefreshData();
    }
    private void SetRefreshScript()
    {
        ltrJavascript.Text = "";
    }

    protected void btnUnitReminder_Click(object sender, EventArgs e)
    {
        if (!ViewState["UnitCode"].ToString().Equals("0") && !ViewState["RequestID"].ToString().Equals("0"))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "openwin", "OpenUnitReminderWin(" + ViewState["UnitCode"].ToString() + "," + ViewState["RequestID"].ToString() + "," + ViewState["CurrentRequirementID"].ToString() + ")", true);
        }
    }
    protected void btnMerukazPayRequest_Click(object sender, EventArgs e)
    {
        if (!RequirementInfo.CheckisVasarDelete())
        {
            //set inner status send to unit (code 2 )
            blRequirements objRequirements = new blRequirements();
            if (isFromWindowDiscount.Value.Equals("0"))
            {
                DataView vResult = new DataView(objRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
                vResult.RowFilter = "innerstatus=4  or innerstatus=8 or innerstatus=16 or innerstatus=25";   // file received 
                for (int i = 0; i < vResult.Count; i++)
                {
                    objRequirements.UpdateRequirementInnerStatus(long.Parse(vResult[i]["RequirementID"].ToString()), 93, Session["UserName"].ToString());
                }
            }
            else
            {
                isFromWindowDiscount.Value = "0";
            }
            RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            RequirementInfo.RefreshData();
            SetDataOnPage(true);
            SetVisibleButtons(true);
            if (Session["PrintPaymentForDTM"].ToString().Equals("0"))// && long.Parse(ViewState["DTMNumber"].ToString()) > 0)
            {
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable tblLetters;
                if (int.Parse(ViewState["PayRequesterID"].ToString()) > 0)
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestCourt").Tables[0];
                else
                    if (int.Parse(Session["MosadType"].ToString()) == 1)
                        tblLetters = objblSysTablesGeneral.GetLettersForAction(btnPayRequest.ID.Replace("btn", "").Trim()).Tables[0];
                    else
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestDTMHosp").Tables[0];
                if (tblLetters.Rows.Count > 0)
                {
                    Session["CurrentDTMCode"] = long.Parse(ViewState["DTMNumber"].ToString());
                    string ParamList = "RequestID=" + ViewState["RequestID"].ToString();// +"&Unitmail=" + RequirementInfo.GetUnitMail();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "'); ", true);
                }
            }
            ViewMessage();
            lblMessage.Text = "הדרישה ממתינה לדת''מ";
            divRequrementsDiscount.Attributes["style"] = "position:absolute;width:820px;height:350px;left: 20px;top:20px;display:none";
        }
    }

    protected void btnAllRequirementPayMerukaz_Click(object sender, EventArgs e)
    {
        if (!RequirementInfo.CheckisVasarDelete())
        {
            //set inner status send to unit (code 2 )
            blRequirements objRequirements = new blRequirements();
            if (isFromWindowDiscount.Value.Equals("0"))
            {
                DataView vResult = new DataView(objRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
                vResult.RowFilter = "innerstatus=4  or innerstatus=8 or innerstatus=16 or innerstatus=25";   // file received 
                for (int i = 0; i < vResult.Count; i++)
                {
                    objRequirements.UpdateRequirementInnerStatus(long.Parse(vResult[i]["RequirementID"].ToString()), 93, Session["UserName"].ToString());
                }
            }
            else
            {
                isFromWindowDiscount.Value = "0";
            }
            RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            RequirementInfo.RefreshData();
            SetDataOnPage(true);
            SetVisibleButtons(true);
            if (Session["PrintPaymentForDTM"].ToString().Equals("0")) // && long.Parse(ViewState["DTMNumber"].ToString()) > 0)
            {
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable tblLetters;
                if (int.Parse(ViewState["PayRequesterID"].ToString()) > 0)
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestCourt").Tables[0];
                else
                    if (int.Parse(Session["MosadType"].ToString()) == 1)
                    tblLetters = objblSysTablesGeneral.GetLettersForAction(btnPayRequest.ID.Replace("btn", "").Trim()).Tables[0];
                else
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestDTMHosp").Tables[0];
                if (tblLetters.Rows.Count > 0)
                {
                    Session["CurrentDTMCode"] = long.Parse(ViewState["DTMNumber"].ToString());
                    string ParamList = "RequestID=" + ViewState["RequestID"].ToString();// +"&Unitmail=" + RequirementInfo.GetUnitMail();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "'); ", true);
                }

                //RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
                //RequirementInfo.RefreshData();
                //SetDataOnPage(true);
                //SetVisibleButtons(true);
            }
            ViewMessage();
            lblMessage.Text = "הדרישות ממתינות לדת''מ";
            divRequrementsDiscount.Attributes["style"] = "position:absolute;width:820px;height:350px;left: 20px;top:20px;display:none";
            btnSetDiscount.Visible = false;
            ModalPopupDiscount.Hide();
        }
    }


    private void SetScriptsOnPage()
    {
        //string divScript = "  var pos = document.getElementById(\"" + btnExit.ClientID + "\"); var divReject = document.getElementById(\"" + divRejectComment.ClientID + "\"); if(divReject!=null) {  divReject.style.left = 300 ; divReject.style.top = 400;} ";
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "div", divScript, true);
    }

    protected void btnRequirementRejectLetter_Click(object sender, EventArgs e)
    {
        //if (inpRejectComments.Text.Trim().Length > 0)
        //{
        blRequirements objblRequirements = new blRequirements();
        objblRequirements.UpdateRejectComment(long.Parse(ViewState["CurrentRequirementID"].ToString()), inpRejectComments.Text);
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters;
        //if(int.Parse(ViewState["PayRequesterID"].ToString())>0)
        //    tblLetters = objblSysTablesGeneral.GetLettersForAction("RequirementRejectLetterCourt").Tables[0];
        // else
        tblLetters = objblSysTablesGeneral.GetLettersForAction(btnRequirementRejectLetter.ID.Replace("btn", "").Trim()).Tables[0];

        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "RequirementID=" + ViewState["CurrentRequirementID"].ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
        }
        //}
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
    private void RefreshControlData()
    {
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.RefreshData();
    }

    protected void btnSetDiscount_Click(object sender, EventArgs e)
    {
        if (!RequirementInfo.CheckisVasarDelete())
        {
            // divRequrementsDiscount.Attributes["style"] = "position:absolute;width:820px;height:350px;left: 20px;top:20px;display:inline";
            ModalPopupDiscount.Show();
            RequirementListForDiscount.RequestID = long.Parse(ViewState["RequestID"].ToString());
            RequirementListForDiscount.BildRequiremntsList(int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()), long.Parse(ViewState["CurrentRequirementID"].ToString()), int.Parse(ViewState["RequesterGroup"].ToString()));
        }
    }
    
    protected void btnRefreshData_Click(object sender, EventArgs e)
    {
        if (Session["isAutoStatusWin"].ToString().Equals("1") || ViewState["RequesterGroup"].ToString().Equals("9")) // or is company 
        {
            if (Session["CurrentAutoCloseDTM"] != null)
            {
                if (int.Parse(Session["CurrentAutoCloseDTM"].ToString()) > 0)
                {
                    ctrRequirementAutoChangeStatus.SetDTMCode(int.Parse(Session["CurrentAutoCloseDTM"].ToString()));
                    divAutoCloseDTM.Attributes["style"] = "position:absolute;top:200px;left:450px;width:400px;height:160px;display:inline";
                    Session["CurrentAutoCloseDTM"] = 0;
                }

            }
            else
                Session["CurrentAutoCloseDTM"] = 0;
        }
        CheckRequirementExists();
        RequirementInfo.RefreshData();
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        ModalPopupDiscount.Hide();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

        // Added by Yaron for requirement logical delete 11/10/2015
        // begin
        dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();
        // end 

        string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)RequirementsRow);
        if (Message.Trim().Length > 0)  //error
        {
            ViewMessage();
            lblMessage.Text = Message;
        }
        else
        {
            //SaveData(RequirementsRow);
            SaveData(RequirementsRow, RequirementsAdditionalFieldsRow); // Added by Yaron for requirement logical delete 11/10/2015
        }
    }
   
    protected void btnYesDelete_Click(object sender, EventArgs e)
    {
        blRequirements objRequirements = new blRequirements();
        objRequirements.DeleteRequirementsFromTable(long.Parse(ViewState["CurrentRequirementID"].ToString()), int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString(), false);
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "delete", "RefreshParent()", true);
    }
    protected void btnCloseAfterZikuy_Click(object sender, EventArgs e)
    {
        blRequirements objRequirements = new blRequirements();
        dsRequirementsPayments.RequirementsPaymentsDataTable tblTemp = new dsRequirementsPayments.RequirementsPaymentsDataTable();
        dsRequirementsPayments.RequirementsPaymentsRow RequirementsPaymentsRow = tblTemp.NewRequirementsPaymentsRow();

        int NewInnerStatus = 7;
        RequirementsPaymentsRow.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementsPaymentsRow.PaymentType = 1;
        RequirementsPaymentsRow.CreateUser = Session["UserName"].ToString();
        RequirementsPaymentsRow.PaymentStepType = 5;
        RequirementsPaymentsRow.ClinicBill = "";
        RequirementsPaymentsRow.Sum = decimal.Parse(ViewState["RemainToPay"].ToString());
        bool isFinish = true;

        objRequirements.AddPayment(RequirementsPaymentsRow, isFinish, NewInnerStatus);
      

        CheckRequirementExists();
        RequirementInfo.RefreshData();
    }
    protected void btnCopyRequest_Click(object sender, EventArgs e)
    {
        blRequirements objRequirements = new blRequirements();
        ViewState["CurrentRequirementID"] = objRequirements.RequirementCopyExist(long.Parse(ViewState["CurrentRequirementID"].ToString()), Session["UserName"].ToString());

        SetDataOnPage(true);
        RequirementInfo.isInternal = int.Parse(ViewState["isInternal"].ToString());
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.FormInit();
        SetVisibleButtons(true);
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
        lblMessage.Text = "נוצרה דרישה חדשה ";
    }

    protected void inpSugDeleteReasons_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnYesLogicalDelete.Enabled = short.Parse(inpSugDeleteReasons.SelectedValue) == 0 ? false : true;
        divYesNoLogicalDelete.Attributes["style"] = "position:absolute;width:400px;height:150px;display:inline; top:100px;left:300px";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
    }

    protected void btnYesLogicalDelete_Click(object sender, EventArgs e)
    {
        blRequirements obj = new blRequirements();
        dsRequirements.RequirementsAdditionalFieldsDataTable tmpTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        dsRequirements.RequirementsAdditionalFieldsRow tmpRow = tmpTable.NewRequirementsAdditionalFieldsRow();
        tmpRow.RequirementId = long.Parse(ViewState["CurrentRequirementID"].ToString());

        // These data does not exist in the RequirementInfo user control. need to check if to add them to the user control
        tmpRow.IsOriginalFile = (short)RequirementInfo.isInternal;
        tmpRow.AdministrationCode = RequirementInfo.AdministrationCode;

        tmpRow.DeleteReasonCode = short.Parse(inpSugDeleteReasons.SelectedValue);
        obj.LogicalDeleteRequirementAdditionalFields(tmpRow, Session["UserName"].ToString());        
        CheckRequirementExists();        
        RequirementInfo.RefreshData();
        obj.DeleteRequirementsFromTable(long.Parse(ViewState["CurrentRequirementID"].ToString()), int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString(), true);
        divYesNoLogicalDelete.Attributes["style"] = "position:absolute;width:400px;height:150px;display:none; top:100px;left:300px";


      
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // check if locked by other user 
            long RequirementID = 0;
            long.TryParse(ViewState["CurrentRequirementID"].ToString(), out RequirementID);
            if (RequirementID > 0 && ViewState["isNew"].ToString().Equals("0"))
            {
                blSysTablesGeneral obj = new blSysTablesGeneral();
                string Message = "";
                if (obj.CheckIfEntityLocked(2, RequirementID, Session["UserName"].ToString(), out Message))
                {
                    CloseAllUpdateButtons();
                    lblMessage.Text = Message;
                    ViewMessage();
                }
            }
        }
    }
    private void CloseAllUpdateButtons()
    {
        btnSave.Visible = false;
        btnMerukazPayRequest.Visible = false;
        btnAllRequirementPayMerukaz.Visible = false;
        btnPayRequest.Visible = false;
        btnSetDiscount.Visible = false;
        btnOpenRejectLetter.Visible = false;
        btnReminder.Visible = false;
        btnPaymenttest.Visible = false;
        btnDeleteRequirement.Visible = false;
        btnDeleteLogicalRequirement.Visible = false;
        btnCloseAfterZikuy.Visible = false;
        btnPayment.Visible = false;
        btnRequirementRejectLetter.Visible = false;

    }


    protected void btnExit_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral obj = new blSysTablesGeneral();
        obj.UnlockEntity(Session["UserName"].ToString());
    }
}