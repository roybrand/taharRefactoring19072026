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
using System.IO;
using System.Collections.Generic;
using HandShakeLib_net48;
using Infrastructure.Configuration;
using Infrastructure.Configuration.Interfaces;
using System.Net;
using Newtonsoft.Json.Linq;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;

//using System.Web.WebPages;

public partial class Controls_RequirementInfo : System.Web.UI.UserControl
{
    public event EventHandler OnUploadPDFButton;
    public event EventHandler<Utils.PDFUploadEventArgs> OnUploadPDFAction;
    public event EventHandler OnPdfAssignmentCanceled;
    private long _RequirementID;
    public long RequirementID
    {
        get
        { return _RequirementID; }
        set
        { _RequirementID = value; }
    }
    private long _RequestID;
    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }
    }
    private string _RequestSignDate;
    public string RequestSignDate
    {
        get
        { return _RequestSignDate; }
        set
        { _RequestSignDate = value; }
    }
    private byte _isInternal;
    public byte isInternal
    {
        get
        { return _isInternal; }
        set
        { _isInternal = value; }
    }
    private int _AdministrationCode;
    public int AdministrationCode
    {
        get
        { return _AdministrationCode; }
        set
        { _AdministrationCode = value; }
    }
    private int _isOriginalFile;
    public int isOriginalFile
    {
        get
        { return _isOriginalFile; }
        set
        { _isOriginalFile = value; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        if (!IsPostBack && (_RequestID > 0 || _RequirementID > 0))
        {
            FormInit();
        }

        //else
        //    SetScriptsOnPage();
        //hideLoder();
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (lnkClinics.Visible)
        {
            string Unit = ClinicsSeferNetList.GetUnit();
            if (Unit.Length > 0)
                inpUnit.Text = Unit;
        }
    }
    public void FormInit()
    {

        ViewState["GeneralMosadMF"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["RequestID"] = _RequestID;
        ViewState["RequestSignDate"] = _RequestSignDate;
        ViewState["RequirementID"] = _RequirementID;
        ViewState["AddTarifTotal"] = "0";
        ViewState["isInternal"] = _isInternal;
        ViewState["UrgentTarif"] = 1;
        ViewState["DoctorLicense"] = 0;
        ViewState["isExceptionalTaarif"] = false;
        ViewState["SugMirpaaMIkumFileGroup"] = 0;
        ViewState["InnerStatus"] = 99;
        ViewState["CurrentInnerStatus"] = 99;
        ViewState["isPDF"] = false;
        ViewState["AdministrationCode"] = 0;
        ViewState["IsOriginalFile"] = 0; //_isOriginalFile;
        ViewState["DeleteReason"] = 0;
        ViewState["isAllServiceChecked"] = 0;
        ViewState["isServices"] = Request["isServices"] == null ? "0" : Request["isServices"];
        ViewState["VasarDeleted"] = 0;
        ViewState["FullTZNumber"] = 0;

        ViewState["OrderRowID"] = Request["OrderRowID"] != null ? Request["OrderRowID"] : "0"; //  add order row id 
        if (ViewState["OrderRowID"].ToString().Trim().Length == 0)
            ViewState["OrderRowID"] = 0;

        ViewState["MosadForTaarifs"] = ViewState["GeneralMosad"];
        ViewState["MosadForTaarifsMF"] = ViewState["GeneralMosadMF"];
        if (Session["isLogicalMosad"].ToString().Equals("1"))
        {
            ViewState["MosadForTaarifs"] = 10000;
            ViewState["MosadForTaarifsMF"] = 1;      //   for calcluate taarif only for MOR  like  Jerusalem 
        }

        if (ViewState["isServices"].ToString().Equals("1"))   //  mor services 
        {
            chkIsDemografyLetterForServices.Visible = true;
        }
        else
        {
            chkIsDemografyLetterForServices.Visible = false;
        }

        SetUnitsServiceContext(1);

        if (int.Parse(Session["MosadType"].ToString()) == 1)
        {
            lblSugMirpaaMikumFileGroup.Attributes["style"] = "display:inline";
            inpSugMirpaaMikumFileGroup.Attributes["style"] = "display:inline";

        }
        else
        {
            lblSugMirpaaMikumFileGroup.Attributes["style"] = "display:none";
            inpSugMirpaaMikumFileGroup.Attributes["style"] = "display:none";
        }
        //inpTotalToPay.Text = "0.00";
        inpPaymentCost.Text = "0.00";
        lnkClinics.Visible = false;

        CheckRequirementExists();
        //long 
        if (long.Parse(ViewState["OrderRowID"].ToString()) > 0 && long.Parse(ViewState["RequirementID"].ToString()) == 0) // when new requirement only 
            CheckandSetOrderRowData();



        // Check if ViewState["RequesterGroup"] is not null and is a string
        if (ViewState["RequesterGroup"] != null && long.Parse(ViewState["RequirementID"].ToString()) != 0)
        {
            string requesterGroup = ViewState["RequesterGroup"].ToString();

            // Create a list of valid values to check against
            var validGroups = new List<string> { "1", "2", "4", "5", "6", "7", "9", "20", "22" };

            // Check if the value is in the valid groups
            if (validGroups.Contains(requesterGroup))
            {
                // Perform the required actions
                tblAttachPDF.Attributes["style"] = "display:inline";

                if (OnUploadPDFAction != null)
                {
                    Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                    Args.btnSaveEnable = true;
                    OnUploadPDFAction(this, Args);
                }
            }
        }
        if (ViewState["RequesterGroup"] != null && long.Parse(ViewState["RequirementID"].ToString()) == 0)
        {
            //tblAttachPDF.Attributes["style"] = "display:none";
        }





    }
    private void CheckandSetOrderRowData()
    {
        blBLOrdersManage objOrder = new blBLOrdersManage();
        DataTable tblRowResult = objOrder.GetBLOrderRowProps(long.Parse(ViewState["OrderRowID"].ToString()), int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0];
        if (tblRowResult.Rows.Count > 0)
        {

            inpFileFromDate.Text = DateTime.Parse(tblRowResult.Rows[0]["FileFromDate"].ToString()).ToString("dd/MM/yyyy");
            inpFileToDate.Text = DateTime.Parse(tblRowResult.Rows[0]["FileToDate"].ToString()).ToString("dd/MM/yyyy");

            switch (int.Parse(tblRowResult.Rows[0]["SugFile"].ToString()))
            {
                //physiotherapy
                case 87:
                    try
                    {
                        inpSystemType.SelectedIndex = -1;
                        inpSystemType.Items.FindByValue("7").Selected = true;
                        SystemTypeSelectedIndexChanged();
                    }
                    catch
                    {

                    }
                    break;
                //taasukatit 
                case 4:
                    try
                    {
                        inpSystemType.SelectedIndex = -1;
                        inpSystemType.Items.FindByValue("10").Selected = true;
                        SystemTypeSelectedIndexChanged();
                    }
                    catch
                    {

                    }
                    break;
                //comunity visits  or archive
                default:
                    if (DateTime.Parse(tblRowResult.Rows[0]["FileFromDate"].ToString()).Year < 1996)   // archive
                    {
                        try
                        {
                            inpSystemType.SelectedIndex = -1;
                            inpSystemType.Items.FindByValue("4").Selected = true;
                            SystemTypeSelectedIndexChanged();
                        }
                        catch
                        {

                        }
                    }

                    break;
            }

            if (Session["isLogicalMosad"].ToString().Equals("1"))   //  for mor only 
            {
                try
                {
                    inpRequestedFileType.SelectedIndex = -1;
                    inpRequestedFileType.Items.FindByValue(tblRowResult.Rows[0]["TaharFileType"].ToString()).Selected = true;
                }
                catch
                {

                }

            }
            else
            {
                foreach (ListItem FileItem in chkRequestedFileType.Items)
                {
                    if (FileItem.Value.Equals(tblRowResult.Rows[0]["TaharFileType"].ToString()))
                    {
                        FileItem.Selected = true;
                        inpRequestedFileTypeText.Text = FileItem.Text;
                        break;
                    }
                }
            }


        }

    }
    private void CheckRequirementExists()
    {
        //tblAttachPDF.Attributes["style"] = "display:none";
        lnkChangeTaarifCost.Visible = false;
        inpMahozotForExSupplier.Visible = false;
        lblMahozotForExSupplier.Visible = false;
        if (long.Parse(ViewState["RequirementID"].ToString()) > 0) //exists requirement
        {
            setPdfInfo(ViewState["RequirementID"].ToString());
            SetDataOnPage(true);
            GetInnerStatuses();

            blRequests objblRequests = new blRequests();
            var hasLetters = objblRequests.GetHasLettersHistoryForRequirement(long.Parse(ViewState["RequirementID"].ToString())).Tables[0];

            if (hasLetters.Rows.Count>0)
            {
                lnkLetterHistory.Visible = true;
                lnkLetterHistory.NavigateUrl = "../MainSite/LettersForRequest.aspx?RequirementID=" + ViewState["RequirementID"].ToString();
                lblNoLetterHistory.Visible = false;
            }
            else
            {
                lblNoLetterHistory.Visible= true;
                lnkLetterHistory.Visible = false;
            }
            divPayments.Attributes["style"] = "display:inline";
            divNewRequirement.Attributes["style"] = "display:none";
            if (inpInnerStatusCode.Text.Length == 0 || inpInnerStatusCode.Text.Equals("99"))   // new requirements or before order 
            {
                inpDaysQtyToReceive.ReadOnly = false;
                inpReceivingDate.ReadOnly = false;
                dateReceivingDate.Enabled = true;
            }
            else
            {
                inpDaysQtyToReceive.ReadOnly = true;
                inpReceivingDate.ReadOnly = true;
                dateReceivingDate.Enabled = false;
            }
            int InnerStatus = int.Parse(inpInnerStatusCode.Text);

            inpPageQty.Enabled = false;
            if (InnerStatus == 99 || InnerStatus == 2 || InnerStatus == 4)
            {
                inpPageQty.Enabled = true;
            }
            if (int.Parse(Session["MosadType"].ToString()) == 1) //  && (inpInnerStatusCode.Text.Equals("99")|| inpInnerStatusCode.Text.Equals("2")))// mahozot
            {

                GetTaarifHistory();
            }
            SetUrgenMekademToTarif();

            // if (!(bool)ViewState["isPDF"])
            CalulateTarif();

            UnitProperties.Visible = inpUnitCode.Text == "" ? false : true;
            GetServiceseForRequiremt();
            if (ViewState["isServices"].ToString().Equals("1"))   //  mor services 
            {

                DisableContorlsForServices();
            }
            else
            {
                try
                {
                    inpSystemType.Items.Remove(inpSystemType.Items.FindByValue("55"));
                }
                catch
                {


                }
            }
        }
        else // new requirement
        {
            SetDataOnPage(false);
            lnkLetterHistory.Visible = false;
            lblNoLetterHistory.Visible = true;
            divPayments.Attributes["style"] = "display:none";
            divNewRequirement.Attributes["style"] = "display:inline";

            if (int.Parse(Session["MosadType"].ToString()) == 1 && short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue) > 0)
                ViewState["InnerStatus"] = 2;//ViewState["FirstInnerStatus"] = 2;
            else
                ViewState["InnerStatus"] = 99;//ViewState["FirstInnerStatus"] = 99;
            ViewState["IsOriginalFile"] = 0;
            if (ViewState["isServices"].ToString().Equals("1"))   //  mor services 
            {
                try
                {
                    inpSystemType.SelectedIndex = -1;
                    inpSystemType.Items.FindByValue("55").Selected = true;
                    DisableContorlsForServices();

                }
                catch
                {


                }
            }
            else if (int.Parse(Session["MosadType"].ToString()) == 1)
            {

                try
                {
                    inpSystemType.Items.Remove(inpSystemType.Items.FindByValue("55"));
                }
                catch
                {


                }

            }
            GetFileTypeBySystemType(true);
            SetDefaultValues();
            SetUrgenMekademToTarif();
            ViewState["BasicCost"] = "0.0";
            CalulateTarif();
            UnitProperties.Visible = inpUnitCode.Text == "" ? false : true;
        }
        DateTime RequestSignDate;
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
        if ((ViewState["RequesterGroup"].ToString().Equals("1") || ViewState["RequesterGroup"].ToString().Equals("20")) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))
        {
            lblFileFromDate.CssClass = "MapFatherRed";
        }
        //GetTarifs();
    }
    private void DisableContorlsForServices()
    {
        inpSystemType.Enabled = false;
        inpFileType.Enabled = false;
        inpRequestedFileTypeText.Enabled = false;
        inpTarifim.Enabled = false;

    }
    //private void GetTarifs()
    //{
    //    blRequirements objblRequirements = new blRequirements();
    //    grdResult.DataSource = objblRequirements.GetRequirementAddiotnalTarifs(long.Parse(ViewState["RequirementID"].ToString()), long.Parse(ViewState["RequestID"].ToString())).Tables[0];
    //    grdResult.DataBind();
    //    decimal Total = 0;
    //    foreach (GridViewRow myRow in grdResult.Rows)
    //    {
    //        if (decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString()) > (decimal)0)
    //        {
    //            CheckBox tmpChk = (CheckBox)myRow.FindControl("chkExist");
    //            tmpChk.Checked = true;
    //            Total += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());
    //        }
    //    }
    //    ViewState["AddTarifTotal"] = Total;
    //    CalculateGrandTotal(Total);

    //}
    //private void CalculateGrandTotal(decimal TarifsTotal)
    //{
    //    decimal GrandTotal = TarifsTotal + decimal.Parse(inpPaymentCost.Text);
    //   // inpTotalToPay.Text = GrandTotal.ToString("#0.00");
    //}
    private void SetDataOnPage(bool isRowExist)
    {
        blRequirements objRequirements = new blRequirements();
        blRequests objRequest = new blRequests();
        DataSet dsResult = new DataSet();
        ViewState["PrevPageQty"] = 0;
        ViewState["BasicCost"] = 0.0;
        ViewState["PagesCost"] = 0.0;
        ViewState["BasicDiskCost"] = 0.0;
        ViewState["PrevDiskQty"] = 0;
        bool isWritable = true;
        if (isRowExist)
        {            
            dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["RequirementID"].ToString()), 0);
            
            ViewState["RequestID"] = dsResult.Tables[0].Rows[0]["RequestID"].ToString();
            ViewState["ZakautCodeTaarif"] = dsResult.Tables[0].Rows[0]["ManualZakautCode"].ToString();
            ViewState["isExceptionalTaarif"] = int.Parse(dsResult.Tables[0].Rows[0]["isExceptionalTaarif"].ToString()) == 1 ? true : false;
            ViewState["PrevPageQty"] = dsResult.Tables[0].Rows[0]["PageQty"].ToString();
            ViewState["BasicCost"] = dsResult.Tables[0].Rows[0]["BasicCost"].ToString();
            ViewState["PagesCost"] = dsResult.Tables[0].Rows[0]["PagesCost"].ToString();
            ViewState["SugMirpaaMikumFileGroup"] = short.Parse(dsResult.Tables[0].Rows[0]["SugMirpaaMikumFileGroup"].ToString()) == null ? 0 : short.Parse(dsResult.Tables[0].Rows[0]["SugMirpaaMikumFileGroup"].ToString());
            ViewState["UnitMosadCode"] = int.Parse(dsResult.Tables[0].Rows[0]["UnitMosadCode"].ToString()) == null ? 0 : int.Parse(dsResult.Tables[0].Rows[0]["UnitMosadCode"].ToString());
            ViewState["AdministrationCode"] = int.Parse(dsResult.Tables[0].Rows[0]["KodMinhelet"].ToString()) == null ? 0 : int.Parse(dsResult.Tables[0].Rows[0]["KodMinhelet"].ToString());
            ViewState["IsOriginalFile"] = byte.Parse(dsResult.Tables[0].Rows[0]["IsOriginalFile"].ToString()) == null ? 0 : short.Parse(dsResult.Tables[0].Rows[0]["IsOriginalFile"].ToString());
            ViewState["DeleteReasonCode"] = short.Parse(dsResult.Tables[0].Rows[0]["DeleteReasonCode"].ToString()) == null ? 0 : short.Parse(dsResult.Tables[0].Rows[0]["DeleteReasonCode"].ToString());
            ViewState["InnerStatus"] = dsResult.Tables[0].Rows[0]["InnerStatus"].ToString();
            ViewState["CurrentInnerStatus"] = dsResult.Tables[0].Rows[0]["InnerStatus"].ToString();
            ViewState["RequestStatus"] = dsResult.Tables[0].Rows[0]["RequestStatus"].ToString();
            ViewState["BasicDiskCost"] = dsResult.Tables[0].Rows[0]["DiskBasicTaarifCost"].ToString();
            ViewState["PrevDiskQty"] = dsResult.Tables[0].Rows[0]["DiskQty"].ToString();
            ViewState["RequirementStatus"] = dsResult.Tables[0].Rows[0]["Status"].ToString();
            isWritable = int.Parse(ViewState["InnerStatus"].ToString()) != 30;

            if (int.Parse(dsResult.Tables[0].Rows[0]["DoctorLicenseNumber"].ToString()) > 0)
            {
                ViewState["DoctorLicense"] = dsResult.Tables[0].Rows[0]["DoctorLicenseNumber"].ToString();
                lnkClinics.Visible = true;
                ClinicsSeferNetList.GetClinicsForDoctor(int.Parse(ViewState["DoctorLicense"].ToString()));
            }

            ViewState["VasarDeleted"] = dsResult.Tables[0].Rows[0]["isVasarDeleted"].ToString();
            ViewState["FullTZNumber"] = dsResult.Tables[0].Rows[0]["FullTZNumber"].ToString().Replace("/", "");
            lblRequirementNumber.ToolTip = "ID : " + ViewState["RequirementID"].ToString();
        }
        else
        {
            dsResult = objRequirements.GetRequirementGeneralProperites(0, long.Parse(ViewState["RequestID"].ToString()));
            ViewState["ZakautCodeTaarif"] = dsResult.Tables[0].Rows[0]["ManualZakautCode"].ToString();
            ViewState["SugMirpaaMikumFileGroup"] = "0";
            ViewState["UnitMosadCode"] = "0";
            ViewState["AdministrationCode"] = "0";
            ViewState["IsOriginalFile"] = "0";
            ViewState["DeleteReason"] = "0";
        }
        ViewState["RequestSignDate"] = dsResult.Tables[0].Rows[0]["RequestSignDate"].ToString();
        ViewState["RequesterGroup"] = dsResult.Tables[0].Rows[0]["RequesterGroup"].ToString();
        
        
        if (ViewState["PdfRowID"] != null)
            insertLog("RequirementInfo, PdfRowID: " + ViewState["PdfRowID"].ToString(), long.Parse(dsResult.Tables[0].Rows[0]["TZnumber"].ToString()), ViewState["PdfRowID"].ToString());
        else
            insertLog("RequirementInfo, PdfRowID is null");
        insertLog("RequirementInfo, requirmentNum: " + ViewState["RequirementID"].ToString(), long.Parse(dsResult.Tables[0].Rows[0]["TZnumber"].ToString()), ViewState["RequirementID"].ToString());
        insertLog("RequirementInfo, requestNum: " + ViewState["RequestID"].ToString(), long.Parse(dsResult.Tables[0].Rows[0]["TZnumber"].ToString()), ViewState["RequestID"].ToString());

        ViewState["GoremMeshalem"] = dsResult.Tables[0].Rows[0]["GoremMeshalem"].ToString();
        ViewState["TotalRequestPages"] = dsResult.Tables[0].Rows[0]["TotalRequestPages"].ToString();
        ViewState["BasicTaarifType"] = 0;
        long RequirementIDBasicPay = 0;
        ViewState["RequirementIDBasicPay"] = 0;
        long.TryParse(dsResult.Tables[0].Rows[0]["RequirementIDBasicPay"].ToString(), out RequirementIDBasicPay);
        if (RequirementIDBasicPay > 0)   // has basic payment requirement
        {
            ViewState["RequirementIDBasicPay"] = RequirementIDBasicPay;
            DataTable tblBasic = objRequirements.GetRequirementGeneralProperites(RequirementIDBasicPay, 0).Tables[0];
            if (tblBasic.Rows.Count > 0)
            {
                ViewState["BasicTaarifType"] = tblBasic.Rows[0]["PaymentType"].ToString();
            }
        }

        DataSet dsDPTables = objRequirements.GetRequirementGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), long.Parse(ViewState["RequestID"].ToString()), long.Parse(ViewState["RequirementID"].ToString()));
        ViewState["tblFileTypes"] = dsDPTables.Tables[0];
        ViewState["tblSystemTypes"] = dsDPTables.Tables[4];
        PageBuilding.BindCombosAndListsToPage(pnlRequirementData, dsDPTables);
        PageBuilding.SetFieldsDataOnPage(pnlRequirementData, "RequirementInfo", isRowExist, isWritable, isRowExist == true ? dsResult.Tables[0].Rows[0] : null);

        dateFileFromDate.Enabled = isWritable;
        dateFileToDate.Enabled = isWritable;
        dateReceivingDate.Enabled = isWritable;
        btnFileFromDate.Visible = isWritable;
        btnFileToDate.Visible = isWritable;
        btnClinicReceiveDate.Visible = isWritable;

        if (!isRowExist)
        {
            try
            {
                inpUrgency.SelectedIndex = -1;
                inpUrgency.Items.FindByValue(dsResult.Tables[0].Rows[0]["UrgenTaarifType"].ToString()).Selected = true;
            }
            catch
            {

                inpUrgency.SelectedIndex = 0;
            }
        }

        ViewState["tblRequestedFileTypes"] = dsResult.Tables[1];
        BuildRequestedFilesList(dsResult.Tables[1]);
        ViewState["CurrentFileType"] = 0;
        long RequirementID = 0;
        if (isRowExist)
        {
            RequirementID = long.Parse(ViewState["RequirementID"].ToString());
            if (int.Parse(dsResult.Tables[0].Rows[0]["SugMirpaaMikumFileGroup"].ToString()) > 0)
            {
                inpSugMirpaaMikumFileGroup.SelectedValue = dsResult.Tables[0].Rows[0]["SugMirpaaMikumFileGroup"].ToString();
                ViewState["InnerStatus"] = dsResult.Tables[0].Rows[0]["InnerStatus"].ToString();
            }

            inpUnitMosadName.Text = dsResult.Tables[0].Rows[0]["UnitMosadName"].ToString();
            //inpAdministrationCode.Text = dsResult.Tables[0].Rows[0]["KodMinhelet"].ToString();
            inpAdministrationDesc.Text = dsResult.Tables[0].Rows[0]["ShemMinhelet"].ToString();
            inpOldSimul.Text = dsResult.Tables[0].Rows[0]["OldSimul"].ToString();

            inpDoctorLicenseNo.Text = dsResult.Tables[0].Rows[0]["DoctorLicenseNumber"].ToString();
            inpDoctorDetails.Text = dsResult.Tables[0].Rows[0]["DoctorDetails"].ToString();
            inpProfessionDesc.Text = dsResult.Tables[0].Rows[0]["ProfessionDesc"].ToString();

            inpIsOriginalFile.Checked = short.Parse(dsResult.Tables[0].Rows[0]["IsOriginalFile"].ToString()) == 1;
            inpDeleteReasonDesc.Text = dsResult.Tables[0].Rows[0]["DeleteReasonDesc"].ToString();
            inpRequesterSimuhin.Text = dsResult.Tables[0].Rows[0]["RequesterSimuhin"].ToString();

            inpUrgency.Enabled = dsResult.Tables[0].Rows[0]["AllowChangeUrgency"].ToString().Equals("1"); //short.Parse(inpInnerStatusCode.Text) == 99 ? true : false;
            lblDeleteReasonDesc.Visible = short.Parse(inpRequirementStatusCode.Text) == 5 ? true : false;
            inpDeleteReasonDesc.Visible = short.Parse(inpRequirementStatusCode.Text) == 5 ? true : false;
            ViewState["CurrentFileType"] = dsResult.Tables[0].Rows[0]["FileType"].ToString();
            if (int.Parse(Session["MosadType"].ToString()) == 1)
            {
                inpIsOriginalFile.Enabled = short.Parse(inpInnerStatusCode.Text) == 4 ? true : false;
                DisplayUnitProperties();
            }


            //Display unit properties on screen



            /*lblUnitDetails.Text = inpRequesterSimuhin.Text.Length > 0 && !(inpOldSimul.Text.Equals("0")) ? lblRequesterSimuhin.Text + ": " + inpRequesterSimuhin.Text + "<br/>" : "";
            lblUnitDetails.Text += inpUnitMosadName.Text.Length > 0 ? inpUnitMosadName.Text : "";
            
            if(inpAdministrationDesc.Text.Trim().Length > 0)
            {
                if(inpUnitMosadName.Text.Trim().Length > 0)
                {
                    lblUnitDetails.Text += ", ";
                }
                lblUnitDetails.Text += inpAdministrationDesc.Text;
            }
            lblUnitDetails.Text += "<br/>";

            lblUnitDetails.Text += inpOldSimul.Text.Trim().Length > 0 && !(inpOldSimul.Text.Equals("0")) ? lblOldSimul.Text + ": " + inpOldSimul.Text + "<br/>" : "";

            lblUnitDetails.Text += inpDoctorLicenseNo.Text.Trim().Length > 0 && !(inpDoctorLicenseNo.Text.Equals("0")) ? inpDoctorLicenseNo.Text : "";

            if (inpDoctorDetails.Text.Trim().Length > 0)
            {
                if (inpDoctorLicenseNo.Text.Trim().Length > 0 && !(inpDoctorLicenseNo.Text.Equals("0")))
                {
                    lblUnitDetails.Text += ", ";
                }
                lblUnitDetails.Text += inpDoctorDetails.Text;
            }
            lblUnitDetails.Text += "<br/>";

            lblUnitDetails.Text += inpProfessionDesc.Text.Trim().Length > 0 ? inpProfessionDesc.Text : "";*/
        }
        else
        {
            inpContactPerson.Text = dsResult.Tables[0].Rows[0]["PDFContactPerson"].ToString();
            inpRequesterCode.Text = dsResult.Tables[0].Rows[0]["RequesterCode"].ToString();
            inpUrgency.Enabled = true;
            inpDeleteReasonDesc.Visible = false;
            inpIsOriginalFile.Enabled = false;
        }
        PaymentPanel.SetData(dsResult, dsDPTables, RequirementID);

        //ViewState["CurrentFileType"] = inpFileType.SelectedValue;
        SetFieldsVisibility(isRowExist);

        //  if (ViewState["isInternal"] != null) SetINternalRequirement();
        GetFileTypeBySystemType(false);
        if (inpDaysQtyToReceive.Text.Equals("0"))
            inpDaysQtyToReceive.Text = "";

        //if (inpMerukazOrderNumber.Text.Equals("0"))
        //    inpMerukazOrderNumber.Text = "";

        //if (inpPageQty.Text.Equals("0"))
        //    inpPageQty.Text = "";
        //if (inpMerukazOrderID.Text.Equals("0"))
        //    inpMerukazOrderID.Text = "";

        inpInnerStatus.ToolTip = inpInnerStatus.Text;
        inpInnerStatus.Text = inpInnerStatus.Text.Length > 21 ? inpInnerStatus.Text.Substring(0, 20) + "..." : inpInnerStatus.Text;
        if (!isRowExist)
        {
            SetRecieveDaysTimes();
            CheckTarifForRequesterGroup();
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                if (dsResult.Tables[0].Rows[0]["PrintOptionCode"].ToString().Trim().Length > 0)
                {
                    inpPrintOptions.SelectedIndex = -1;
                    try
                    {
                        inpPrintOptions.Items.FindByValue(dsResult.Tables[0].Rows[0]["PrintOptionCode"].ToString()).Selected = true;
                    }
                    catch
                    {
                        inpPrintOptions.SelectedIndex = 0;
                    }
                }
            }
        }

        //if (inpMerukazOrderNumber.Text.Length > 0)
        //{
        //    inpMerukazOrderNumber.Visible = false;
        //    inpMerukazOrderID.Visible = false;
        //    lnkViewMerukazLetter.Visible = true;
        //    lnkViewMerukazLetter.NavigateUrl = "javascript:OpenLetterMerukazimFromHistory(" + inpMerukazOrderID.Text + ",1)";
        //    lnkViewMerukazLetter.Text = inpMerukazOrderNumber.Text;
        //}
        //else
        //{
        //    lnkViewMerukazLetter.Visible = false;
        //}
        //if (inpDotamNumber.Text.Length > 0)
        //{
        //    inpDotamNumber.Visible = false;
        //    lnkViewDTMLetter.Visible = true;
        //    lnkViewDTMLetter.NavigateUrl = "javascript:OpenLetterMerukazimFromHistory(" + dsResult.Tables[0].Rows[0]["DTMNumber"].ToString() + ",2)";
        //    lnkViewDTMLetter.Text = inpDotamNumber.Text;
        //}
        //else
        //{
        //    lnkViewDTMLetter.Visible = false;
        //}

        if (ViewState["isServices"].ToString().Equals("1"))
        {
            try
            {
                inpTarifim.SelectedIndex = -1;
                inpTarifim.Items.FindByValue("51008").Selected = true;

            }
            catch
            {

            }

        }
        //if (Session["isLogicalMosad"].ToString().Equals("1"))   // for all mosadot 22.03.19
        //{
        lblServices.Visible = true;
        lnkServices.Visible = true;
        lblServiceCurrency.Visible = true;
        //}
        //else
        //{
        //    lblServices.Visible = false;
        //    lnkServices.Visible = false;
        //    lblServiceCurrency.Visible = false;
        //}
        SetPageDiskControls(int.Parse(inpTarifim.SelectedValue) == 51014); //  diskim    

    }
    private void BuildRequestedFilesList(DataTable tblFileTypes)
    {
        lblRequestedFileType.Visible = true;
        if (Session["isLogicalMosad"].ToString().Equals("1"))   //  for mor only 
        {
            divRequestedFileTypes.Attributes["style"] = "display:none";
            inpRequestedFileType.Visible = true;
            inpRequestedFileType.DataSource = tblFileTypes;
            inpRequestedFileType.DataBind();
            inpRequestedFileType.SelectedIndex = -1;
            ListItem tmpItem = new ListItem("בחר", "0");
            inpRequestedFileType.Items.Insert(0, tmpItem);
            try
            {
                DataRow[] ChoosenType = tblFileTypes.Select("isExists=1");
                if (ChoosenType.Length > 0)
                {
                    inpRequestedFileType.Items.FindByValue(ChoosenType[0]["FileType"].ToString()).Selected = true;
                }
            }
            catch
            {
                inpRequestedFileType.SelectedIndex = 0;
            }

        }
        else
        {
            inpRequestedFileType.Visible = false;
            divRequestedFileTypes.Attributes["style"] = "display:inline";
            chkRequestedFileType.Items.Clear();
            int CheckedFiles = 0;
            string FileName = "";

            foreach (DataRow myRow in tblFileTypes.Rows)
            {
                ListItem tmpItem = new ListItem(myRow["FileTypeDesc"].ToString(), myRow["FileType"].ToString());
                if (myRow["isExists"].ToString().Equals("1"))
                {
                    tmpItem.Selected = true;
                    FileName = myRow["FileTypeDesc"].ToString();
                    CheckedFiles++;
                }
                chkRequestedFileType.Items.Add(tmpItem);
            }
            if (CheckedFiles > 0)
            {
                inpRequestedFileTypeText.Text = CheckedFiles == 1 ? FileName : "נבחרו " + CheckedFiles + " מסמכים";
            }
            else
                inpRequestedFileTypeText.Text = "לא נבחרו מסמכים";
        }

    }
    private void SetFieldsVisibility(bool isVisible)
    {
        //tblIndications.Visible = isVisible;
        inpInnerStatus.Visible = isVisible;

        inpInnerStatusDate.Visible = isVisible;
        lblChangeInnerStatus.Visible = isVisible;
        inpChangeInnerStatus.Visible = isVisible;
    }
    public string CheckFieldsOnPanel(DataRow tmpRow)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        string Message = "";
        char[] delimiter = new char[] { ':' };
        string[] UnitProp = inpUnit.Text.Split(delimiter);
        //  blRequests.RequestsForSearchRow.Unit = 0;
        if (UnitProp.Length == 2)
        {
            int UnitCode = 0;
            int.TryParse(UnitProp[0].Trim(), out UnitCode);
            inpUnitCode.Text = UnitCode.ToString();
        }
        inpReceivingDate.Text = Utils.BuildDate(inpReceivingDate.Text);
        inpDaysQtyToReceive.Text = inpDaysQtyToReceive.Text.Trim().Length > 0 ? inpDaysQtyToReceive.Text : "0";
        inpPageQty.Text = inpPageQty.Text.Trim().Length > 0 ? inpPageQty.Text : "0";
        inpClinicReceiveDate.Text = Utils.BuildDate(inpClinicReceiveDate.Text);
        Message = CheckUnitStringOnSave();
        if (!isRequestedFileTypesChoosen())
            Message = "חובה לבחור תיק מבוקש לדרישה";
        if (Message.Length == 0)
            Message = PageBuilding.CheckFieldsForPage(pnlRequirementData, "RequirementInfo", tmpRow);
        if (Message.Trim().Length == 0)
        {
            if (inpChangeInnerStatus.SelectedIndex > 0)
            {
                tmpRow["InnerStatus"] = byte.Parse(inpChangeInnerStatus.SelectedValue);
            }
            tmpRow["isExceptionalTaarif"] = (bool)ViewState["isExceptionalTaarif"] ? 1 : 0;
            tmpRow["PagesCost"] = decimal.Parse(ViewState["PagesCost"].ToString());
            tmpRow["FreePagesQy"] = int.Parse(ViewState["FreePageQty"].ToString());
            tmpRow["MainTarifCost"] = decimal.Parse(ViewState["BasicCost"].ToString());

        }
        if (Message.Trim().Length == 0)
        {
            if (inpMahozotForExSupplier.Visible)
            {
                if (inpMahozotForExSupplier.SelectedIndex == 0)
                    Message = "עבור דרישות לספקים חיצוניים חובה לבחור מחוז";
                else
                {
                    tmpRow["MosadCode"] = inpMahozotForExSupplier.SelectedValue;
                }
            }
            else
                tmpRow["MosadCode"] = ViewState["UnitMosadCode"];
        }
        if (Message.Trim().Length == 0)
        {
            DateTime RequestSignDate;
            DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);
            if ((ViewState["RequesterGroup"].ToString().Equals("1") || ViewState["RequesterGroup"].ToString().Equals("20")) && inpFileFromDate.Text.Trim().Length == 0 && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022)) //private  requester or other for private ///ViewState["ZakautCodeTaarif"].ToString().Equals("1") &&   for all private 
                Message = "לא הוזן ערך לשדה מתאריך";
        }

        return Message;
    }
    private void CheckUnitString()

    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

        TextBox txtUnitCode = inpUnit;

        if (Utils.IsNumeric(txtUnitCode.Text.Split(':')[0].Trim()))
        {
            string unitCode = txtUnitCode.Text.Split(':')[0].ToString();
            SetSugMirpaaMikumFileGroup(unitCode);
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblUnit.Text + "'' לא תקין";
        }

        if (Error.Trim().Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = Error;
            inpUnit.Text = "";
            inpUnit.Focus();
        }

    }
    private string CheckUnitStringOnSave()
    {
        string Error = "";

        if (Utils.IsNumeric(inpUnit.Text.Split(':')[0].Trim()))
        {
            Error = "";
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblUnit.Text + "'' לא תקין";
        }

        return Error;

    }
    //public void SetAdditionalTarifs()
    //{
    //    blRequirements.RequirementAdditionalTarifsTable.Rows.Clear();
    //    foreach (GridViewRow myRow in grdResult.Rows)
    //    {
    //        CheckBox tmpChk = (CheckBox)myRow.FindControl("chkExist");
    //        if (tmpChk.Checked)
    //        {
    //            blRequirements.RequirementAdditionalTarifsTable.AddRequirementAdditionalTarifsRow(_RequirementID, byte.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString()));
    //        }
    //    }
    //    blRequirements objblRequirements = new blRequirements();
    //    objblRequirements.SetRequirementAddiotnalTarifs(_RequirementID, blRequirements.RequirementAdditionalTarifsTable);
    //}
    //protected void chkExist_CheckedChanged(object sender, EventArgs e)
    //{
    //    CheckBox chkTarif = (CheckBox)sender;
    //    GridViewRow tmpRow = (GridViewRow)chkTarif.Parent.Parent;
    //    decimal Total = decimal.Parse(ViewState["AddTarifTotal"].ToString());
    //    if (chkTarif.Checked)
    //    {
    //        tmpRow.Cells[2].Text = grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString();
    //        Total += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
    //    }
    //    else
    //    {
    //        tmpRow.Cells[2].Text = "0.00";
    //        Total -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
    //    }
    //    ViewState["AddTarifTotal"] = Total;
    //    CalculateGrandTotal(Total);
    //}
    protected void inpTarifim_SelectedIndexChanged(object sender, EventArgs e)
    {

        if (int.Parse(inpTarifim.SelectedValue) == 54013 && int.Parse(ViewState["ZakautCodeTaarif"].ToString()) == 9)   // mahoz  and hospital when file not exists and not company
        {
            try
            {
                inpChangeInnerStatus.SelectedIndex = -1;
                inpChangeInnerStatus.Items.FindByValue("25").Selected = true;
                ViewState["InnerStatus"] = inpChangeInnerStatus.SelectedValue;
            }
            catch
            {

            }
        }
        SetPageDiskControls(int.Parse(inpTarifim.SelectedValue) == 51014); //  diskim 
        ViewState["BasicCost"] = 0.0;
        SetUrgenMekademToTarif();
        CalulateTarif();

    }

    private void CalulateTarif()
    {

        ViewState["FreePageQty"] = 0;
        decimal CurrentTaarifCost = 0;
        decimal.TryParse(ViewState["BasicCost"].ToString(), out CurrentTaarifCost);

        if (int.Parse(Session["MosadType"].ToString()) == 2 && long.Parse(ViewState["RequirementIDBasicPay"].ToString()) != long.Parse(ViewState["RequirementID"].ToString()) && !ViewState["InnerStatus"].ToString().Equals("25"))   // is hospital
        {
            CheckTaarifForHospitals();
        }

        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null || HttpContext.Current.Cache["tarifsExceptions"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        DataView vTarifsToCheck = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        DataView vTarifsException = new DataView((DataTable)HttpContext.Current.Cache["tarifsExceptions"]);

        DataView vResult = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifs, ViewState["RequestSignDate"].ToString(), int.Parse(inpTarifim.SelectedValue), int.Parse(ViewState["MosadForTaarifs"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), int.Parse(ViewState["MosadForTaarifsMF"].ToString()), int.Parse(ViewState["GoremMeshalem"].ToString()));

        int TaarifToCheck = int.Parse(ViewState["BasicTaarifType"].ToString()) > 0 ? int.Parse(ViewState["BasicTaarifType"].ToString()) : int.Parse(inpTarifim.SelectedValue);
        DataView vTaarifToCheck = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifsToCheck, ViewState["RequestSignDate"].ToString(), TaarifToCheck, int.Parse(ViewState["MosadForTaarifs"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), int.Parse(ViewState["MosadForTaarifsMF"].ToString()), int.Parse(ViewState["GoremMeshalem"].ToString()));
        int ToPageNumber = 0;

        ViewState["isExceptionalTaarif"] = false;
        if (vResult.Count > 0)
        {
            if (vTaarifToCheck.Count > 0)
                ToPageNumber = int.Parse(vTaarifToCheck[0]["ToPageNumber"].ToString());
            else
                ToPageNumber = int.Parse(vResult[0]["ToPageNumber"].ToString());

            ViewState["FreePageQty"] = ToPageNumber;

            decimal TotalTarifCost = decimal.Parse(vResult[0]["TotalCost"].ToString());
            vTarifsException.RowFilter = "TaarifCode=" + inpTarifim.SelectedValue + " and Mosad=" + ViewState["MosadForTaarifs"].ToString() + " and RequesterCode=" + inpRequesterCode.Text;
            if (CurrentTaarifCost == 0)
            {
                if (vTarifsException.Count > 0)   // if has exceptional taarif
                {
                    ViewState["isExceptionalTaarif"] = true;
                    TotalTarifCost = decimal.Parse(vTarifsException[0]["TotalCostExceptional"].ToString());
                    inpPaymentCost.Text = TotalTarifCost.ToString("#.##");
                    if (inpPaymentCost.Text.Trim().Length == 0)
                        inpPaymentCost.Text = "0.00";
                    ViewState["BasicCost"] = decimal.Parse(inpPaymentCost.Text);
                }
                else
                {
                    inpPaymentCost.Text = (TotalTarifCost * decimal.Parse(ViewState["UrgentTarif"].ToString())).ToString("#.##");
                    if (inpPaymentCost.Text.Trim().Length == 0)
                        inpPaymentCost.Text = "0.00";
                    ViewState["BasicCost"] = decimal.Parse(inpPaymentCost.Text);
                }
                if (inpPaymentCost.Text.Trim().Length == 0)
                {
                    inpPaymentCost.Text = "0.00";
                    ViewState["BasicCost"] = decimal.Parse(inpPaymentCost.Text);
                }
                if (int.Parse(Session["MosadType"].ToString()) == 2) // hospitals
                {
                    if (TaarifToCheck > 0 && TaarifToCheck != int.Parse(inpTarifim.SelectedValue) && inpPaymentCost.Text.Length == 0)  // not basic requirement
                    {
                        inpPaymentCost.Text = "0.00";
                        ViewState["BasicCost"] = decimal.Parse(inpPaymentCost.Text);
                    }
                }
            }
            //ViewState["PagesCost"] = "0.00";
            if (Utils.isInteger(inpPageQty.Text))
            {
                int pageNumbers = int.Parse(inpPageQty.Text);
                if (int.Parse(Session["MosadType"].ToString()) == 2) // hospitals
                {
                    if (int.Parse(inpTarifim.SelectedValue) == 51008 && inpPageQty.Text.Trim().Length == 0)
                    {
                        inpPaymentCost.Text = "0";
                        ViewState["BasicCost"] = 0.0;

                    }

                    //int NewTotalPages = int.Parse(ViewState["TotalRequestPages"].ToString()) - int.Parse(ViewState["PrevPageQty"].ToString());
                    //if (NewTotalPages + pageNumbers >= ToPageNumber)
                    //{
                    //    if (NewTotalPages >= ToPageNumber)
                    //        // pageNumbers = pageNumbers;// -int.Parse(vResult[0]["ToPageNumber"].ToString());
                    //        inpPaymentCost.Text = (decimal.Parse(inpPaymentCost.Text) + pageNumbers * decimal.Parse(vResult[0]["OverPageCost"].ToString())).ToString();
                    //    else
                    //        inpPaymentCost.Text = (decimal.Parse(inpPaymentCost.Text) + (pageNumbers - (ToPageNumber - NewTotalPages)) * decimal.Parse(vResult[0]["OverPageCost"].ToString())).ToString();

                    //}
                }
                else  // mahozot
                {

                    if (pageNumbers > int.Parse(vResult[0]["ToPageNumber"].ToString()))
                    {
                        pageNumbers = pageNumbers - int.Parse(vResult[0]["ToPageNumber"].ToString());
                        //inpPaymentCost.Text = (decimal.Parse(ViewState["BasicCost"].ToString()) + pageNumbers * decimal.Parse(vResult[0]["OverPageCost"].ToString())).ToString();
                        ViewState["PagesCost"] = pageNumbers * decimal.Parse(vResult[0]["OverPageCost"].ToString());
                    }
                    else
                        ViewState["PagesCost"] = 0;
                }
            }
            else
                inpPageQty.Text = "";

            // disk cost
            if (Utils.isInteger(inpDiskQty.Text))
            {
                int DiskQty = int.Parse(inpDiskQty.Text);
                if (decimal.Parse(ViewState["BasicDiskCost"].ToString()) == 0)
                    ViewState["BasicDiskCost"] = ViewState["BasicCost"];
                //if(int.Parse(ViewState["PrevDiskQty"].ToString())>0)
                //    ViewState["BasicCost"] = decimal.Parse(ViewState["BasicCost"].ToString()) / int.Parse(ViewState["PrevDiskQty"].ToString());
                //ViewState["BasicDiskCost"] = ViewState["BasicCost"];
                ViewState["BasicCost"] = DiskQty * decimal.Parse(ViewState["BasicDiskCost"].ToString());
            }
            else
                inpDiskQty.Text = "";
        }
        else
        {
            inpDaysQtyToReceive.Text = "";
            inpPaymentCost.Text = "0.00";
            ViewState["BasicCost"] = 0.0;

        }
        if (inpPaymentCost.Text.Trim().Length == 0)
        {
            inpPaymentCost.Text = "0.00";
            ViewState["BasicCost"] = 0.0;
        }
        inpPaymentCost.Text = (decimal.Parse(ViewState["PagesCost"].ToString()) + decimal.Parse(ViewState["BasicCost"].ToString())).ToString("#.##");
        if (inpPaymentCost.Text.Trim().Length == 0)
        {
            inpPaymentCost.Text = "0.00";
        }
        //if (long.Parse(ViewState["RequirementID"].ToString()) > 0)
        //{
        //     dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        //     dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

        //    blRequirements objRequirements = new blRequirements();
        //    RequirementsRow.UpdateUser = Session["UserName"].ToString();
        //    RequirementsRow.PaymentType = int.Parse(inpTarifim.SelectedValue);

        //    RequirementsRow.MainTarifCost = inpPaymentCost.Text.Trim().Length > 0 ? decimal.Parse(inpPaymentCost.Text) : 0;
        //    RequirementsRow.PageQty = inpPageQty.Text.Trim().Length > 0 ? int.Parse(inpPageQty.Text) : 0;
        //    RequirementsRow.UrgenTaarifType = int.Parse(inpUrgency.SelectedValue);
        //    RequirementsRow.RequirementID = long.Parse(ViewState["RequirementID"].ToString());
        //    RequirementsRow.isExceptionalTaarif = (bool)ViewState["isExceptionalTaarif"]  ? (byte)1 : (byte)0;

        //    blRequirements objRequirement = new blRequirements();
        //    objRequirement.UpdateRequirementTaarif(RequirementsRow);

        //    DataSet dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["RequirementID"].ToString()), 0);

        //    DataSet dsDPTables = objRequirements.GetRequirementGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), long.Parse(ViewState["RequestID"].ToString()), long.Parse(ViewState["RequirementID"].ToString()));
        //    PaymentPanel.SetData(dsResult, dsDPTables, long.Parse(ViewState["RequirementID"].ToString()));

        //}
        //CalculateGrandTotal(decimal.Parse(ViewState["AddTarifTotal"].ToString()));

    }
    private void CheckTaarifForHospitals()
    {
        int NewTaarif = 0;
        blRequirements objRequirement = new blRequirements();
        NewTaarif = objRequirement.CheckTaarifForHospitals(int.Parse(inpSystemType.SelectedValue), long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpTarifim.SelectedValue), long.Parse(ViewState["RequirementID"].ToString()));
        if (NewTaarif > 0)
        {
            try
            {
                inpTarifim.SelectedIndex = -1;
                inpTarifim.Items.FindByValue(NewTaarif.ToString()).Selected = true;

            }
            catch
            {

            }
        }
        else if (int.Parse(inpTarifim.SelectedValue) == 54013 && int.Parse(ViewState["ZakautCodeTaarif"].ToString()) != 9)
        {
            try
            {
                inpTarifim.SelectedIndex = -1;
                inpTarifim.Items.FindByValue("51004").Selected = true;
            }
            catch
            {

            }

        }

    }
    private void SetRecieveDaysTimes()
    {
        int DaysQty = 0;
        int.TryParse(inpDaysQtyToReceive.Text, out DaysQty);
        if (DaysQty > 0)
        {
            XDateTime sDate = new XDateTime(DateTime.Today.ToString(), XDateTimeType.Business);
            sDate.AddBusinessDays(short.Parse(inpDaysQtyToReceive.Text));
            inpReceivingDate.Text = sDate.Date.ToString("dd/MM/yyyy");
            if (inpInnerStatusCode.Text.Length == 0 || inpInnerStatusCode.Text.Equals("99"))   // new requirements or before order 
            {
                inpDaysQtyToReceive.ReadOnly = false;
                inpReceivingDate.ReadOnly = false;
                dateReceivingDate.Enabled = true;
            }
            else
            {
                inpDaysQtyToReceive.ReadOnly = true;
                inpReceivingDate.ReadOnly = true;
                dateReceivingDate.Enabled = false;
            }

            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetMosdot();

            DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
            vMosdot.RowFilter = "Mosad=" + ViewState["GeneralMosad"].ToString();

            int ClinicDays = Convert.ToInt32(DaysQty * decimal.Parse(vMosdot[0]["UrgenDaysMekadem"].ToString()) / 100);
            XDateTime sDate1 = new XDateTime(DateTime.Today.ToString(), XDateTimeType.Business);
            sDate1.AddBusinessDays((short)ClinicDays);
            inpClinicReceiveDate.Text = sDate1.Date.ToString("dd/MM/yyyy");

        }
        else
        {
            //inpReceivingDate.Text = "";
            inpDaysQtyToReceive.ReadOnly = false;
            inpReceivingDate.ReadOnly = false;
            dateReceivingDate.Enabled = true;
        }
    }
    private void GetInnerStatuses()
    {
        blRequirements objblRequirements = new blRequirements();

        BindDataUtils.BuildComboBoxWithOption(objblRequirements.GetInnerStatusesForRequirement(long.Parse(ViewState["RequirementID"].ToString()), "מ").Tables[0], inpChangeInnerStatus, "ToInnerStatus", "ToStatusDesc", "ToStatusDesc", "", "בחר מצב");

        if (inpChangeInnerStatus.Items.Count > 1)
        {
            lblChangeInnerStatus.Visible = true;
            inpChangeInnerStatus.Visible = true;
        }
        else
        {
            lblChangeInnerStatus.Visible = false;
            inpChangeInnerStatus.Visible = false;
        }
    }

    protected void inpReceivingDate_TextChanged(object sender, EventArgs e)
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        inpReceivingDate.Text = Utils.BuildDate(inpReceivingDate.Text);
        if (inpReceivingDate.Text.Trim().Length > 0)
        {
            try
            {
                if (DateTime.Parse(inpReceivingDate.Text) < DateTime.Today)
                    Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblReceivingDate.Text + "'' קטן מתאריך נוכחי";
            }
            catch
            {
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריך תקין לשדה ''" + lblReceivingDate.Text + "''";
            }
            if (Error.Trim().Length > 0)
            {
                divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
                lblMessage.Text = Error;
                inpReceivingDate.Text = "";
            }
        }
    }
    public void RefreshData()
    {
        CheckRequirementExists();
    }
    public void SetNewRequirementID()
    {
        ViewState["RequirementID"] = _RequirementID;
    }
    public void SetRequrementDataPDf()
    {
        ViewState["RequirementID"] = _RequirementID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["GeneralMosadMF"] = Session["UserMosadForDemo"].ToString();
        ViewState["AddTarifTotal"] = "0";
        ViewState["RequestSignDate"] = _RequestSignDate;
        ViewState["isPDF"] = true;
        ViewState["isServices"] = 0;
        ViewState["MosadForTaarifs"] = ViewState["GeneralMosad"];
        ViewState["MosadForTaarifsMF"] = ViewState["GeneralMosadMF"];
        if (Session["isLogicalMosad"].ToString().Equals("1"))
        {
            ViewState["MosadForTaarifs"] = 10000;
            ViewState["MosadForTaarifsMF"] = 1;      //   for calcluate taarif only for MOR  like  Jerusalem 
        }


        inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();
        inpPaymentCost.Text = "0.00";
        CheckRequirementExists();
        inpChangeInnerStatus.Attributes.Add("onchange", "javascript:UpdateparentStatus()");


    }
    public string GetUnitMail()
    {
        return inpUnitMail.Text;
    }
    public string GetUnitFaxMail()
    {
        return inpUnitFaxMail.Text;
    }
    private void SetScriptsOnPage()
    {
        string divScript = "  var pos = document.getElementById(\"" + inpComments.ClientID + "\");";
        divScript += " if(divL!=null ) { divL.style.left = getPositionLeft(pos) + 100; divL.style.top = getPositionTop(pos) -30;}";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "div", divScript, true);
    }
    protected void inpSystemType_SelectedIndexChanged(object sender, EventArgs e)
    {
        SystemTypeSelectedIndexChanged();
    }


    private void SystemTypeSelectedIndexChanged()
    {
        GetFileTypeBySystemType(true);
        SetUnitsServiceContext(1);
        if (int.Parse(inpSystemType.SelectedValue) == 6 || int.Parse(inpSystemType.SelectedValue) == 9)
        {
            ViewState["isInternal"] = "1";
            // SetINternalRequirement();

        }
        else
            ViewState["isInternal"] = "0";
        SetDefaultValues();
        CheckTarifForRequesterGroup();
        ViewState["BasicCost"] = 0.0;
        CalulateTarif();
        // check taasukatit
        if (int.Parse(inpSystemType.SelectedValue) == 10)
            SetUnitsServiceContext(3);


        if (int.Parse(inpSystemType.SelectedValue) == 13 && long.Parse(ViewState["RequirementID"].ToString()) == 0)   // where new requirements
        {
            SetUnitsServiceContext(4);
            inpMahozotForExSupplier.Visible = true;
            lblMahozotForExSupplier.Visible = true;
        }
        else
        {
            inpMahozotForExSupplier.Visible = false;
            lblMahozotForExSupplier.Visible = false;
        }
    }
    private void GetFileTypeBySystemType(bool changeSystem)
    {
        if (inpSystemType.Items.Count > 0)
        {
            DataView vResult = new DataView((DataTable)ViewState["tblFileTypes"]);
            vResult.RowFilter = "SystemCode=" + inpSystemType.SelectedValue;
            inpFileType.Items.Clear();
            inpFileType.DataSource = vResult;
            inpFileType.DataBind();
            inpFileType.Items.Insert(0, "");
            inpFileType.Items[0].Value = "0";
            if (vResult.Count > 0)
                inpFileType.Items[0].Text = vResult[0]["ChooseWord"].ToString();
            else
                inpFileType.Items[0].Text = "אין ערכים לבחירה";
            if (!changeSystem)
            {
                int CurrentFileType = ViewState["CurrentFileType"] != "" ? int.Parse(ViewState["CurrentFileType"].ToString()) : 0;
                if (CurrentFileType > 0)
                    inpFileType.Items.FindByValue(CurrentFileType.ToString()).Selected = true;
            }
        }
    }
    private void SetINternalRequirement()
    {
        if (ViewState["isInternal"].ToString().Equals("1"))
        {
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["global"] == null)
                objCasheManage.GetGlobalParams();
            if (HttpContext.Current.Cache["mosdot"] == null)
                objCasheManage.GetGlobalParams();

            DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
            vGlobals.RowFilter = "ParamCode='InternalRequirementSystemCode'";

            DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
            vMosdot.RowFilter = "Mosad=" + ViewState["GeneralMosad"].ToString();

            if (vGlobals.Count > 0)
            {
                if (vMosdot.Count > 0)
                {
                    inpUnit.ReadOnly = true;
                    lblUnit.Enabled = false;

                    if (inpUnit.Text == "")
                        inpUnit.Text = vMosdot[0]["MainUnitCode"].ToString() + " : " + vMosdot[0]["UnitDesc"].ToString();
                }
                try
                {
                    inpSystemType.SelectedIndex = -1;
                    inpSystemType.Items.FindByValue(vGlobals[0]["ParamValue"].ToString()).Selected = true;

                }
                catch
                {

                }

                // inpSystemType.Enabled = false;
                // lblSystemType.Enabled = false;
            }
        }
    }

    protected void inpPageQty_TextChanged(object sender, EventArgs e)
    {

        ViewState["BasicCost"] = 0.0;
        CalulateTarif();

    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        RefreshData();
    }
    protected void inpUrgency_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["BasicCost"] = 0.0;
        SetUrgenMekademToTarif();
        CalulateTarif();
    }
    private void SetUrgenMekademToTarif()
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        vTarifs.RowFilter = "taariftype=" + inpUrgency.SelectedValue;
        if (vTarifs.Count > 0)
        {
            ViewState["UrgentTarif"] = vTarifs[0]["MekademTaarif"].ToString();
            inpDaysQtyToReceive.Text = vTarifs[0]["DayNumbers"].ToString();
        }
        else
        {
            ViewState["UrgentTarif"] = 1;
            inpDaysQtyToReceive.Text = "0";
        }
        SetRecieveDaysTimes();
        if (inpDaysQtyToReceive.Text.Equals("0"))
            inpDaysQtyToReceive.Text = "";
    }

    private void CheckTarifForRequesterGroup()
    {
        blRequests objblRequests = new blRequests();

        int TarifCode;
        try
        {

            TarifCode = objblRequests.CheckTarifForRequesterGroup(long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpSystemType.SelectedValue));


        }
        catch
        {
            TarifCode = 0;
        }
        if (TarifCode > 0)
        {
            inpTarifim.SelectedIndex = -1;
            try
            {
                inpTarifim.Items.FindByValue(TarifCode.ToString()).Selected = true;
                ViewState["BasicCost"] = 0.0;
                CalulateTarif();
            }
            catch
            {
                inpTarifim.SelectedIndex = 0;
            }
        }
    }
    public void UpdateRequestedFileTypes()
    {
        string FileList = "";
        if (Session["isLogicalMosad"].ToString().Equals("1"))   //  for mor only 
        {
            FileList = inpRequestedFileType.SelectedValue;
        }
        else
        {
            foreach (ListItem item in chkRequestedFileType.Items)
            {
                if (item.Selected)
                {
                    FileList += FileList.Length > 0 ? "," + item.Value : item.Value;
                }
            }
        }
        if (FileList.Length > 0)
        {
            blRequirements objRequirements = new blRequirements();
            objRequirements.UpdateRequestedFileTypes(long.Parse(ViewState["RequirementID"].ToString()), FileList, false);
        }
    }

    private void SetDefaultValues()
    {
        inpUnit.Text = "";
        blRequirements objRequirements = new blRequirements();
        DataView vDefaults = new DataView(objRequirements.GetRequirementDefaultValues(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpSystemType.SelectedValue)).Tables[0]);
        vDefaults.RowFilter = "ValueCode='DefaultUnit'";
        if (vDefaults.Count > 0)
        {
            inpUnit.Text = vDefaults[0]["Value"].ToString();
            SetSugMirpaaMikumFileGroup(inpUnit.Text.Split(':')[0].ToString());
        }
        vDefaults.RowFilter = "ValueCode='DefaultInnerStatus'";
        if (vDefaults.Count > 0)
        {
            ViewState["InnerStatus"] = vDefaults[0]["Value"].ToString();
            //ViewState["FirstInnerStatus"] = vDefaults[0]["Value"].ToString();
        }
        vDefaults.RowFilter = "ValueCode='DefaultDeliveryCode'";
        if (vDefaults.Count > 0)
        {

            inpDeliveryTypes.SelectedIndex = -1;
            try
            {
                inpDeliveryTypes.Items.FindByValue(vDefaults[0]["Value"].ToString().Trim()).Selected = true;
            }
            catch
            {


            }
        }
        vDefaults.RowFilter = "ValueCode='DefaultFileType'";
        chkRequestedFileType.ClearSelection();
        inpRequestedFileTypeText.Text = "לא נבחרו מסמכים";

        if (vDefaults.Count > 0)
        {
            try
            {
                BuildRequestedFilesList((DataTable)ViewState["tblRequestedFileTypes"]);

                ListItem tmpItem = chkRequestedFileType.Items.FindByValue(vDefaults[0]["Value"].ToString());
                if (tmpItem != null)
                {
                    chkRequestedFileType.Items.Remove(tmpItem);
                    chkRequestedFileType.Items.Insert(0, tmpItem);
                    chkRequestedFileType.Items[0].Selected = true;
                    inpRequestedFileTypeText.Text = chkRequestedFileType.SelectedItem.Text;
                }

            }
            catch
            { }
        }

        vDefaults.RowFilter = "ValueCode='DefaultFilePrint'";
        if (vDefaults.Count > 0 && inpPrintOptions.SelectedIndex == 0)
        {

            inpPrintOptions.SelectedIndex = -1;
            try
            {
                inpPrintOptions.Items.FindByValue(vDefaults[0]["Value"].ToString().Trim()).Selected = true;
            }
            catch
            {


            }
        }

        vDefaults.RowFilter = "ValueCode='DefaultMainFileType'";
        if (vDefaults.Count > 0)
        {

            inpFileType.SelectedIndex = -1;
            try
            {
                inpFileType.Items.FindByValue(vDefaults[0]["Value"].ToString().Trim()).Selected = true;
            }
            catch
            {


            }
        }

    }
    //public byte GetFirstinnerStatus()
    //{
    //    return byte.Parse(ViewState["FirstInnerStatus"].ToString());
    //}
    public byte GetisInternalValue()
    {
        return byte.Parse(ViewState["isInternal"].ToString());
    }

    public short GetSugMirpaaMikumFileGroup()
    {
        return short.Parse(ViewState["SugMirpaaMikumFileGroup"].ToString());
    }

    public byte GetInnerStatus()
    {
        return byte.Parse(ViewState["InnerStatus"].ToString());
    }

    public int GetUnitMosadCode()
    {
        return int.Parse(ViewState["UnitMosadCode"].ToString());
    }

    public int GetAdministrationCode()
    {
        return int.Parse(ViewState["AdministrationCode"].ToString());
    }

    public byte GetIsOriginalFile()
    {
        return byte.Parse(ViewState["IsOriginalFile"].ToString());
    }

    public short GetDeleteReason()
    {
        return short.Parse(ViewState["DeleteReason"].ToString());
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
    protected void inpChangeInnerStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        // int CurrentInnerStatus = int.Parse(inpChangeInnerStatus.SelectedValue);
        if (int.Parse(inpChangeInnerStatus.SelectedValue) == 99 || int.Parse(inpChangeInnerStatus.SelectedValue) == 2)
            SetInnerStatus(short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue));
        else
            ViewState["InnerStatus"] = inpChangeInnerStatus.SelectedValue;
        if ((int.Parse(inpChangeInnerStatus.SelectedValue) == 100 || int.Parse(inpChangeInnerStatus.SelectedValue) == 103) && int.Parse(ViewState["RequestStatus"].ToString()) == 6)
        {
            try
            {
                inpChangeInnerStatus.SelectedIndex = 0;
                ViewState["InnerStatus"] = ViewState["CurrentInnerStatus"];
                //inpChangeInnerStatus.Items.FindByValue(CurrentInnerStatus.ToString()).Selected = true;
            }

            catch
            {

            }
            ViewMessage();
            lblMessage.Text = "בקשה מעוכבת בשל טופס שגוי. לא ניתן להעביר לגורם המבקש";
        }
        else
        if (int.Parse(inpChangeInnerStatus.SelectedValue) == 25 || int.Parse(inpChangeInnerStatus.SelectedValue) == 16 || int.Parse(inpChangeInnerStatus.SelectedValue) == 8)   // mahoz  and hospital when file not exists
        {
            if (int.Parse(inpChangeInnerStatus.SelectedValue) == 25)
            {
                try
                {
                    try
                    {
                        inpTarifim.SelectedIndex = -1;
                        inpTarifim.Items.FindByValue("54013").Selected = true;

                    }
                    catch
                    {
                        inpTarifim.SelectedIndex = -1;
                        inpTarifim.Items.FindByValue("51004").Selected = true;

                    }
                }
                catch { }
            }
            else
            {
                try
                {
                    inpTarifim.SelectedIndex = -1;
                    inpTarifim.Items.FindByValue("51004").Selected = true;


                }
                catch
                {

                }
            }
            ViewState["BasicCost"] = 0.0;
            CalulateTarif();
        }
        else if (int.Parse(inpChangeInnerStatus.SelectedValue) == 100 || int.Parse(inpChangeInnerStatus.SelectedValue) == 103)   // check vasar deleted 
        {


            int CheckCode = 0;
            string VasarErrorMessage = "";
            if (ctrVasarDeletedData.CheckVasarDeleted(ViewState["FullTZNumber"].ToString(), long.Parse(ViewState["RequestID"].ToString()), out CheckCode, out VasarErrorMessage))
            {
                inpChangeInnerStatus.SelectedIndex = 0;
                mpeVasarDelete.Show();

            }
            else if (CheckCode == 1)  // was deleted
            {
                inpChangeInnerStatus.SelectedIndex = 0;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "vasarError", "alert('" + VasarErrorMessage + "');", true);
            }
        }
        if (!(bool)ViewState["isPDF"])
        {
            int requesterGroup = int.Parse(ViewState["RequesterGroup"].ToString());
            int requirementInnerStatus = int.Parse(inpChangeInnerStatus.SelectedValue);
            bool isPDFAttachmentAllowed = false;
            if (int.Parse(ViewState["RequirementStatus"].ToString()) == 1) // סטטוס דרישה פתוח
            {
                /*
                        RequesterGroup	GroupDesc
                        1	מטופל עבור עצמו
                        2	עורכי דין
                        3	ביטוח לאומי
                        4	משרדי ממשלה
                        5	בתי משפט
                        6	מערכת בריאות
                        7	משטרה/בתי סוהר
                        9	חברות
                        20	אחר עבור מטופל
                        22	המוסד עצמו/גורם פנימי



                      "99 = טרם הזמנה" "2 = נשלחה בקשה ליחידה", "91= ממתין לתזכורת ליחידה", "3 = נשלחה תזכורת ליחידה", 110 תיק מידע הגיע 
                */
                switch (requesterGroup)
                {
                    case 4:// בתי משפט 
                           //if (new int[] { 7, 4, 13, 25, 8, 5 }.Contains(requirementInnerStatus))
                           //{
                        tblAttachPDF.Attributes["style"] = "display:inline";
                        if (OnUploadPDFAction != null)
                        {
                            Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                            Args.btnSaveEnable = true;
                            OnUploadPDFAction(this, Args);
                        }
                        //}
                        break;

                    case 5://משרדי ממשלה
                           //if (new int[] { 7, 4, 13, 25, 8, 5 }.Contains(requirementInnerStatus))
                           //{
                        tblAttachPDF.Attributes["style"] = "display:inline";
                        if (OnUploadPDFAction != null)
                        {
                            Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                            Args.btnSaveEnable = true;
                            OnUploadPDFAction(this, Args);
                        }
                        //}
                        break;
                    case 9: // חברות
                            //if (requirementInnerStatus == 5)
                            //{
                        tblAttachPDF.Attributes["style"] = "display:inline";
                        if (OnUploadPDFAction != null)
                        {
                            Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                            Args.btnSaveEnable = true;
                            OnUploadPDFAction(this, Args);
                        }
                        //}
                        break;
                    case 2: // עו"ד
                            //if (new int[] { 99, 2, 91, 3,110 }.Contains(requirementInnerStatus))
                            //{
                            //isPDFAttachmentAllowed = true;
                        tblAttachPDF.Attributes["style"] = "display:inline";
                        if (OnUploadPDFAction != null)
                        {
                            Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                            Args.btnSaveEnable = true;
                            OnUploadPDFAction(this, Args);
                        }
                        //}
                        break;
                    case 3: // ביטוח לאומי
                        if (new int[] { 4, 13, 7 }.Contains(requirementInnerStatus) && long.Parse(ViewState["OrderRowID"].ToString()) > 0)
                        {
                            isPDFAttachmentAllowed = true;
                            tblAttachPDF.Attributes["style"] = "display:inline";
                            if (OnUploadPDFAction != null)
                            {
                                Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                                Args.btnSaveEnable = false;
                                OnUploadPDFAction(this, Args);
                            }
                        }
                        break;
                }
            }
            //if (isPDFAttachmentAllowed )
            //{


            //    tblAttachPDF.Attributes["style"] = "display:inline";
            //    if (OnUploadPDFAction != null)
            //    {
            //        Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
            //        Args.btnSaveEnable = false;
            //        OnUploadPDFAction(this, Args);
            //    }
            //}
            //else
            //    tblAttachPDF.Attributes["style"] = "display:none";



        }
    }
    protected void inpFileType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(inpFileType.SelectedValue) == 4)    // when is birthday letter
        {
            try
            {
                BuildRequestedFilesList((DataTable)ViewState["tblRequestedFileTypes"]);

                ListItem tmpItem = chkRequestedFileType.Items.FindByValue("29");
                if (tmpItem != null)
                {
                    chkRequestedFileType.Items.Remove(tmpItem);
                    chkRequestedFileType.Items.Insert(0, tmpItem);
                    chkRequestedFileType.Items[0].Selected = true;
                    inpRequestedFileTypeText.Text = chkRequestedFileType.SelectedItem.Text;
                }

            }
            catch
            { }
        }

    }
    protected void inpUnit_TextChanged(object sender, EventArgs e)
    {
        CheckUnitString();
    }

    private void SetSugMirpaaMikumFileGroup(string unitCode)
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();
        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
        if (unitCode != null && unitCode != "")
            vClinics.RowFilter = "UnitCode=" + unitCode;

        if (vClinics.Count > 0)
        {
            if (int.Parse(Session["MosadType"].ToString()) == 1)
            {
                inpSugMirpaaMikumFileGroup.SelectedValue = vClinics[0]["SugMirpaaMikumFileGroup"].ToString();
                ViewState["SugMirpaaMikumFileGroup"] = short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue);

                if (short.Parse(ViewState["InnerStatus"].ToString()) == 99 || short.Parse(ViewState["InnerStatus"].ToString()) == 2)
                    SetInnerStatus(short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue));

                //inpAdministrationCode.Text = vClinics[0]["KodMinhelet"].ToString();
                inpUnitMosadName.Text = inpMahozotForExSupplier.Visible ? "" : vClinics[0]["MosadName"].ToString();
                if (!inpMahozotForExSupplier.Visible)
                    ViewState["UnitMosadCode"] = vClinics[0]["Mosad"].ToString();
                inpAdministrationDesc.Text = vClinics[0]["ShemMinhelet"].ToString();
                inpOldSimul.Text = vClinics[0]["OldSimul"].ToString();

                DisplayUnitProperties();
                UnitProperties.Visible = true;
            }
            else
            {
                inpSugMirpaaMikumFileGroup.SelectedValue = "0";
                inpUnitMosadName.Text = "";
                //inpAdministrationCode.Text = "";
                inpAdministrationDesc.Text = "";
                inpOldSimul.Text = "";
                UnitProperties.Visible = false;
            }
        }
    }

    protected void inpSugMirpaaMikumFileGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        ViewState["SugMirpaaMikumFileGroup"] = short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue);

        if (short.Parse(ViewState["InnerStatus"].ToString()) == 99 || short.Parse(ViewState["InnerStatus"].ToString()) == 2)
            SetInnerStatus(short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue));
    }
    public void UpdateTaarif(dsRequirements.RequirementsRow RequirementsRow)
    {
        if (long.Parse(ViewState["RequirementID"].ToString()) > 0)
        {
            // dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
            //dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

            blRequirements objRequirements = new blRequirements();
            RequirementsRow.UpdateUser = Session["UserName"].ToString();
            RequirementsRow.PaymentType = int.Parse(inpTarifim.SelectedValue);



            RequirementsRow.MainTarifCost = decimal.Parse(ViewState["BasicCost"].ToString()); //inpPaymentCost.Text.Trim().Length > 0 ? decimal.Parse(inpPaymentCost.Text) : 0;
            RequirementsRow.PageQty = inpPageQty.Text.Trim().Length > 0 ? int.Parse(inpPageQty.Text) : 0;
            RequirementsRow.UrgenTaarifType = int.Parse(inpUrgency.SelectedValue);
            RequirementsRow.RequirementID = long.Parse(ViewState["RequirementID"].ToString());
            RequirementsRow.isExceptionalTaarif = (bool)ViewState["isExceptionalTaarif"] ? (byte)1 : (byte)0;
            RequirementsRow.PagesCost = decimal.Parse(ViewState["PagesCost"].ToString());

            blRequirements objRequirement = new blRequirements();
            objRequirement.UpdateRequirementTaarif(RequirementsRow);

            //DataSet dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["RequirementID"].ToString()), 0);

            //DataSet dsDPTables = objRequirements.GetRequirementGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), long.Parse(ViewState["RequestID"].ToString()), long.Parse(ViewState["RequirementID"].ToString()));
            //PaymentPanel.SetData(dsResult, dsDPTables, long.Parse(ViewState["RequirementID"].ToString()));
        }
    }

    private void SetInnerStatus(short SugMirpaaMikumFileGroup)
    {
        if (SugMirpaaMikumFileGroup == 0) // && long.Parse(ViewState["RequirementID"].ToString())==0)
        {
            ViewState["InnerStatus"] = "99";
        }
        else
        {
            ViewState["InnerStatus"] = "2";
        }
    }
    protected void inpIsOriginalFile_CheckedChanged(object sender, EventArgs e)
    {
        ViewState["IsOriginalFile"] = inpIsOriginalFile.Checked ? 1 : 0;
    }

    protected void btnChangeTaarif_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        blRequirements objRequirement = new blRequirements();
        inpPaymentCost.Text = grdTaarifs.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        objRequirement.UpdateTaarifCostInRequirement(long.Parse(ViewState["RequirementID"].ToString()), decimal.Parse(inpPaymentCost.Text), Session["UserName"].ToString());
        CheckRequirementExists();

    }
    private void GetTaarifHistory()
    {
        blRequirements objRequiremt = new blRequirements();
        grdTaarifs.DataSource = objRequiremt.GetTaarifCostHistory(long.Parse(ViewState["RequirementID"].ToString())).Tables[0];
        grdTaarifs.DataBind();
        lnkChangeTaarifCost.Visible = grdTaarifs.Rows.Count > 0;//&& inpPageQty.Text.Trim().Length==0;
    }
    private void SetUnitsServiceContext(int FilterCode)
    {
        switch (FilterCode)
        {
            case 1:
                inpClinicAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString();  // for mosad
                break;
            case 2:
                inpClinicAutoCompleteExtender.ContextKey = "0";  // for all mosadot 
                break;
            case 3:
                inpClinicAutoCompleteExtender.ContextKey = "-1";  // for  taasukatit 
                break;
            case 4:
                inpClinicAutoCompleteExtender.ContextKey = "-3";  // for  ex supplier
                break;
            default:
                break;
        }

    }
    protected void btnCheckUnit_Click(object sender, EventArgs e)
    {
        CheckUnitString();
    }

    private void DisplayUnitProperties()
    {

        lblUnitDetails.Text = inpRequesterSimuhin.Text.Length > 0 && !(inpOldSimul.Text.Equals("0")) ? lblRequesterSimuhin.Text + ": " + inpRequesterSimuhin.Text + "<br/>" : "";
        lblUnitDetails.Text += inpUnitMosadName.Text.Length > 0 ? inpUnitMosadName.Text : "";

        if (inpAdministrationDesc.Text.Trim().Length > 0)
        {
            if (inpUnitMosadName.Text.Trim().Length > 0)
            {
                lblUnitDetails.Text += ", ";
            }
            lblUnitDetails.Text += inpAdministrationDesc.Text;
        }
        lblUnitDetails.Text += "<br/>";

        lblUnitDetails.Text += inpOldSimul.Text.Trim().Length > 0 && !(inpOldSimul.Text.Equals("0")) ? lblOldSimul.Text + ": " + inpOldSimul.Text + "<br/>" : "";

        lblUnitDetails.Text += inpDoctorLicenseNo.Text.Trim().Length > 0 && !(inpDoctorLicenseNo.Text.Equals("0")) ? inpDoctorLicenseNo.Text : "";

        if (inpDoctorDetails.Text.Trim().Length > 0)
        {
            if (inpDoctorLicenseNo.Text.Trim().Length > 0 && !(inpDoctorLicenseNo.Text.Equals("0")))
            {
                lblUnitDetails.Text += ", ";
            }
            lblUnitDetails.Text += inpDoctorDetails.Text;
        }
        lblUnitDetails.Text += "<br/>";

        lblUnitDetails.Text += inpProfessionDesc.Text.Trim().Length > 0 ? inpProfessionDesc.Text : "";
    }
    protected void btnServiceExit_Click(object sender, EventArgs e)
    {
        CheckRequirementExists();
        ModalPopupProps.Hide();
    }
    protected void lnkServices_Click(object sender, EventArgs e)
    {
        ModalPopupProps.Show();

    }

    private void GetServiceseForRequiremt()
    {
        if (long.Parse(ViewState["RequirementID"].ToString()) > 0)//&& int.Parse(Session["isLogicalMosad"].ToString()) == 1)     for all mosads 22.03.19
        {
            blRequirements objRequiremt = new blRequirements();
            DataSet dsResult = objRequiremt.GetMorServicesForRequrement(long.Parse(ViewState["RequirementID"].ToString()));
            if (dsResult.Tables[0].Rows.Count > 0)
            {
                lnkServices.Enabled = true;
                lnkServices.Text = decimal.Parse(dsResult.Tables[1].Rows[0]["TotalMorServiceCost"].ToString()).ToString("N2");
                inpTotalCostGrid.Text = lnkServices.Text;
                grdServices.DataSource = dsResult.Tables[0];
                grdServices.DataBind();
                ViewState["isAllServiceChecked"] = 1;
                foreach (GridViewRow myRow in grdServices.Rows)
                {
                    CheckBox chkTmp = (CheckBox)myRow.FindControl("chkisChecked");
                    chkTmp.Checked = grdServices.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("1");
                    if (grdServices.DataKeys[myRow.RowIndex].Values[1].ToString().Equals("0"))
                    {
                        ViewState["isAllServiceChecked"] = 0;
                    }

                }

                CheckBox chkAllChecked = (CheckBox)grdServices.HeaderRow.FindControl("chkisAllChecked");
                chkAllChecked.Checked = int.Parse(ViewState["isAllServiceChecked"].ToString()) == 1;
            }
            else
            {
                lnkServices.Enabled = false;
                lnkServices.Text = "0.00";
            }
        }
        else
        {
            tblServices.Visible = false;
        }

    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        blRequirements objRequirement = new blRequirements();
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        if (tmpCheck.Checked)
        {

            objRequirement.AddMorServicesToRequrement(long.Parse(ViewState["RequirementID"].ToString()), long.Parse(grdServices.DataKeys[tmpRow.RowIndex].Values[2].ToString()), Session["UserName"].ToString());

        }
        else
        {


            objRequirement.RemoveMorServicesFromRequrement(long.Parse(ViewState["RequirementID"].ToString()), int.Parse(grdServices.DataKeys[tmpRow.RowIndex].Values[0].ToString()));

        }


        GetServiceseForRequiremt();
        ModalPopupProps.Show();
    }

    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {

        blRequirements objRequirement = new blRequirements();
        CheckBox tmpCheck = (CheckBox)sender;
        if (tmpCheck.Checked)
        {

            foreach (GridViewRow MyRow in grdServices.Rows)
            {
                objRequirement.AddMorServicesToRequrement(long.Parse(ViewState["RequirementID"].ToString()), long.Parse(grdServices.DataKeys[MyRow.RowIndex].Values[2].ToString()), Session["UserName"].ToString());
            }
        }
        else
        {

            foreach (GridViewRow MyRow in grdServices.Rows)
            {
                objRequirement.RemoveMorServicesFromRequrement(long.Parse(ViewState["RequirementID"].ToString()), int.Parse(grdServices.DataKeys[MyRow.RowIndex].Values[0].ToString()));
            }
        }



        GetServiceseForRequiremt();
        ModalPopupProps.Show();

    }


    protected void chkIsDemografyLetterForServices_CheckedChanged(object sender, EventArgs e)
    {
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "demobutton", "OpenDemoButton();", true);
    }


    public bool isRequestedFileTypesChoosen()
    {
        bool isChoosen = false;
        if (Session["isLogicalMosad"].ToString().Equals("1"))   //  for mor only 
        {
            isChoosen = inpRequestedFileType.SelectedIndex > 0;
        }
        else
        {
            foreach (ListItem item in chkRequestedFileType.Items)
            {
                if (item.Selected)
                {
                    isChoosen = true;
                    break;
                }
            }
        }
        return isChoosen;
    }

    protected void inpMahozotForExSupplier_SelectedIndexChanged(object sender, EventArgs e)
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCasheManage.GetUnits();
        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);
        vMosdot.RowFilter = "Mosad=" + inpMahozotForExSupplier.SelectedValue;
        if (vMosdot.Count > 0)
        {
            inpUnitMosadName.Text = vMosdot[0]["MosadName"].ToString();
            DisplayUnitProperties();
            UnitProperties.Visible = true;
        }
        else
        {
            inpUnitMosadName.Text = "";
            UnitProperties.Visible = false;
        }

    }
    public bool CheckisVasarDelete()
    {

        int CheckCode = 0;
        string VasarErrorMessage = "";
        if (ctrVasarDeletedData.CheckVasarDeleted(ViewState["FullTZNumber"].ToString(), long.Parse(ViewState["RequestID"].ToString()), out CheckCode, out VasarErrorMessage))
        {
            mpeVasarDelete.Show();
            return true;

        }
        else if (CheckCode == 1)  // was deleted
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "vasarError", "alert('" + VasarErrorMessage + "');", true);
            return true;
        }
        else
            return false;
    }
    protected void inpDiskQty_TextChanged(object sender, EventArgs e)
    {
        ViewState["BasicCost"] = 0.0;
        CalulateTarif();
    }
    private void SetPageDiskControls(bool DiskVisible)
    {
        lblDiskQty.Visible = DiskVisible;
        inpDiskQty.Visible = DiskVisible;
        lblPageQty.Visible = !DiskVisible;
        inpPageQty.Visible = !DiskVisible;
        if (!DiskVisible)
            inpDiskQty.Text = "";
        else
        {
            inpPageQty.Text = "";
            inpDiskQty.Text = inpDiskQty.Text.Length == 0 || inpDiskQty.Text.Equals("0") ? "1" : inpDiskQty.Text;
        }
    }

    protected void inpFileFromDate_TextChanged(object sender, EventArgs e)
    {
        DateTime FromDate, RequestSignDate;
        DateTime.TryParse(ViewState["RequestSignDate"].ToString(), out RequestSignDate);

        if ((ViewState["RequesterGroup"].ToString().Equals("1") || ViewState["RequesterGroup"].ToString().Equals("20")) && GeneralFunctions.isTaarifTypeExistsForDate(RequestSignDate, 51022))  //private  requester or other for private   ViewState["ZakautCodeTaarif"].ToString().Equals("1") &&
        {
            DataTable tblSystemTypes = (DataTable)ViewState["tblSystemTypes"];
            DataRow[] rowSystem = tblSystemTypes.Select("SystemCode=" + inpSystemType.SelectedValue);
            int isComputerized = 0;
            if (rowSystem.Length > 0)
                int.TryParse(rowSystem[0]["isComputerized"].ToString(), out isComputerized);
            if ((inpTarifim.Items.FindByValue("51005").Selected || inpTarifim.Items.FindByValue("51022").Selected) && isComputerized == 1) // regular taarif  or  low price taarif
            {

                DateTime.TryParse(inpFileFromDate.Text, out FromDate);
                if (FromDate > DateTime.MinValue)
                {
                    blSysTablesGeneral objGlob = new blSysTablesGeneral();
                    DataTable tblGlobParam = objGlob.GetParamProps("YearsForDataForLowTarif").Tables[0];
                    int YearBeforeForData = 0;
                    if (tblGlobParam.Rows.Count > 0)
                        YearBeforeForData = int.Parse(tblGlobParam.Rows[0]["ParamValue"].ToString());

                    if (RequestSignDate.AddYears(-YearBeforeForData) <= FromDate)
                    {
                        int CurrentTaarifIndex = inpTarifim.SelectedIndex;

                        try
                        {
                            inpTarifim.SelectedIndex = -1;
                            inpTarifim.Items.FindByValue("51022").Selected = true;
                            ViewState["BasicCost"] = 0.0;
                            SetUrgenMekademToTarif();
                            CalulateTarif();

                        }
                        catch
                        {
                            inpTarifim.SelectedIndex = CurrentTaarifIndex;

                        }
                        lblMessage.Text = "טווח תאריכים הוא עד " + YearBeforeForData + " שנים. יש לבחור תעריף מוזל";
                        ViewMessage();
                    }
                    else
                    {
                        int CurrentTaarifIndex = inpTarifim.SelectedIndex;

                        try
                        {
                            inpTarifim.SelectedIndex = -1;
                            inpTarifim.Items.FindByValue("51005").Selected = true;
                            ViewState["BasicCost"] = 0.0;
                            SetUrgenMekademToTarif();
                            CalulateTarif();

                        }
                        catch
                        {
                            inpTarifim.SelectedIndex = CurrentTaarifIndex;

                        }
                        inpFileToDate.Text = RequestSignDate.AddYears(-YearBeforeForData).ToString("dd/MM/yyyy");
                        lblMessage.Text = "טווח תאריכים הוא מעל " + YearBeforeForData + " שנים. יש ליצור דרישה זו עד לתאריך " + RequestSignDate.AddYears(-YearBeforeForData).ToString("dd/MM/yyyy") + " ודרישה שניה על התקופה האחרונה";
                        ViewMessage();
                    }
                }

            }
        }
    }



    private bool PDFFileValidate()
    {

        lblMessage.Text = "";
        if (uldAttachment.PostedFile == null)
        {
            lblMessage.Text = "אנא בחר/י קובץ לצירוף";
        }
        else if (uldAttachment.PostedFile.FileName.IndexOf(".pdf") < 0)
        {
            lblMessage.Text = "נא לבחור קובץ PDF בלבד";
        }
        if (lblMessage.Text.Length > 0)
        {
            divMessage.Visible = true;
            return false;
        }

        return true;
    }


    private string FileUploadByRequestedGroup(out string ErrorMessage,int RequestedGroup,string FileNameByRequestedGroup)
    {

        string FileName = "";
        ErrorMessage = "";
        CacheManage objCasheManage = new CacheManage();

        if (HttpContext.Current.Cache["global"] == null)
            objCasheManage.GetGlobalParams();
        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);


        switch (RequestedGroup)
        {
            case 4://ממשלה
                vGlobals.RowFilter = "ParamCode='PDFGovFilesMainPath'";
                break;
            case 5://משפט
                vGlobals.RowFilter = "ParamCode='PDFCourtFilesMainPath'";
                break;
            case 9://חברות
                vGlobals.RowFilter = "ParamCode='PDFCompanyFilesMainPath'";
                break;
            case 2://עורכי דין 
                vGlobals.RowFilter = "ParamCode='PDFLawyersFilesMainPath '";
                break;
            case 1://מטופל עבור עצמו 
                vGlobals.RowFilter = "ParamCode='PDFPatientForHimSelfFilesMainPath '";
                break;
            case 20://אחר עבור מטופל
                vGlobals.RowFilter = "ParamCode='PDFOtherForPatientFilesMainPath '";
                break;

            case 10://און ליין
                vGlobals.RowFilter = "ParamCode='PDFOtherForOnline '";
                break;

            case 22://המוסד עצמו/גורם פנימי
                vGlobals.RowFilter = "ParamCode='PDFOtherForInstitutionFactor '";
                break;

            case 7://משטרה
                vGlobals.RowFilter = "ParamCode='PDFOtherForPolice '";
                break;
        }


        if (vGlobals.Count > 0)
        {


            string yearMonthFolder = DateTime.Now.ToString("yyyyMM");

            // Get current year, month, and day as "yyyyMMdd" format and add "-1" suffix
            string yearMonthDayFolder = DateTime.Now.ToString("yyyyMMdd") + "-1";

            // Construct the directory path with year/month structure
            string DirPath = vGlobals[0]["ParamValue"].ToString() +"\\"+yearMonthFolder + "\\" + yearMonthDayFolder;
            
            // Check if the directory exists, if not, create it
            if (!Directory.Exists(DirPath))
            {
                Directory.CreateDirectory(DirPath);
            }


            FileName = DirPath + "\\" + FileNameByRequestedGroup;
            try
            {
                uldAttachment.SaveAs(FileName);


            }
            catch (Exception ex)
            {
                FileName = "";
                SendMail objMail = new SendMail();
                ErrorMessage = objMail.SendErrorMail(ex, "AddPDFToRequirementError");
            }
        }

        return FileName;
    }


    private string FileUpload(out string ErrorMessage)
    {

        string FileName = "";
        ErrorMessage = "";
        CacheManage objCasheManage = new CacheManage();

        if (HttpContext.Current.Cache["global"] == null)
            objCasheManage.GetGlobalParams();
        DataView vGlobals = new DataView((DataTable)HttpContext.Current.Cache["global"]);
        vGlobals.RowFilter = "ParamCode='PDFForBLSourceDirPath'";
        if (vGlobals.Count > 0)
        {

            string DirPath = vGlobals[0]["ParamValue"].ToString() + "OrderRow" + ViewState["OrderRowID"].ToString();
            if (!Directory.Exists(DirPath))
                Directory.CreateDirectory(DirPath);

            FileName = DirPath + "\\" + "MEDDOC_" + ViewState["FullTZNumber"].ToString() + "_" + ViewState["RequirementID"].ToString() +
                            "_" + ViewState["GeneralMosad"].ToString() + DateTime.Now.ToString("yyyy-MM-dd_HH.mm.ss.fff") + ".pdf";
            try
            {
                uldAttachment.SaveAs(FileName);


            }
            catch (Exception ex)
            {
                FileName = "";
                SendMail objMail = new SendMail();
                ErrorMessage = objMail.SendErrorMail(ex, "AddPDFToRequirementError");
            }
        }

        return FileName;
    }
    void InsertIntoTbl_PDFlist(int pdfStatus)
    {
        // Sample pseudo-code for database insertion
        // Replace with your actual database interaction code
        //string query = "INSERT INTO Tbl_PDFlist (PDFStatus) VALUES (@PDFStatus)";
        //using (SqlConnection conn = new SqlConnection("your_connection_string"))
        //{
        //    SqlCommand cmd = new SqlCommand(query, conn);
        //    cmd.Parameters.AddWithValue("@PDFStatus", pdfStatus);
        //    conn_$);
        //    cmd.ExecuteNonQuery();
        //}
    }
    public static string GenerateFileName(long requestId, int kodMahoz, long fullTzNumber, string kodMirpaa)
    {
        // Get the current year
        int currentYear = DateTime.Now.Year;

        // Get the last digit of FullTZNumber as the check digit
        int sifratBikoret = (int)(fullTzNumber % 10);

        // Get the current date and time formatted as required
        string fileUploadedTime = DateTime.Now.ToString("yyyyMMddHHmmss");

        // Constant system code
        string systemCode = "430";

        // Construct the file name
        string fileName = string.Concat(
            requestId, "-",
            currentYear, "-",
            kodMahoz.ToString("D6"), "-",
            fullTzNumber.ToString("D8"), "-",
            sifratBikoret, "-",
            fileUploadedTime, "-",
            kodMirpaa.PadLeft(5, '0'), "-",
            systemCode, ".pdf"
        );

        return fileName;
    }



    private void ProcessPDFUpload(long RequirementID, string FileName,int PDFStatusGeneric,long inputPDFRowID,string ErrorMessageByRequestedGroup)
    {
        blPDFFiles objblPDF = new blPDFFiles();


        if (ErrorMessageByRequestedGroup.Length == 0 && FileName.Length > 0)
        {
            long PDFRowID = inputPDFRowID;
            int PDFStatus = PDFStatusGeneric;

            if (PDFStatus != 11)
            {
                // Attempt to send PDF file to OT
                try
                {
                    OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
                    objOT.RunOTProcess(PDFRowID, "Tbl_PDFlist");
                }
                catch (Exception ex)
                {
                    SendMail objMail = new SendMail();
                    ErrorMessageByRequestedGroup = objMail.SendErrorMail(ex, "AddPDFToRequirementError");
                }
            }

            // Additional logic if OT run was successful
            if(ErrorMessageByRequestedGroup.Length == 0)
            {
                blRequirements objRequirements = new blRequirements();
                dsRequirements.RequirementsRow RequirementsRow = new dsRequirements.RequirementsDataTable().NewRequirementsRow();

                RequirementsRow.UpdateUser = Session["UserName"].ToString();
                RequirementsRow.CreateUser = Session["UserName"].ToString();
                RequirementsRow.RequirementID = RequirementID;

                CacheManage objCacheManage = new CacheManage();
                if (HttpContext.Current.Cache["units"] == null)
                    objCacheManage.GetUnits();

                DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
                vClinics.RowFilter = "UnitCode=" + RequirementsRow.UnitCode;
                if (vClinics.Count > 0)
                {
                    RequirementsRow.MosadCode = int.Parse(vClinics[0]["Mosad"].ToString());
                }

                //objRequirements.UpdateRequirement(RequirementsRow); //eyal rmarked 12/11/2024
                objblPDF.UpdatePDFRowStatus(PDFRowID, PDFStatus, RequirementID);

                //if (RequirementsRow.InnerStatus == 13)  // closed without payment
                //{
                //    RequirementsRow.InnerStatus = 100;
                //    RequirementsRow.UpdateUser = "AutoUpdate";
                //    objRequirements.UpdateRequirement(RequirementsRow);
                //}

                //RefreshData();

                Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs
                {
                    btnSaveEnable = true
                };
                OnUploadPDFAction(this, Args);
            }
            else
            {
                // Delete PDF row on error
                if (PDFRowID > 0)
                    objblPDF.DeletePDFFileManual(PDFRowID);

                lblMessage.Text = ErrorMessageByRequestedGroup;
                divMessage.Visible = true;
            }
        }
        else
        {
            lblMessage.Text = ErrorMessageByRequestedGroup;
            divMessage.Visible = true;
        }
    }



    protected void btnAddAttachment_Click(object sender, ImageClickEventArgs e)
    {

        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

        string Message = CheckFieldsOnPanel((DataRow)RequirementsRow);
        if (Message.Trim().Length > 0)  //error
        {
            divMessage.Visible = true;
        }
        else if (PDFFileValidate())
        {
            //new logic eyal 
            blPDFFiles objblPDF = new blPDFFiles();
            int InnerStatus = objblPDF.GetInnerStatusByREquirmentid(long.Parse(ViewState["RequirementID"].ToString()));
            int requestergroup = int.Parse(ViewState["RequesterGroup"].ToString());
            int UserMosad = int.Parse(Session["UserMosad"].ToString());
            long FullTZNumber = long.Parse(ViewState["FullTZNumber"].ToString());
            long RequestID = long.Parse(ViewState["RequestID"].ToString());
            long RequirementID = long.Parse(ViewState["RequirementID"].ToString());
            int currentyear = DateTime.Now.Year;
            int kodmahoz = Session["KodMahoz"] != null ? Convert.ToInt32(Session["KodMahoz"]) : 0;
            long PDFRowIDGeneric = 0;
            byte PDFStatusGeneric = 0;

            string  KodMirpaa = inpUnitCode.Text;

            string FileNameByRequestedGroup = GenerateFileName(RequestID, kodmahoz, FullTZNumber, KodMirpaa);
            string FileNameFullPathByRequestedGroup = "";
            string fileNameForDB = SeperateBasePrefixForDB(FileNameByRequestedGroup);

            // Logic for different requestergroup using switch case
            string ErrorMessageByRequestedGroup = "";
            switch (requestergroup)
            {
                case 4://ממשלה
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 6;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        //string fileNameForDB = SeperateBasePrefixForDB(FileNameByRequestedGroup);
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);
                    }

                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);

                    break;
                case 5://משפט
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 7;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;
                case 7://משטרה
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 10;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;
                case 22://המוסד עצמו/גורם פנימי
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 14;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);
                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;
                case 9://חברות
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 5)
                    {
                        PDFStatusGeneric = 8;

                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);



                    }
                    else
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;

                case 2://עורכי דין
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 2 || InnerStatus == 99 || InnerStatus == 91 || InnerStatus == 3 || InnerStatus == 110 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8)
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 9;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;
                case 10://אונליין
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 2 || InnerStatus == 99 || InnerStatus == 91 || InnerStatus == 3 || InnerStatus == 110 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8 || InnerStatus == 110)
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 12;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;

                case 1://מטופל עבור עצמו
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 99 || InnerStatus == 110 || InnerStatus == 3 || InnerStatus == 91 || InnerStatus == 2 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8)
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 1;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;


                case 20://אחר עבור מטופל
                    FileNameFullPathByRequestedGroup = FileUploadByRequestedGroup(out ErrorMessageByRequestedGroup, requestergroup, FileNameByRequestedGroup);
                    if (InnerStatus == 99 || InnerStatus == 110 || InnerStatus == 3 || InnerStatus == 91 || InnerStatus == 2 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8)
                    {
                        PDFStatusGeneric = 105;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    else if (InnerStatus == 109)
                    {
                        PDFStatusGeneric = 1;
                        PDFRowIDGeneric = objblPDF.AttachPDFFileManualBySource(InnerStatus, requestergroup, UserMosad, FullTZNumber, RequestID, RequirementID, fileNameForDB, PDFStatusGeneric, kodmahoz);


                    }
                    ProcessPDFUpload(long.Parse(ViewState["RequirementID"].ToString()), FileNameFullPathByRequestedGroup, PDFStatusGeneric, PDFRowIDGeneric, ErrorMessageByRequestedGroup);
                    break;

                case 3://ביטוח לאומי



                    string ErrorMessage = "";
                    string FileName = FileUpload(out ErrorMessage);

                    if (ErrorMessage.Length == 0 && FileName.Length > 0)
                    {

                        long PDFRowID = objblPDF.AttachPDFFileManual(long.Parse(ViewState["RequirementID"].ToString()), FileName);
                        //ViewState["InnerStatus"]
                        int PDFStatus = 5;   // butuah leumi default value 

                        if (PDFStatus != 11)
                        {
                            // send pdf file to OT 
                            try
                            {
                                OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
                                objOT.RunOTProcess(PDFRowID, "Tbl_PDFlist");
                            }
                            catch (Exception ex)
                            {

                                SendMail objMail = new SendMail();
                                ErrorMessage = objMail.SendErrorMail(ex, "AddPDFToRequirementError");
                            }


                        }
                        // add to OT run successfully 
                        if (ErrorMessage.Length == 0)
                        {
                            blRequirements objRequirements = new blRequirements();
                            RequirementsRow.UpdateUser = Session["UserName"].ToString();
                            RequirementsRow.CreateUser = Session["UserName"].ToString();
                            RequirementsRow.Date4PaymentLetter = DateTime.MinValue;

                            RequirementsRow.DoctorLicenseNumber = 0;
                            RequirementsRow.isAutoLetterDevelope = 0;
                            RequirementsRow.RequirementID = long.Parse(ViewState["RequirementID"].ToString());

                            CacheManage objCasheManage = new CacheManage();
                            if (HttpContext.Current.Cache["units"] == null)
                                objCasheManage.GetUnits();
                            DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
                            vClinics.RowFilter = "UnitCode=" + RequirementsRow.UnitCode;
                            if (vClinics.Count > 0)
                            {
                                RequirementsRow.MosadCode = int.Parse(vClinics[0]["Mosad"].ToString());
                            }


                            objRequirements.UpdateRequirement(RequirementsRow);
                            blPDFFiles objblPDFFiles = new blPDFFiles();

                            objblPDFFiles.UpdatePDFRowStatus(PDFRowID, PDFStatus, RequirementsRow.RequirementID);
                            if (RequirementsRow.InnerStatus == 13)  // closed without payment 
                            {
                                RequirementsRow.InnerStatus = 100;//
                                RequirementsRow.UpdateUser = "AutoUpdate";
                                objRequirements.UpdateRequirement(RequirementsRow);
                            }

                            RefreshData();
                            //if (OnUploadPDFButton != null)
                            //    OnUploadPDFButton(this, e);
                            Utils.PDFUploadEventArgs Args = new Utils.PDFUploadEventArgs();
                            Args.btnSaveEnable = true;
                            OnUploadPDFAction(this, Args);
                        }
                        else
                        {
                            // delete row from PDF list for manual attached file when error was accured 
                            if (PDFRowID > 0)
                                objblPDF.DeletePDFFileManual(PDFRowID);
                            lblMessage.Text = ErrorMessage;
                            divMessage.Visible = true;
                        }
                    }
                    else
                    {
                        lblMessage.Text = ErrorMessage;// "הראה תקלה בצירוף מסמך .אנא נסה שוב";
                        divMessage.Visible = true;
                    }

                    break;
            }
        }
    }

    private string SeperateBasePrefixForDB(string fileName)
    {
        if(string.IsNullOrEmpty(fileName)) throw new Exception();

        string yearMonthFolder = DateTime.Now.ToString("yyyyMM");

        // Get current year, month, and day as "yyyyMMdd" format and add "-1" suffix
        string yearMonthDayFolder = DateTime.Now.ToString("yyyyMMdd") + "-1";

        // Construct the directory path with year/month structure
        string fileNameForPDFList =  yearMonthFolder + "\\" + yearMonthDayFolder + "\\" + fileName;
        return fileNameForPDFList;

    }

    public int GetCurrentPrintType()
    {
        return int.Parse(inpPrintOptions.SelectedValue);

    }


    protected void setPdfInfo(string requirementId)
    {
        blPDFFiles bl = new blPDFFiles();
        DataSet dsResult = bl.GetPDFForRequirement(requirementId);

        string otGuid = "", pageCount = "-1",pdfRowId="";

        // בדיקה שיש נתונים
        if (dsResult != null &&
            dsResult.Tables.Count > 0 &&
            dsResult.Tables[0].Rows.Count > 0)
        {
            DataRow row = dsResult.Tables[0].Rows[0];
            
            if (row["OT_GUID"] != DBNull.Value)
            {
                otGuid = row["OT_GUID"].ToString();
            }
            if (row["PageCount"] != DBNull.Value)
            {
                pageCount = row["PageCount"].ToString();
            }
            pdfRowId=row["RowID"].ToString();
        }

        bool hasGuid = !string.IsNullOrWhiteSpace(otGuid) && otGuid != "0";

        lnkAttachments.Visible = hasGuid;
        btnCancelAttach.Visible = hasGuid;
        lblNoAttachments.Visible = !hasGuid;

        if (hasGuid)
        {
            ViewState["OT_GUID"] = otGuid;
            ViewState["PdfRowID"] = pdfRowId;
            
            if (pageCount == "-1")
            {
                pageCount = "לא ידוע";
            }
            lblPageCount.Text = pageCount;
            lnkAttachments.OnClientClick = "showAttachments('" + otGuid + "'); return false;";
        }
        else
        {
            if (pageCount == "-1")
            {
                rowForPageCount.Visible = false;
            }
        }
    }
    #region cancelAssgnmnt    
    protected void cancelPdfAssignment(object sender, EventArgs e)
    {

        try
        {
            insertLog("start cancelPdfAssignment");

            string pdfRowID = ViewState["PdfRowID"].ToString();
            string otGuid = ViewState["OT_GUID"].ToString();

            insertLog("Controls_RequirementInfo.cancelPdfAssignment, OT_GUID:" + otGuid);

            MenualRollbackAssgnmntParams payload = new MenualRollbackAssgnmntParams()
            {
                PdfRowId = pdfRowID,
                UserName = Session["UserName"].ToString(),
                Token = GetHandshakeToken()
            };

            bool result = SendCancelPdfAssignment(payload);

            if (result)
            {
                hideAttachmentControls();

                RefreshRequirementsGrid();

                if (OnPdfAssignmentCanceled != null)
                    OnPdfAssignmentCanceled(this, EventArgs.Empty);

            }
            else
            {
                // אפשר להוסיף הודעה למשתמש
            }
        }
        catch (Exception ex)
        {
            insertErrLog(ex, "cancelPdfAssignment");
        }
        finally
        {
            // ✅ תמיד נסגר — לא משנה מה קרה
            hideLoder();
        }

    }

    private void hideAttachmentControls()
    {
        lnkAttachments.Visible = false;//לינק הצג
        btnCancelAttach.Visible = false;//כפתור בטל שיוך
        lblNoAttachments.Visible = true;// אין צרופות
        lblForPageCount.Visible = false;// תווית למס' צרופות
        lblPageCount.Visible = false;   // מס' צרופות
    }

    private void RefreshRequirementsGrid()
    {
        ScriptManager.RegisterStartupScript(
            this,
            GetType(),
            "refreshRequirements",
            "RefreshRequest();",
            true
        );
    }

    private void hideLoder()
    {
        ScriptManager.RegisterStartupScript(
           this,
           GetType(),
            Guid.NewGuid().ToString(),
           "hideGlobalLoading();",
           true);
    }

    private bool SendCancelPdfAssignment(MenualRollbackAssgnmntParams payload)
    {
        IPdfAutoAttachConfig config = new PdfAutoAttachWebConfigReader();
        string apiUrl = config.GetCancelPdfAssignmentApi();
        checkAssignServer(apiUrl);
        long longPdfRowId = long.Parse(payload.PdfRowId);

        string json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);

        insertLog("SendCancelPdfAssignment, json: " + json);

        var http = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(apiUrl);
        http.Method = "POST";
        http.ContentType = "application/json";
        insertLog("SendCancelPdfAssignment, before try", longPdfRowId);
        insertLog("SendCancelPdfAssignment, apiUrl: " + apiUrl);
        try
        {
            using (var writer = new StreamWriter(http.GetRequestStream()))
            {
                writer.Write(json);
            }
            var response = (System.Net.HttpWebResponse)http.GetResponse();
            string serverResponse = "";
            insertLog("SendCancelPdfAssignment, before second using", longPdfRowId);
            using (var reader = new StreamReader(response.GetResponseStream()))
            {
                serverResponse = reader.ReadToEnd();
            }
        }
        catch (WebException ex)
        {
            insertLog("SendCancelPdfAssignment, in WebException catch", longPdfRowId);
            insertErrLog(ex, "SendCancelPdfAssignment(WebException)");
            return webExSendCancelAssignmentReq(ex);
        }
        catch (Exception ex)
        {
            insertLog("SendCancelPdfAssignment, in second catch", longPdfRowId);                        
            ReturnMsgToClient("הייתה בעיה בביטול השיוך, אנא נסה שוב");            
            insertErrLog(ex, "SendCancelPdfAssignment");
            return false;
        }
        return true;
    }

    private void ReturnMsgToClient(string message)
    {
        lblMessage.Text = message;
        ViewMessage();
    }


    private bool webExSendCancelAssignmentReq(WebException ex)
    {
        string errMsg = "";
        if (ex.Response != null)
        {
            string errorText = "";
            using (var errorResponse = (HttpWebResponse)ex.Response)
            using (var reader = new StreamReader(errorResponse.GetResponseStream()))
            {
                errorText = reader.ReadToEnd();
            }

            try
            {
                JObject j = JObject.Parse(errorText);

                if (j["message"] != null)
                    errMsg = j["message"].ToString();
                else
                {
                    errMsg = "";  // fallback
                }

            }
            catch
            {
                errMsg = ""; // במקרה שזה לא JSON בכלל
            }
            insertLog(errMsg);            
            ReturnMsgToClient(!string.IsNullOrEmpty(errMsg) ? errMsg : "הייתה בעיה בביטול השיוך, אנא נסה שוב");            
            return false;
        }
        else
        {           
            ReturnMsgToClient(!string.IsNullOrEmpty(errMsg) ? errMsg : "הייתה בעיה בביטול השיוך, אנא פנה למנהל המערכת");          
            return false;
        }
    }

    private string GetHandshakeToken()
    {
        var settings = new HandShakeSettings();
        insertLog("after HandShakeSettings");
        var service = new HandshakeService(settings);
        insertLog("after HandshakeService");
        return service.GetToken();
    }

    #region log
    private void insertLog(string msg, long ClientId = 0, string response=null)
    {
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = string.Format("MachineName: {0}", System.Environment.MachineName);//"";
        loggerMessage.ServiceUrl = ConfigurationManager.AppSettings["site"];
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(1).GetMethod().Name;

        loggerMessage.TZNumber = ClientId;
        int mosadRequest = 0;
        Int32.TryParse(Session["UserMosad"].ToString(), out mosadRequest);
        loggerMessage.MosadCode = mosadRequest;
        loggerMessage.CurrentUser = Session["UserDomain"].ToString() + @"/" + Session["UserName"].ToString();
        loggerMessage.IP = Session["ClientIP"].ToString();//Request.UserHostAddress;
        loggerMessage.Request = msg;
        loggerMessage.Response = response;
        int logId = new LogUtilityClass().InsertLog(loggerMessage);
    }

    private void insertErrLog(Exception ex, string funcName)
    {
        LogUtilityClass log = new LogUtilityClass();
        log.InsertErrorLog(new ErrorsMessage
        {
            Message = "Failed during " + funcName,
            TechnicalMessage = ex.Message,
            StackTrace = ex.StackTrace
        }, ex, "15");

    }
    #endregion log

    #region checkServer
    private string convertToCheckServerUrl(string originalUrl)
    {
        // פירוק הכתובת לאובייקט Uri
        var uri = new Uri(originalUrl);

        // פיצול הנתיב לשלבים
        // לדוגמה: /RequirementPdf/AssignPdfToRequirement
        var segments = uri.AbsolutePath.Trim('/').Split('/');

        // מחליפים רק את שם הפעולה (האיבר האחרון)
        segments[segments.Length - 1] = "CheckServer";

        // בניית נתיב חדש
        string newPath = "/" + string.Join("/", segments);

        // בניית URL מלא חדש
        string newUrl = uri.Scheme + "://" + uri.Host + ":" + uri.Port + newPath;

        return newUrl;
    }

    private void checkAssignServer(string apiUrl)
    {
        // המרה ל-CheckServer
        apiUrl = convertToCheckServerUrl(apiUrl);

        var http = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(apiUrl);
        http.Method = "GET";
        http.ContentType = "application/json";

        try
        {
            insertLog("checkAssignServer, start try");
            using (var response = (System.Net.HttpWebResponse)http.GetResponse())
            {
                insertLog("checkAssignServer, response: " + response);
                using (var reader = new StreamReader(response.GetResponseStream()))
                {
                    string serverResponse = reader.ReadToEnd();

                    insertLog("Server Response: " + serverResponse);
                }
            }
        }
        catch (WebException ex)
        {
            // במקרה של שגיאה (404/500/timeout וכו')
            using (var errorResponse = (HttpWebResponse)ex.Response)
            {
                if (errorResponse != null)
                {
                    using (var reader = new StreamReader(errorResponse.GetResponseStream()))
                    {
                        string errorText = reader.ReadToEnd();
                        insertLog("Server Error: " + errorText);
                    }
                }
            }
        }
    }
    #endregion checkServer

#endregion cancelAssngmnt
}

