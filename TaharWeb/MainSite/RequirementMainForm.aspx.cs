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
using BLLibrary;
using DALLibrary.DataSets;

public partial class MainSite_RequirementMainForm : System.Web.UI.Page
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
        this.RequirementInfo.OnUploadPDFButton += new EventHandler(RequirementMainForm_OnUploadPDFButton);
        this.RequirementInfo.OnUploadPDFAction += new EventHandler<Utils.PDFUploadEventArgs>(RequirementMainForm_OnUploadPDFAction);

        SessionCheck();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;";
        divAutoCloseDTM.Attributes["style"] = "position:absolute;top:200px;left:450px;width:400px;height:160px;display:none";
        divClicksDataError.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 26, 0, blSecurity.objQueryParams);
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
        ViewState["RequesterGroup"] = 0;
        ViewState["OrderRowID"] = Request["OrderRowID"]!=null? Request["OrderRowID"]: "0";// add order row 
        if (ViewState["OrderRowID"].ToString().Trim().Length == 0)
            ViewState["OrderRowID"] = 0;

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
    protected void Page_PreRender(object sender, EventArgs e)
    {
        
        if (long.Parse(ViewState["CurrentRequirementID"].ToString()) > 0)
        {
            btnDeleteLogicalRequirement.Disabled = RequirementInfo.GetIsOriginalFile() == 1 && short.Parse(ViewState["innerStatus"].ToString()) != 35;
        }
        // check if locked by other user 
        if (!IsPostBack)
        {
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


            //aded eyal logic for visible tru false buttons based on ViewState["innerStatus"]
           
        }
        //if (ViewState["innerStatus"].ToString() == "110")
        //{
        //    btnPayRequest.Visible = true;
        //    btnSetDiscount.Visible = false;
        //    btnMerukOrder.Visible = false;
        //    btnOrderFile.Visible = false;
        //}
    }
    private void CheckRequirementExists()
    {
        if (long.Parse(ViewState["CurrentRequirementID"].ToString()) > 0 && ViewState["isNew"].ToString().Equals("0")) //exists requirement
        {
            
            SetDataOnPage(true);
            RequirementInfo.isInternal = byte.Parse(ViewState["isInternal"].ToString());
            RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            SetVisibleButtons(true);            
        }
        else // new requirement
        {
            divbtnPayment.Visible = false;
            SetDataOnPage(false);
            RequirementInfo.RequirementID = 0;
            RequirementInfo.isInternal = byte.Parse(ViewState["isInternal"].ToString());
            RequirementInfo.RequestID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            //ViewState["OrderRowID"] 
            SetVisibleButtons(false);            
        }

        btnYesLogicalDelete.Enabled = short.Parse(inpSugDeleteReasons.Text) != 0;
    }
    private void SetDataOnPage(bool isRowExist)
    {
        PsycoRestrictionMessage1.SetisPsyhoRestriction(false);
        blRequirements objRequirements = new blRequirements();
        blRequests objRequest = new blRequests();
        DataSet dsResult = new DataSet();
        bool isWritable = true;
        if (isRowExist)
        {
            dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["CurrentRequirementID"].ToString()),0);
            ViewState["isInternal"] = dsResult.Tables[0].Rows[0]["isInternal"].ToString();
            ViewState["RequirementStatus"] = dsResult.Tables[0].Rows[0]["Status"].ToString();
            ViewState["innerStatus"] = dsResult.Tables[0].Rows[0]["InnerStatus"].ToString();
            ViewState["RequestID"] = dsResult.Tables[0].Rows[0]["RequestID"].ToString();
            btnPayment.Attributes["onclick"] = "javascript:OpenDTMPropsWin(" + dsResult.Tables[0].Rows[0]["DTMNumber"].ToString() + ","+dsResult.Tables[0].Rows[0]["DTMStatus"].ToString()+")";
           // btnPayment.Attributes["onclick"] = "return GB_showCenter('תשלום דרישה', this.href,600,990)";
            //btnPayment.NavigateUrl = "../MainSite/DTMRequirements.aspx?fromReq=1&DTMCode=" + dsResult.Tables[0].Rows[0]["DTMNumber"].ToString() + "&DTMStatus=" + dsResult.Tables[0].Rows[0]["DTMStatus"].ToString(); 
            ViewState["DTMNumber"] = dsResult.Tables[0].Rows[0]["DTMNumber"].ToString();
            if (ViewState["DTMNumber"].ToString().Trim().Length == 0)
                ViewState["DTMNumber"] = 0;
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
            ViewState["RequesterGroup"] = dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString();
            ViewState["RequestStatus"] = dsResult.Tables[0].Rows[0]["RequestStatus"].ToString();
            PsycoRestrictionMessage1.SetisPsyhoRestriction(int.Parse(dsResult.Tables[0].Rows[0]["PsychRestriction"].ToString()) == 1);
            isWritable = int.Parse(ViewState["innerStatus"].ToString()) != 30;
        }
        else
        {
            dsResult = objRequest.GetRequestGeneralProperites(long.Parse(ViewState["CurrentRequirementID"].ToString()));
            ViewState["discountPercent"] = dsResult.Tables[0].Rows[0]["discountPercent"].ToString();
            ViewState["RequesterGroup"] = dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString();
            
        }

        PageBuilding.SetFieldsDataOnPage(pnlUpdate, "RequirementInfo", true, isWritable, dsResult.Tables[0].Rows[0]);        
        RequirementInfo.RequestSignDate = inpSignDate.Text;

        if (inpRequester.Text.Length > 22)
        {
            inpRequester.ToolTip = inpRequester.Text;
            inpRequester.Text = inpRequester.Text.Substring(0, 22) + "...";
        }

        if (byte.Parse(ViewState["RequesterGroup"].ToString()) == 9 && ViewState["PaymentTypeAccordingTo"].ToString() == "2")
            btnSetDiscount.Text = "דת\"מ מבוקר";
        else
            btnSetDiscount.Text = "דרישת תשלום";
    }
    private void SetVisibleButtons(bool isRequestExists)
    {
        btnOpenRejectLetter.Visible = isRequestExists;
        btnMerukOrder.Visible = isRequestExists;
        btnOrderFile.Visible = isRequestExists;
        btnDeleteRequirement.Visible = isRequestExists && short.Parse(ViewState["innerStatus"].ToString()) == 99;
        btnDeleteLogicalRequirement.Visible = isRequestExists && short.Parse(ViewState["innerStatus"].ToString()) != 99;
        //btnDeleteLogicalRequirement.Disabled = isRequestExists && RequirementInfo.GetIsOriginalFile() == 1 && short.Parse(ViewState["innerStatus"].ToString()) != 35;
            
        //btnPayRequest.Attributes["style"] = "display:none";
        btnReminder.Visible = false;
        btnMerukazPayRequest.Attributes["style"] = "display:none";
        btnUnitReminder.Visible = false;
        btnSetDiscount.Visible = false;
     
        btnBirthData.Visible = false;
        btnDemographyLetter.Visible = isRequestExists;
        btnCloseAfterZikuy.Visible = false;
        btnCopyRequest.Visible = isRequestExists;


        if (isRequestExists)
        {
            if (int.Parse(ViewState["DTMNumber"].ToString()) > 0)
            {
               divbtnPayment.Visible  = true;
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
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = isRequestExists;
                btnDeleteRequirement.Visible = false;
                btnDeleteLogicalRequirement.Visible = false;
                btnPayRequest.Visible = false;
                btnReminder.Visible = false;
                btnMerukazPayRequest.Visible = false;
                btnUnitReminder.Visible = false;
                btnSetDiscount.Visible = false;
              
                btnBirthData.Visible = false;
                btnDemographyLetter.Visible = isRequestExists;
                btnCloseAfterZikuy.Visible = false;
                btnCopyRequest.Visible = false;
                btnSave.Visible = false;
            }

            if (int.Parse(ViewState["innerStatus"].ToString()) == 2 || int.Parse(ViewState["innerStatus"].ToString()) == 3 || int.Parse(ViewState["innerStatus"].ToString())==91 )  // send to unit , send reminder to unit 
            {
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
              //  btnUnitReminder.Visible = true;
                btnDemographyLetter.Visible = false;
               
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 5 || int.Parse(ViewState["innerStatus"].ToString())==94)   // send payment request 
            { 
                //btnReminder.Visible = true;
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;

               // btnPayment.Visible = Session["isLogicalMosad"].ToString().Equals("0"); //int.Parse(Session["UserMosad"].ToString()) == 90000; // 
               // divbtnPayment.Visible = btnPayment.Visible;
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 90)  // nipuk merukaz
            {
               // btnReminder.Visible = true;
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 4  || int.Parse(ViewState["innerStatus"].ToString()) == 110)   // file received and not delayed
            {
               // btnPayRequest.Attributes["style"] = "display:inline";
                if (int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()) == 2 && (int.Parse(ViewState["RequestStatus"].ToString()) != 6 || Session["isLogicalMosad"].ToString().Equals("1")))
                    btnMerukazPayRequest.Attributes["style"] = "display:inline";
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;
                //added by eyal due to boaz request 02/02/2025
                if (int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()) == 2)
                {
                    btnMerukazPayRequest.Attributes.Remove("style");
                    btnMerukazPayRequest.Style["display"] = "block";
                    btnMerukazPayRequest.Visible = true;
                }
               


                //if (int.Parse(ViewState["isDiscountExists"].ToString()) == 1 && int.Parse(ViewState["isRunDiscountProccess"].ToString()) == 0) // for discount requesters
                //{
                btnSetDiscount.Visible = int.Parse(ViewState["RequestStatus"].ToString()) != 6 || Session["isLogicalMosad"].ToString().Equals("1");
                   // btnPayRequest.Attributes["style"] = "display:inline";
                    //if (int.Parse(ViewState["isPrivateRequesterGroup"].ToString()) == 0)
                    //    btnMerukazPayRequest.Attributes["style"] = "display:inline";
                //}
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 25 && (int.Parse(ViewState["RequestStatus"].ToString()) != 6 ||  Session["isLogicalMosad"].ToString().Equals("1"))) // file not found
            {
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;
                if (int.Parse(ViewState["isPayForNotExists"].ToString()) == 1 )
                {
                    btnSetDiscount.Visible = int.Parse(ViewState["RequestStatus"].ToString()) != 6 || Session["isLogicalMosad"].ToString().Equals("1");
                    if (int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()) == 2 && (int.Parse(ViewState["RequestStatus"].ToString()) != 6 ||  Session["isLogicalMosad"].ToString().Equals("1")))
                        btnMerukazPayRequest.Attributes["style"] = "display:inline";
                }
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 23 || int.Parse(ViewState["innerStatus"].ToString()) == 5 || int.Parse(ViewState["innerStatus"].ToString()) == 6 || int.Parse(ViewState["innerStatus"].ToString()) == 94 ) // for payment and after payment 
            {
                btnOpenRejectLetter.Visible = false;
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;
                btnBirthData.Visible = false;
              //  btnPayment.Visible = Session["isLogicalMosad"].ToString().Equals("0") ; // int.Parse(Session["UserMosad"].ToString()) == 90000;  ;
              //  divbtnPayment.Visible = btnPayment.Visible;
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 7 || int.Parse(ViewState["innerStatus"].ToString()) == 13 || int.Parse(ViewState["innerStatus"].ToString()) == 100 || int.Parse(ViewState["innerStatus"].ToString()) == 101 || int.Parse(ViewState["innerStatus"].ToString()) == 103) // closed payed or for free or debt
            {
                 btnOpenRejectLetter.Visible = false;
                 btnMerukOrder.Visible = false;
                 btnOrderFile.Visible = false;
                 btnDemographyLetter.Visible = false;
                 btnBirthData.Visible = false;
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 93 ) // wait for dtm)
            {
                  btnMerukOrder.Visible = false;
                  btnOrderFile.Visible = false;
                  btnDemographyLetter.Visible = false;
                  btnBirthData.Visible = false;
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 32) // zikuy)
            {
                btnCloseAfterZikuy.Visible = true;
                btnOpenRejectLetter.Visible = false;
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;
                btnBirthData.Visible = false;
            }
            else if (int.Parse(ViewState["innerStatus"].ToString()) == 30) // bitul)
            {
                BirthDataForm.Visible = false;
                RequirementListForDiscount.Visible = false;
                btnCopyRequest.Visible = false;
                btnCloseAfterZikuy.Visible = false;
                btnOpenRejectLetter.Visible = false;
                btnMerukOrder.Visible = false;
                btnOrderFile.Visible = false;
                btnDemographyLetter.Visible = false;
                btnBirthData.Visible = false;
                btnSave.Visible = false;
                btnDeleteLogicalRequirement.Visible = false;
            }
        }

        if (int.Parse(ViewState["innerStatus"].ToString()) != 30)
        {
            if (isRequestExists && int.Parse(ViewState["isInternal"].ToString()) == 1)
            {
                if (ViewState["isBirthLetter"].ToString().Equals("1"))
                {
                    btnBirthData.Visible = true;
                    btnCopyRequest.Visible = false;
                    btnMerukOrder.Visible = int.Parse(ViewState["innerStatus"].ToString()) == 99;
                    btnOrderFile.Visible = int.Parse(ViewState["innerStatus"].ToString()) == 99;
                    BirthDataForm.SetRequirementData(long.Parse(ViewState["CurrentRequirementID"].ToString()));
                    btnDemographyLetter.Visible = false;
                }
                else if (ViewState["SystemCode"].ToString().Equals("9"))
                {
                    btnDemographyLetter.Visible = true;
                    btnBirthData.Visible = false;
                }
            }
            else
            {
                btnBirthData.Visible = false;
                btnDemographyLetter.Visible = false;
            }
        }

    }
    protected void btnReminder_Click(object sender, EventArgs e)
    {

    }
  
    protected void btnPayRequest_Click(object sender, EventArgs e)
    {
        //set inner status send to unit (code 2 )
       // blRequirements objRequirements = new blRequirements();
       // objRequirements.UpdateRequirementInnerStatus(long.Parse(ViewState["CurrentRequirementID"].ToString()), 5, Session["UserName"].ToString());
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.RefreshData();
        SetDataOnPage(true);
        SetVisibleButtons(true);
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters;
        Session["isCreateDTM"] = 1;
        if(int.Parse(ViewState["PayRequesterID"].ToString())>0)
            tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestCourt").Tables[0];
        else
            if (int.Parse(Session["MosadType"].ToString()) == 1)
            {
                if (Session["isLogicalMosad"].ToString().Equals("0"))
                    tblLetters = objblSysTablesGeneral.GetLettersForAction(btnPayRequest.ID.Replace("btn", "").Trim()).Tables[0];
                else
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestMor").Tables[0];
            }
            else
                tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestHosp").Tables[0];

        if (tblLetters.Rows.Count > 0)
        {
            Session["CurrentDTMCode"] = long.Parse(ViewState["DTMNumber"].ToString());
            string ParamList = "RequestID=" + ViewState["RequestID"].ToString() + ";requesterid=" + ViewState["RequesterID"].ToString();// +"&Unitmail=" + RequirementInfo.GetUnitMail();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "');  ", true);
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
    protected void btnOrderFile_Click(object sender, EventArgs e)
    {
        //set inner status send to unit (code 2 )
        blRequirements objRequirements = new blRequirements();
        objRequirements.UpdateRequirementInnerStatus(long.Parse(ViewState["CurrentRequirementID"].ToString()),2,Session["UserName"].ToString());
        RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
        RequirementInfo.RefreshData();
        SetDataOnPage(true);
        SetVisibleButtons(true);
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnOrderFile.ID.Replace("btn", "").Trim()).Tables[0];
        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "RequirementID=" + ViewState["CurrentRequirementID"].ToString() + "&Unitmail=" + RequirementInfo.GetUnitMail()+"&UnitFaxmail="+ RequirementInfo.GetUnitFaxMail();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
        }
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        //divRequrementsDiscount.Attributes["style"] = "display:none";

        blRequirements objRequirements = new blRequirements();

        ModalPopupDiscount.Hide();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;";
        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();
        dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();

        string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)RequirementsRow);
        if (Message.Trim().Length > 0)  //error
        {
            ViewMessage();
            lblMessage.Text = Message;
        }
        else
        {
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["units"] == null)
                objCasheManage.GetUnits();
            DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
            vClinics.RowFilter = "UnitCode=" + RequirementsRow.UnitCode;
            if (vClinics.Count > 0 && RequirementsRow.MosadCode==0)
            {
                RequirementsRow.MosadCode = int.Parse(vClinics[0]["Mosad"].ToString());
            }
            if (RequirementsRow.PaymentType == 51014 && RequirementsRow.DiskQty > 0)   //disks 
            {
                RequirementsRow.DiskBasicTaarifCost = RequirementsRow.MainTarifCost / RequirementsRow.DiskQty;
            }
            else
                RequirementsRow.DiskBasicTaarifCost = 0;
            blRequirements objblRequirements = new blRequirements();
            if (int.Parse(ViewState["isNew"].ToString()) > 0 || objblRequirements.GetStatusByInnerStatus(RequirementsRow.InnerStatus) == 1)   //open or meukav 
            {
                SaveData(RequirementsRow, RequirementsAdditionalFieldsRow);
            }
            else
            {

                DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
                if ((RequirementsRow.InnerStatus == 8 || RequirementsRow.InnerStatus == 16) && vResult.Count == 1)
                    divYesNo.Attributes["style"] = "position:absolute;width:400px;height:100px;display:inline; top:100px;left:300px;";
                else
                    SaveData(RequirementsRow, RequirementsAdditionalFieldsRow);
            }

            int InnerStatus = Convert.ToInt32(RequirementsRow.InnerStatus);
            byte PDFStatusGeneric = 0;
            //added logic eyal new 
            //ViewState["RequesterGroup"]
            switch (Convert.ToInt32(ViewState["RequesterGroup"].ToString()))
            {
                case 4://ממשלה
                    
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 6;
                        


                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        
                    }

                    

                    break;
                case 5://משפט
                    
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 7;
                       


                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                       


                    }
                   
                    break;
                case 7://משטרה
                    
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 10;
                        


                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    
                    break;
                case 22://המוסד עצמו/גורם פנימי
                    
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 14;
                        
                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    
                    break;
                case 9://חברות
                    
                    if (InnerStatus == 5)
                    {
                        PDFStatusGeneric = 8;

                        



                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    
                    break;

                case 2://עורכי דין
                    
                    if (InnerStatus == 2 || InnerStatus == 99 || InnerStatus == 91 || InnerStatus == 3 || InnerStatus == 110 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8)
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 9;
                        


                    }
                    
                    break;
                case 10://אונליין
                    
                    if (InnerStatus == 2 || InnerStatus == 99 || InnerStatus == 91 || InnerStatus == 3 || InnerStatus == 110 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 12;
                        


                    }
                    
                    break;

                case 1://מטופל עבור עצמו
                    
                    if (InnerStatus == 99 || InnerStatus == 110 || InnerStatus == 3 || InnerStatus == 91 || InnerStatus == 2 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8)
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 1;
                        


                    }
                    
                    break;


                case 20://אחר עבור מטופל
                    
                    if (InnerStatus == 99 || InnerStatus == 110 || InnerStatus == 3 || InnerStatus == 91 || InnerStatus == 2 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8)
                    {
                        PDFStatusGeneric = 105;
                        


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 1;
                        


                    }
                    
                    break;
            }

            if (PDFStatusGeneric != 0)
            {
                objRequirements.UpdatePdfStatusByRequirmentid(RequirementsRow.RequirementID, PDFStatusGeneric);
            }

        }

        }
    private void SaveData(dsRequirements.RequirementsRow RequirementsRow, dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow)
    {
        blRequirements objRequirements = new blRequirements();


        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.CreateUser = Session["UserName"].ToString();
      
        

        if (int.Parse(ViewState["isNew"].ToString()) > 0)//new requeirement 
        {

            RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
            RequirementsRow.Status = 1;
            RequirementsRow.InnerStatus = RequirementsRow.InnerStatus = RequirementInfo.GetInnerStatus();  //RequirementInfo.GetFirstinnerStatus();
            // blRequirements.RequirementsRow.PaymentType = 1;
            RequirementsRow.DoctorLicenseNumber = 0;
            RequirementsRow.isAutoLetterDevelope = 0;
            RequirementsRow.RequestID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            //blRequests.RequestsRow.RequestYear = DateTime.Today.Year;
            RequirementsRow.DiscountPersent = RequirementsRow.PaymentType!= 51022? int.Parse(ViewState["discountPercent"].ToString()):0;
            RequirementsRow.isInternal = RequirementInfo.GetisInternalValue();
            RequirementsRow.SugMirpaaMikumFileGroup = RequirementInfo.GetSugMirpaaMikumFileGroup();
            //if (RequirementsRow.InnerStatus == 99 || RequirementsRow.InnerStatus == 2)
                //RequirementsRow.InnerStatus = RequirementInfo.GetInnerStatus();



            ViewState["CurrentRequirementID"] = objRequirements.CreateRequirement(RequirementsRow,long.Parse(ViewState["OrderRowID"].ToString()));
            if (long.Parse(ViewState["CurrentRequirementID"].ToString()) > 0)
            {
                ViewState["isNew"] = "0";
                RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
                RequirementsRow.InnerStatus = RequirementInfo.GetInnerStatus();
                RequirementInfo.SetNewRequirementID();
                RequirementInfo.UpdateTaarif(RequirementsRow);
                //RequirementInfo.SetAdditionalTarifs();

                RequirementsAdditionalFieldsRow.RequirementId = RequirementInfo.RequirementID;
                RequirementsAdditionalFieldsRow.AdministrationCode = 0;//RequirementInfo.GetAdministrationCode();
                RequirementsAdditionalFieldsRow.IsOriginalFile = RequirementInfo.GetIsOriginalFile();
                RequirementsAdditionalFieldsRow.DeleteReasonCode = 0;

                objRequirements.CreateRequirementAdditionalFields(RequirementsAdditionalFieldsRow);
                objRequirements.UpdateRequirementDataForReports(RequirementsAdditionalFieldsRow.RequirementId);


                // add Clicks Data Allow service 
                if (RequirementsRow.SystemCode != 4 && RequirementsRow.SystemCode != 9 && RequirementsRow.SystemCode != 8 && RequirementsRow.SystemCode != 13 && Session["MosadType"].ToString().Equals("1")) 
                {
                    ClicksDataPatients obj = new ClicksDataPatients();
                    string ErrorMessage = obj.SetPatientTZToClicks(long.Parse(inpTZNumber.Text), 1000, User.Identity.Name);
                    if (ErrorMessage.Trim().Length > 0)
                    {
                        divClicksDataError.Attributes["style"] = "position:absolute;top:200px;left:200px;display:inline";
                        lblClicksErrorMessage.Text = "קיימת בעיה בהכנסת הת.ז הנ''ל לאוכלוסיות קליקס לשימוש בתע''ר. יתכן ולא ניתן יהיה להפיק  את התיק בקליקס";
                    }
                }
            }
            // SetRefreshScript();
        }
        else
        {
            RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
            //blRequirements.RequirementsRow.PaymentType = 1;
            RequirementsRow.DoctorLicenseNumber = int.Parse(ViewState["DoctorLicense"].ToString());
            RequirementsRow.isAutoLetterDevelope = 0;
            RequirementsRow.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            RequirementInfo.RequirementID = long.Parse(ViewState["CurrentRequirementID"].ToString());
            short MirpaaMikumCode=RequirementInfo.GetSugMirpaaMikumFileGroup();
            RequirementsRow.SugMirpaaMikumFileGroup = MirpaaMikumCode == null ? (short)0 : MirpaaMikumCode;            

           // if (RequirementsRow.InnerStatus == 99 || RequirementsRow.InnerStatus == 2)
            RequirementsRow.InnerStatus = RequirementInfo.GetInnerStatus();

            RequirementInfo.UpdateTaarif(RequirementsRow);

            blRequests objRequest = new blRequests();
            DataSet dsResult = new DataSet();
            dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["CurrentRequirementID"].ToString()),0);
            RequirementsRow.MainTarifCost = decimal.Parse(dsResult.Tables[0].Rows[0]["BasicCost"].ToString());
            RequirementsRow.PaymentType = int.Parse(dsResult.Tables[0].Rows[0]["PaymentType"].ToString());
            RequirementsAdditionalFieldsRow.RequirementId = long.Parse(ViewState["CurrentRequirementID"].ToString());
            RequirementsAdditionalFieldsRow.AdministrationCode = RequirementInfo.AdministrationCode;
            RequirementsAdditionalFieldsRow.IsOriginalFile = RequirementInfo.GetIsOriginalFile();
            RequirementsAdditionalFieldsRow.DeleteReasonCode = RequirementInfo.GetDeleteReason();

            objRequirements.UpdateRequirement(RequirementsRow);
            objRequirements.UpdateRequirementAdditionalFields(RequirementsAdditionalFieldsRow);
            //RequirementInfo.SetAdditionalTarifs();
        }

        RequirementInfo.UpdateRequestedFileTypes();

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
            blRequirements objRequirements = new blRequirements();
            //isFromWindowDiscount.Value = "0";
            Session["isCreateDTM"] = 0;
            if (isFromWindowDiscount.Value.Equals("0"))
            {
                DataView vResult = new DataView(objRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);
                vResult.Sort = "MainTarifCost ";
                vResult.RowFilter = "innerstatus=4 or innerstatus=8 or innerstatus=16 or innerstatus=25 or innerstatus=110";   // file received or not exists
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
            if (Session["PrintPaymentForDTM"].ToString().Equals("0"))// && long.Parse(ViewState["DTMNumber"].ToString())>0)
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
                    string ParamList = "RequestID=" + ViewState["RequestID"].ToString() + ";requesterid=" + ViewState["RequesterID"].ToString();// +"&Unitmail=" + RequirementInfo.GetUnitMail();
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
            Session["isCreateDTM"] = 0;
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
                    string ParamList = "RequestID=" + ViewState["RequestID"].ToString() + ";requesterid=" + ViewState["RequesterID"].ToString();// +"&Unitmail=" + RequirementInfo.GetUnitMail();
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
            DataTable tblLetters ;
            //if(int.Parse(ViewState["PayRequesterID"].ToString())>0)
            //    tblLetters = objblSysTablesGeneral.GetLettersForAction("RequirementRejectLetterCourt").Tables[0];
            // else
                tblLetters = objblSysTablesGeneral.GetLettersForAction(btnRequirementRejectLetter.ID.Replace("btn", "").Trim()).Tables[0];

        if (tblLetters.Rows.Count > 0)
        {
            int PrintType=RequirementInfo.GetCurrentPrintType();
            string ParamList = "RequirementID=" + ViewState["CurrentRequirementID"].ToString()+";PrintType="+ PrintType;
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
       // divRequrementsDiscount.Attributes["style"] = "position:absolute;width:820px;height:350px;left: 20px;top:20px;display:inline";
        if (!RequirementInfo.CheckisVasarDelete())
        {
            ModalPopupDiscount.Show();
            RequirementListForDiscount.RequestID = long.Parse(ViewState["RequestID"].ToString());
            RequirementListForDiscount.BildRequiremntsList(int.Parse(ViewState["PaymentTypeAccordingTo"].ToString()), int.Parse(ViewState["CurrentRequirementID"].ToString()), int.Parse(ViewState["RequesterGroup"].ToString()));
        }
    }
    protected void btnBirthData_Click(object sender, EventArgs e)
    {
        ModalPopupExtender.Show();
    }

    protected void btnDemographyLetter_Click(object sender, EventArgs e)
    {

        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnDemographyLetter.ID.Replace("btn", "").Trim()).Tables[0];
        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "RequestID=" + ViewState["RequestID"].ToString();
            Session["RequirmentLetterLevelID"] = ViewState["CurrentRequirementID"].ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            RequirementInfo.RefreshData();
            //RequestCostInfo.UpdateAdditionalTarif(101);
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
    protected void btnOpenDemography_Click(object sender, EventArgs e)
    {
        btnDemographyLetter.Visible = !btnDemographyLetter.Visible;
    }
    
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        ModalPopupDiscount.Hide();
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();
        dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();

        string Message = RequirementInfo.CheckFieldsOnPanel((DataRow)RequirementsRow);
        if (Message.Trim().Length > 0)  //error
        {
            ViewMessage();
            lblMessage.Text = Message;
        }
        else
        {
            SaveData(RequirementsRow, RequirementsAdditionalFieldsRow);
        }
    }
    protected void btnViewModular_Click(object sender, EventArgs e)
    {
        BirthDataForm.ViewError();
        ModalPopupExtender.Show();
    }
    protected void btnYesDelete_Click(object sender, EventArgs e)
    {
        blRequirements objRequirements = new blRequirements();        

        if (RequirementInfo.GetInnerStatus() == 99)
        {
            objRequirements.DeleteRequirementsFromTable(long.Parse(ViewState["CurrentRequirementID"].ToString()), int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString(), false);
        }
        else
        {
            objRequirements.SetDeleteStatusToRequirement(long.Parse(ViewState["CurrentRequirementID"].ToString()), RequirementInfo.GetDeleteReason(), 5);
        }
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
        RequirementInfo.UpdateRequestedFileTypes();

        CheckRequirementExists();
        RequirementInfo.RefreshData();
    }
    protected void btnCopyRequest_Click(object sender, EventArgs e)
    {
        blRequirements objRequirements = new blRequirements();
        ViewState["CurrentRequirementID"] =  objRequirements.RequirementCopyExist(long.Parse(ViewState["CurrentRequirementID"].ToString()),Session["UserName"].ToString());

        SetDataOnPage(true);
        //CheckRequirementExists();
        RequirementInfo.isInternal = byte.Parse(ViewState["isInternal"].ToString());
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
        tmpRow.IsOriginalFile = RequirementInfo.isInternal;
        tmpRow.AdministrationCode = RequirementInfo.AdministrationCode;
        tmpRow.DeleteReasonCode = short.Parse(inpSugDeleteReasons.SelectedValue);
        obj.LogicalDeleteRequirementAdditionalFields(tmpRow, Session["UserName"].ToString());        
        CheckRequirementExists();
        RequirementInfo.RefreshData();
        obj.DeleteRequirementsFromTable(long.Parse(ViewState["CurrentRequirementID"].ToString()), int.Parse(Session["UserMosad"].ToString()), Session["UserName"].ToString(), true);
        divYesNoLogicalDelete.Attributes["style"] = "position:absolute;width:400px;height:150px;display:none; top:100px;left:300px";
    }

    private void CloseAllUpdateButtons()
    {
        btnSave.Visible = false;
        btnOrderFile.Visible = false;
        btnUnitReminder.Visible = false;
        btnMerukOrder.Visible = false;
        btnMerukazPayRequest.Visible = false;
        btnAllRequirementPayMerukaz.Visible = false;
        btnPayRequest.Visible = false;
        btnSetDiscount.Visible = false;
        btnOpenRejectLetter.Visible = false;
        btnReminder.Visible = false;
        btnBirthData.Visible = false;
        btnDemographyLetter.Visible = false;
        btnPaymenttest.Visible = false;
        btnDeleteRequirement.Visible = false;
        btnDeleteLogicalRequirement.Visible = false;
        btnCloseAfterZikuy.Visible = false;
        btnCopyRequest.Visible = false;

    }

    protected void btnExit_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral obj = new blSysTablesGeneral();
        obj.UnlockEntity(Session["UserName"].ToString());
    }

    private void CloseWindowFromPDFUpload()
    {
        
    }
    protected void RequirementMainForm_OnUploadPDFButton(object sender, EventArgs e)
    {
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
    }
    protected void RequirementMainForm_OnUploadPDFAction(object sender, Utils.PDFUploadEventArgs Args)
    {
        btnSave.Enabled = Args.btnSaveEnable;
           
    }
}
