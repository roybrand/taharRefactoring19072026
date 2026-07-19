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

public partial class Controls_RequirementFatherInfo : System.Web.UI.UserControl
{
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
    private int _isInternal;
    public int isInternal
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
        divYesNoDeleteSub.Attributes["style"] = "position:absolute;width:400px;height:100px;display:none; top:100px;left:300px;";
        this.PatientFileLocation.OnbtnYesSaveClick += new EventHandler(btnYesSave_Click);
        if (!IsPostBack)
            FormInit();
        //else
        //    SetScriptsOnPage();
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
       
    }
    public void FormInit()
    {
        ViewState["isExceptionalTaarif"] = false;
        ViewState["GeneralMosadMF"] = Session["UserMosadForDemo"].ToString();
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["RequestID"] = _RequestID;
        ViewState["RequestSignDate"] = _RequestSignDate;
        ViewState["RequirementID"] = _RequirementID;
        ViewState["AddTarifTotal"] = "0";
        ViewState["isInternal"] = _isInternal;
        ViewState["UrgentTarif"] = 1;
        ViewState["DoctorLicense"] = 0;
        ViewState["CurrentSonIndex"] = 0;
        //ViewState["AdministrationCode"] = 0;
        //ViewState["IsOriginalFile"] = 0; //_isOriginalFile;
        ViewState["DeleteReason"] = 0;
        ViewState["VasarDeleted"] = 0;
        ViewState["FullTZNumber"] = 0;
        ViewState["InnerStatus"] = 99;
        inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();
        //inpTotalToPay.Text = "0.00";
        inpPaymentCost.Text = "0.00";
        Accordion.TabIndex = 1;
        CheckRequirementExists();

    }

    private void CheckRequirementExists()
    {
        if (long.Parse(ViewState["RequirementID"].ToString()) > 0) //exists requirement
        {
            SetDataOnPage(true);
            GetInnerStatuses();
            GetLettersHistory();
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
            
            CalulateTarif();
            GetServiceseForRequiremt();
        }
        else // new requirement
        {
            SetDataOnPage(false);
            inpLetterHistory.Visible = false;
            divPayments.Attributes["style"] = "display:none";
            divNewRequirement.Attributes["style"] = "display:inline";
            ViewState["FirstInnerStatus"] = 99;
           // SetDefaultValues();
        }
        //GetTarifs();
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
        BindDataUtils.BuildComboBoxWithOption(objRequirements.GetInnerStatusesForRequirementSons(0, "ב").Tables[0], inpSubInnerStatus1, "ToInnerStatus", "ToStatusDesc", "ToStatusDesc", "", "בחר מצב");
        if (isRowExist)
        {
            dsResult = objRequirements.GetRequirementGeneralProperites(long.Parse(ViewState["RequirementID"].ToString()), 0);
            ViewState["RequestID"] = dsResult.Tables[0].Rows[0]["RequestID"].ToString();
            ViewState["ZakautCodeTaarif"] = dsResult.Tables[0].Rows[0]["ManualZakautCode"].ToString();
            ViewState["PrevPageQty"] = dsResult.Tables[0].Rows[0]["PageQty"].ToString();
            ViewState["isExceptionalTaarif"] = int.Parse(dsResult.Tables[0].Rows[0]["isExceptionalTaarif"].ToString()) == 1 ? true : false;
            ViewState["PagesCost"] = dsResult.Tables[0].Rows[0]["PagesCost"].ToString();
            ViewState["RequestStatus"] = dsResult.Tables[0].Rows[0]["RequestStatus"].ToString();
            //ViewState["AdministrationCode"] = int.Parse(dsResult.Tables[0].Rows[0]["KodMinhelet"].ToString()) == null ? 0 : int.Parse(dsResult.Tables[0].Rows[0]["KodMinhelet"].ToString());
            //ViewState["IsOriginalFile"] = byte.Parse(dsResult.Tables[0].Rows[0]["IsOriginalFile"].ToString()) == null ? 0 : short.Parse(dsResult.Tables[0].Rows[0]["IsOriginalFile"].ToString());
            ViewState["DeleteReasonCode"] = short.Parse(dsResult.Tables[0].Rows[0]["DeleteReasonCode"].ToString()) == null ? 0 : short.Parse(dsResult.Tables[0].Rows[0]["DeleteReasonCode"].ToString());

            ViewState["VasarDeleted"] = dsResult.Tables[0].Rows[0]["isVasarDeleted"].ToString();
            ViewState["FullTZNumber"] = dsResult.Tables[0].Rows[0]["FullTZNumber"].ToString().Replace("/", "");
        }
        else
        {
            dsResult = objRequirements.GetRequirementGeneralProperites(0, long.Parse(ViewState["RequestID"].ToString()));
            ViewState["ZakautCodeTaarif"] = dsResult.Tables[0].Rows[0]["ManualZakautCode"].ToString();
            //ViewState["AdministrationCode"] = "0";
            //ViewState["IsOriginalFile"] = "0";
            ViewState["DeleteReason"] = "0";
        }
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
        PageBuilding.BindCombosAndListsToPage(pnlRequirementData, dsDPTables);
        PageBuilding.SetFieldsDataOnPage(pnlRequirementData, "RequirementFatherInfo", isRowExist, true, isRowExist == true ? dsResult.Tables[0].Rows[0] : null);
        if (!isRowExist)
            inpContactPerson.Text = dsResult.Tables[0].Rows[0]["PDFContactPerson"].ToString();
    
        long RequirementID = 0;
        if (isRowExist)
        {
            RequirementID = long.Parse(ViewState["RequirementID"].ToString());
            GetSonRequirements();
            PatientFileLocation.SetParams(long.Parse(ViewState["RequestID"].ToString()), long.Parse(ViewState["RequirementID"].ToString()), int.Parse(inpFileType.SelectedValue));

            inpDeleteReasonDesc.Text = dsResult.Tables[0].Rows[0]["DeleteReasonDesc"].ToString();
            lblDeleteReasonDesc.Visible = inpDeleteReasonDesc.Text.Trim().Length > 0 ? true : false; //short.Parse(lblRequirementStatus.Text) == 5 ? true : false;
            inpDeleteReasonDesc.Visible = inpDeleteReasonDesc.Text.Trim().Length > 0 ? true : false; //short.Parse(inpRequirementStatus.Text) == 5 ? true : false;
        }
        PaymentPanel.SetData(dsResult, dsDPTables, RequirementID);

        ViewState["CurrentFileType"] = inpFileType.SelectedValue;
        SetFieldsVisibility(isRowExist);
        
        //  if (ViewState["isInternal"] != null) SetINternalRequirement();
        GetFileTypeBySystemType(false);
        if (inpDaysQtyToReceive.Text.Equals("0"))
            inpDaysQtyToReceive.Text = "";

        //if (inpMerukazOrderNumber.Text.Equals("0"))
        //    inpMerukazOrderNumber.Text = "";

        if (inpPageQty.Text.Equals("0"))
            inpPageQty.Text = "";

        inpInnerStatus.ToolTip = inpInnerStatus.Text;
        inpInnerStatus.Text = inpInnerStatus.Text.Length > 21 ? inpInnerStatus.Text.Substring(0, 20) + "..." : inpInnerStatus.Text;
        if (!isRowExist)
        {
            SetRecieveDaysTimes();
            CheckTarifForRequesterGroup();
        }

        //if (inpMerukazOrderNumber.Text.Length > 0)
        //{
        //    inpMerukazOrderNumber.Visible = false;
        //    lnkViewMerukazLetter.Visible = true;
        //    lnkViewMerukazLetter.NavigateUrl = "javascript:OpenLetterMerukazimFromHistory(" + inpMerukazOrderNumber.Text + ",1)";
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
        inpSystemType.Enabled = false;
        //if (isRowExist)
        //{
        //    lblaccGeneralInfo.Text = "פרטי דרישה מס' " + ViewState["RequirementID"].ToString();
        //}

    }
    private void GetSonRequirements()
    {
        blRequirements objRequirements = new blRequirements();

        DataView vResult = new DataView ( objRequirements.GetSonsForFatherRequirement(long.Parse(ViewState["RequirementID"].ToString())).Tables[0]);
        vResult.Sort = "RequirementNumber";
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        CacheManage objCache = new CacheManage();
        if (HttpContext.Current.Cache["hosparchives"] == null)
            objCache.GetHospArchives();

        if (grdResult.Rows.Count > 0)
        {
            btnExternalArchiveCreate.Visible = true;
            inpExternalArchive.Visible = true;
            BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["hosparchives"], inpExternalArchive, "FullArchiveCode", "FullArchiveName", "FullArchiveName", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and FileType=0 and isExternal=1", "בחר ארכיב");
        }
        else
        {
            btnExternalArchiveCreate.Visible = false;
            inpExternalArchive.Visible = false;
        }
      
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            string GilayinDate = "", IvhunDate = "";

           

            
                try
                {
                    GilayinDate = DateTime.Parse(grdResult.DataKeys[myRow.RowIndex].Values[11].ToString()).ToString("dd/MM/yyyy");
                }
                catch
                {
                    GilayinDate = "";
                }

                GilayinDate = GilayinDate.Replace("01/01/0001", "");
                if (GilayinDate.Length > 0)
                {
                    myRow.Cells[7].ToolTip = "מצב גליון: " + grdResult.DataKeys[myRow.RowIndex].Values[10].ToString() + " מ " + GilayinDate;
                }
                else
                {
                    myRow.Cells[7].ToolTip = "מצב גליון: אין נתוני גליון";
                }
            
                try
                {
                    IvhunDate = DateTime.Parse(grdResult.DataKeys[myRow.RowIndex].Values[13].ToString()).ToString("dd/MM/yyyy");
                }
                catch
                {
                    IvhunDate = "";
                }
                IvhunDate = IvhunDate.Replace("01/01/0001", "");
                if (IvhunDate.Length > 0)
                {
                    myRow.Cells[7].ToolTip += ", מצב אבחנה: " + grdResult.DataKeys[myRow.RowIndex].Values[12].ToString() + " מ " + IvhunDate;
                }
                else
                {
                    myRow.Cells[7].ToolTip += " ,מצב אבחנה: אין נתוני אבחנות";
                }
            myRow.Cells[6].ToolTip = "סוגי מסמכים: " + grdResult.DataKeys[myRow.RowIndex].Values[16].ToString(); 
         
            myRow.Cells[9].ToolTip = "מספר קבלה: " + grdResult.DataKeys[myRow.RowIndex].Values[14].ToString();
            myRow.Cells[2].ToolTip = "תאריך עדכון: " + DateTime.Parse(grdResult.DataKeys[myRow.RowIndex].Values[15].ToString()).ToString("dd/MM/yyyy");

            if (int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[21].ToString()) > 0)
            {
                LinkButton lnkTemp = (LinkButton)grdResult.Rows[myRow.RowIndex].FindControl("lnkButton");
                grdResult.Rows[myRow.RowIndex].Cells[9].BackColor = System.Drawing.Color.Red;
                lnkTemp.ToolTip = "ביקור חסוי";
            }
            CheckBox chkTempRow = (CheckBox)myRow.FindControl("chkSign");
            chkTempRow.Checked = chkisAllChecked.Checked;

        }
        grdResult.SelectedIndex = int.Parse(ViewState["CurrentSonIndex"].ToString());

        SetSonDataToForm(grdResult.SelectedIndex);
        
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
        //if (!isRequestedFileTypesChoosen())
        //    Message = "חובה לבחור תיק מבוקש לדרישה";
        if (Message.Length == 0)
            Message = PageBuilding.CheckFieldsForPage(pnlRequirementData, "RequirementFatherInfo", tmpRow);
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
       
        return Message;
    }
   
    protected void inpTarifim_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(inpTarifim.SelectedValue) == 54013 && int.Parse(ViewState["ZakautCodeTaarif"].ToString()) != 9)   // mahoz  and hospital when file not exists and not company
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
        ViewState["BasicCost"] = 0.0;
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

        DataView vResult = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifs, ViewState["RequestSignDate"].ToString(), int.Parse(inpTarifim.SelectedValue), int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), int.Parse(ViewState["GeneralMosadMF"].ToString()), int.Parse(ViewState["GoremMeshalem"].ToString()));

        int TaarifToCheck = int.Parse(ViewState["BasicTaarifType"].ToString()) > 0 ? int.Parse(ViewState["BasicTaarifType"].ToString()) : int.Parse(inpTarifim.SelectedValue);
        DataView vTaarifToCheck = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifsToCheck, ViewState["RequestSignDate"].ToString(), TaarifToCheck, int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["ZakautCodeTaarif"].ToString()), int.Parse(ViewState["GeneralMosadMF"].ToString()), int.Parse(ViewState["GoremMeshalem"].ToString()));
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
            vTarifsException.RowFilter = "TaarifCode=" + inpTarifim.SelectedValue + " and Mosad=" + ViewState["GeneralMosad"].ToString() + " and RequesterCode=" + inpRequesterCode.Text;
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
           // ViewState["PagesCost"] = "0.00";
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
                }
            }
            else
                inpPageQty.Text = "";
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
        NewTaarif = objRequirement.CheckTaarifForHospitals(int.Parse(inpSystemType.SelectedValue), long.Parse(ViewState["RequestID"].ToString()), int.Parse(inpTarifim.SelectedValue),long.Parse(ViewState["RequirementID"].ToString()));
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
            inpReceivingDate.Text = "";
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
        ViewState["AddTarifTotal"] = "0";
        ViewState["RequestSignDate"] = _RequestSignDate;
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
    private void GetLettersHistory()
    {
        blRequests objblRequests = new blRequests();
        grdLetters.DataSource = objblRequests.GetLettersHistoryForRequirement(long.Parse(ViewState["RequirementID"].ToString())).Tables[0];
        grdLetters.DataBind();
        inpLetterHistory.Visible = grdLetters.Rows.Count > 0;
    }
    private void SetScriptsOnPage()
    {
        string divScript = "  var pos = document.getElementById(\"" + inpComments.ClientID + "\");var divL = document.getElementById(\"" + divLetters.ClientID + "\");";
        divScript += " if(divL!=null ) { divL.style.left = getPositionLeft(pos) + 100; divL.style.top = getPositionTop(pos) -40;}";
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "div", divScript, true);
    }
    protected void inpSystemType_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetFileTypeBySystemType(false);
        if (int.Parse(inpSystemType.SelectedValue) == 6 || int.Parse(inpSystemType.SelectedValue) == 9)
        {
            ViewState["isInternal"] = "1";
            // SetINternalRequirement();

        }
        else
            ViewState["isInternal"] = "0";
        //SetDefaultValues();
        CheckTarifForRequesterGroup();
        ViewState["BasicCost"] = 0.0;
        CalulateTarif();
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
                int CurrentFileType = int.Parse(ViewState["CurrentFileType"].ToString());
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
        CalulateTarif();

    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        RefreshData();
    }
    protected void inpUrgency_SelectedIndexChanged(object sender, EventArgs e)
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

        ViewState["BasicCost"] = 0.0;
        CalulateTarif();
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
  
    //private void SetDefaultValues()
    //{
    //    inpUnit.Text = "";
    //    blRequirements objRequirements = new blRequirements();
    //    DataView vDefaults = new DataView(objRequirements.GetRequirementDefaultValues(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpSystemType.SelectedValue)).Tables[0]);
    //    vDefaults.RowFilter = "ValueCode='DefaultUnit'";
    //    if (vDefaults.Count > 0)
    //    {
    //        inpUnit.Text = vDefaults[0]["Value"].ToString();
    //    }
    //    vDefaults.RowFilter = "ValueCode='DefaultInnerStatus'";
    //    if (vDefaults.Count > 0)
    //    {
    //        ViewState["FirstInnerStatus"] = vDefaults[0]["Value"].ToString();
    //    }
    //    vDefaults.RowFilter = "ValueCode='DefaultDeliveryCode'";
    //    if (vDefaults.Count > 0)
    //    {

    //        inpDeliveryTypes.SelectedIndex = -1;
    //        try
    //        {
    //            inpDeliveryTypes.Items.FindByValue(vDefaults[0]["Value"].ToString().Trim()).Selected = true;
    //        }
    //        catch
    //        {


    //        }
    //    }
        

    //    vDefaults.RowFilter = "ValueCode='DefaultFilePrint'";
    //    if (vDefaults.Count > 0)
    //    {

    //        inpPrintOptions.SelectedIndex = -1;
    //        try
    //        {
    //            inpPrintOptions.Items.FindByValue(vDefaults[0]["Value"].ToString().Trim()).Selected = true;
    //        }
    //        catch
    //        {


    //        }
    //    }

    //    vDefaults.RowFilter = "ValueCode='DefaultMainFileType'";
    //    if (vDefaults.Count > 0)
    //    {

    //        inpFileType.SelectedIndex = -1;
    //        try
    //        {
    //            inpFileType.Items.FindByValue(vDefaults[0]["Value"].ToString().Trim()).Selected = true;
    //        }
    //        catch
    //        {


    //        }
    //    }

    //}
    public byte GetFirstinnerStatus()
    {
        return byte.Parse(ViewState["FirstInnerStatus"].ToString());
    }
    public byte GetisInternalValue()
    {
        return byte.Parse(ViewState["isInternal"].ToString());
    }
    protected void lnkButton_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        grdResult.SelectedIndex = tmpRow.RowIndex;
        ViewState["CurrentSonIndex"] = grdResult.SelectedIndex;
        SetSonDataToForm(grdResult.SelectedIndex);
        
    }
    private void SetSonDataToForm(int SelectedRowIndex)
    {
        inpSubRequirementNo.Text = grdResult.DataKeys[SelectedRowIndex].Values[3].ToString();
        lblSonsList.Text = "תת דרישה מס' " + inpSubRequirementNo.Text;
        ViewState["RequirementSonID"] = grdResult.DataKeys[SelectedRowIndex].Values[0].ToString();
        ViewState["FileTypeSon"] = grdResult.DataKeys[SelectedRowIndex].Values[6].ToString();
        ViewState["CurrentInnerStatus"] = grdResult.DataKeys[SelectedRowIndex].Values[7].ToString();
        GetInnerStatusesSons();
        BuildSonsCombos();
        //inpSubCopier.SelectedIndex = -1;
        
        //try
        //{
        //    inpSubCopier.Items.FindByValue(grdResult.DataKeys[SelectedRowIndex].Values[4].ToString()).Selected = true;
        //}
        //catch
        //{


        //}
        inpGoremMetapel.SelectedIndex = -1;
        try
        {
            inpGoremMetapel.Items.FindByValue(grdResult.DataKeys[SelectedRowIndex].Values[5].ToString()).Selected = true;
        }
        catch
        {


        }
        string GilayinDate = "", IvhunDate = "";
        try
        {
            GilayinDate = DateTime.Parse(grdResult.DataKeys[SelectedRowIndex].Values[11].ToString()).ToString("dd/MM/yyyy");
        }
        catch
        {
            GilayinDate = "";
        }
        GilayinDate = GilayinDate.Replace("01/01/0001", "");
        try
        {
            IvhunDate = DateTime.Parse(grdResult.DataKeys[SelectedRowIndex].Values[13].ToString()).ToString("dd/MM/yyyy");
        }
        catch
        {
            IvhunDate = "";
        }
        IvhunDate = IvhunDate.Replace("01/01/0001", "");
        if (inpPhysPlacement.Items.Count > 1)
        {
            inpPhysPlacement.SelectedIndex = -1;
            inpPhysPlacement.Enabled = true;
            try
            {
                inpPhysPlacement.Items.FindByValue(grdResult.DataKeys[SelectedRowIndex].Values[17].ToString()).Selected = true;
            }
            catch
            {


            }
        }
        else
            inpPhysPlacement.Enabled = false;

        

        inpKabalaNumber.Text = grdResult.DataKeys[SelectedRowIndex].Values[14].ToString();
        if (GilayinDate.Length > 0)
            inpStatusGilayon.Text = grdResult.DataKeys[SelectedRowIndex].Values[10].ToString() + " מ " + GilayinDate;
        else
            inpStatusGilayon.Text = "";
        if (IvhunDate.Length > 0)
            inpStatusIvhun.Text = grdResult.DataKeys[SelectedRowIndex].Values[12].ToString() + " מ " + IvhunDate;
        else
            inpStatusIvhun.Text = "";
        inpSubPageQty.Text = grdResult.DataKeys[SelectedRowIndex].Values[8].ToString();
        inpLogPlacement.Text = grdResult.DataKeys[SelectedRowIndex].Values[9].ToString();
        BuildRequestedFilesList();
        SetPysicalPlacement();
      
        if (inpRealPhysPlacement.Items.Count > 0)
        {
            inpRealPhysPlacement.SelectedIndex = -1;
            inpRealPhysPlacement.Enabled = true;
            try
            {
                inpRealPhysPlacement.Items.FindByValue(grdResult.DataKeys[SelectedRowIndex].Values[18].ToString()).Selected = true;
            }
            catch
            {


            }
        }
        else
            inpRealPhysPlacement.Enabled = false;
        
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {

    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        blRequirements objRequirements = new blRequirements();
        int InnerStatus=int.Parse(ViewState["CurrentInnerStatus"].ToString());
        int PageQty =0;
        int.TryParse(inpSubPageQty.Text,out PageQty);
        if(inpSubInnerStatus.SelectedIndex>0)
            InnerStatus=int.Parse(inpSubInnerStatus.SelectedValue);

        int RealPlaceCode=0;
        int.TryParse(inpRealPhysPlacement.SelectedValue,out RealPlaceCode);
        short PlaceType=1;
         if (int.Parse(inpPhysPlacement.SelectedValue) == 30 || int.Parse(inpPhysPlacement.SelectedValue) == 40) 
             PlaceType=2;
         if (int.Parse(inpPhysPlacement.SelectedValue) >= 70 && int.Parse(inpPhysPlacement.SelectedValue) <= 110 && InnerStatus == 99)    // additioan comp systems
             InnerStatus = 2;  // send order 

         int GoremMetapel = 0;
         int.TryParse(inpGoremMetapel.SelectedValue, out GoremMetapel);
         int SubCopier = 0;
         int.TryParse(inpCopier.SelectedValue, out SubCopier);

         int PhysPlacement = 0;
         int.TryParse(inpPhysPlacement.SelectedValue, out PhysPlacement);
         objRequirements.SaveRequirementSonData(long.Parse(ViewState["RequirementSonID"].ToString()), InnerStatus, GoremMetapel,
                                               SubCopier, PageQty, Session["UserName"].ToString(), PhysPlacement, RealPlaceCode, PlaceType);
        UpdateRequestedFileTypes();
        BuildRequestedFilesList();
        CheckRequirementExists();
        ViewState["BasicCost"] = 0.0;
        CalulateTarif();
       
    }
    private void BuildSonsCombos()
    {
        blRequirements objRequirements = new blRequirements();
        DataSet dsDPTables = objRequirements.GetRequirementSonsDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["FileTypeSon"].ToString()),long.Parse(ViewState["RequirementSonID"].ToString()));

        PageBuilding.BindCombosAndListsToPage(pnlSons, dsDPTables);
        DataSet dsGormimMetaplim=objRequirements.GetGormimMetaplimForOrder(long.Parse(ViewState["RequirementID"].ToString()));
        ViewState["GormimMetaplim"] = dsGormimMetaplim.Tables[0];
        PageBuilding.BindCombosAndListsToPage(pnlSons,dsGormimMetaplim );
        if (inpGormimMetaplim.Items.Count > 0)
        {
            btnSendOrderSons.Visible = true;
            inpGormimMetaplim.Visible = true;
        }
        else
        {
            btnSendOrderSons.Visible = false;
            inpGormimMetaplim.Visible = false;
        }

    }
    private void GetInnerStatusesSons()
    {
        blRequirements objblRequirements = new blRequirements();
        BindDataUtils.BuildComboBoxWithOption(objblRequirements.GetInnerStatusesForRequirementSons(long.Parse(ViewState["RequirementSonID"].ToString()), "ב").Tables[0], inpSubInnerStatus, "ToInnerStatus", "ToStatusDesc", "ToStatusDesc", "", "בחר מצב");
       
        if (inpSubInnerStatus.Items.Count > 1)
        {
            lblChangeInnerStatus.Visible = true;
            inpSubInnerStatus.Visible = true;
        }
        else
        {
            lblSubInnerStatus.Visible = false;
            inpSubInnerStatus.Visible = false;
        }
    }
    private void BuildRequestedFilesList()
    {
        blRequirements objblRequirements = new blRequirements();
        DataTable tblFileTypes = objblRequirements.GetFileTypeRequested(long.Parse(ViewState["RequirementSonID"].ToString())).Tables[0];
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
    public void UpdateRequestedFileTypes()
    {
        string FileList = "";
        foreach (ListItem item in chkRequestedFileType.Items)
        {
            if (item.Selected)
            {
                FileList += FileList.Length > 0 ? "," + item.Value : item.Value;
            }
        }
        if (FileList.Length > 0)
        {
            blRequirements objRequirements = new blRequirements();
            objRequirements.UpdateRequestedFileTypes(long.Parse(ViewState["RequirementSonID"].ToString()), FileList,false);
        }
    }
    public void DeleteSubRequirements()
    { 
        
    }
    public bool isCheckedRequirements(out bool isAllRows)
    {
        int Counter=0;
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkSign");
            if (chkTemp.Checked)
            {
                Counter++;
            }
        }
        if (Counter > 0)
        {
            isAllRows = Counter == grdResult.Rows.Count;
            return true;
        }
        else
            isAllRows = false;

        return false;
    }
    public void ManipulateCheckedRows(int ModeCode, int NewStatus, int ExternalArchiveCode)
    {
        string RequirementsXML = "<Requirements>";
        string RequirementsList="";
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (((CheckBox)myRow.FindControl("chkSign")).Checked)
            {
                if(ModeCode!=3)
                    RequirementsList += "<Requirement RequirementID='" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + "'/>";
                else if (grdResult.DataKeys[myRow.RowIndex].Values[19].ToString().Equals("1"))
                    RequirementsList += "<Requirement RequirementID='" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + "'/>";

            }
        }
        if (RequirementsList.Length > 0)
        {
            RequirementsXML += RequirementsList + "</Requirements>";

            bool isAllRows = false;

            isCheckedRequirements(out isAllRows);
            

            blRequirements objReq = new blRequirements();
            switch (ModeCode)
            {
                case 1: ; // delete
                objReq.DeleteSubRequirements(RequirementsXML);
                GetSonRequirements();
                    break;
                case 2 :  // change status
                objReq.ChangeSubRequirementsStatus(RequirementsXML, NewStatus, Session["UserName"].ToString());
                GetSonRequirements();
                CheckRequirementExists();
                    break;
                case 3 : // move to external Arcive 
                    objReq.MoveRequirementsToExternalArchive(RequirementsXML, ExternalArchiveCode, long.Parse(ViewState["RequirementID"].ToString()), Session["UserName"].ToString());
                    if (!isAllRows)
                    {
                        GetSonRequirements();
                        CheckRequirementExists();
                    }
                    else
                    {
                        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent()", true);
                    }
                    break;
                case 4: // move to new requiremnt
                    objReq.MoveRequirementsToNewFather(RequirementsXML,long.Parse(ViewState["RequirementID"].ToString()), Session["UserName"].ToString());
                    GetSonRequirements();
                    CheckRequirementExists();
                    break;
                default:
                    break;
            }
         

        }
    }
    protected void btnDeleteSubRequirements_Click(object sender, EventArgs e)
    {
        ViewState["ModeType"] = 1; //delete rows
        bool isAllRows = false;
        
            if (isCheckedRequirements(out isAllRows))
            {
                if (!isAllRows)
                {
                    lblDeleteSub.Text = " פעולה זו תמחוק את הדרישות פנימיות לצמיתות.<br></br> ?האם ברצונך למחוק";
                    divYesNoDeleteSub.Attributes["style"] = "position:absolute;width:400px;height:100px;display:inline; top:100px;left:300px;";
                }
                else
                {
                    ViewMessage();
                    lblMessage.Text = "יש להשאיר לפחות שורה אחת ברשימת הדרישות";
                }
            }
            else
            {
                ViewMessage();
                lblMessage.Text = "למחיקת הדרישות יש לסמן דרישה אחת לפחות ברשימה";
            }            
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
    protected void btnYesDeleteSub_Click(object sender, EventArgs e)
    {
        ViewState["CurrentSonIndex"] = 0;
        int ExternalArchiveCode=0;
        if(inpExternalArchive.Items.Count>0)
            ExternalArchiveCode=int.Parse(inpExternalArchive.SelectedValue);
        ManipulateCheckedRows(int.Parse(ViewState["ModeType"].ToString()), int.Parse(inpSubInnerStatus1.SelectedValue),ExternalArchiveCode);
       
    }

    protected void btnChangeStatusSub1_Click(object sender, EventArgs e)
    {
        ViewState["ModeType"] = 2; // change inner status
        bool isAll = false;
        if (inpSubInnerStatus1.SelectedIndex > 0)
        {
            if (isCheckedRequirements(out isAll))
            {
                lblDeleteSub.Text = " פעולה זו תשנה מצב תיק לדרישות מסומנות באופן גורף.<br></br> ?האם ברצונך לשנות";
                divYesNoDeleteSub.Attributes["style"] = "position:absolute;width:400px;height:100px;display:inline; top:100px;left:300px;";
            }
            else
            {
                ViewMessage();
                lblMessage.Text = "לשינוי מצב תיק גורף יש לסמן דרישה אחת לפחות ברשימה";
            }
        }
        else
        {
            ViewMessage();
            lblMessage.Text = "נא בחר מצב תיק לשינוי";
        }
    }
    public void SetButtons(int CurrentStatus)
    {
        btnDeleteSubRequirements.Visible = true;
        btnChangeStatusSub.Visible = true;
        inpSubInnerStatus.Visible = true;
        
        if (CurrentStatus == 23 || CurrentStatus == 5 || CurrentStatus == 6 || CurrentStatus == 94) // for payment
        {
            btnDeleteSubRequirements.Visible = false;
            //btnChangeStatusSub.Visible = false;
            //inpSubInnerStatus.Visible = false;
        }
    }

    protected void btnSendOrderSons_Click(object sender, EventArgs e)
    {
        DataView vResult = new DataView((DataTable)ViewState["GormimMetaplim"]);
        vResult.RowFilter = "GoremCode=" + inpGormimMetaplim.SelectedValue;
        if (vResult.Count > 0)
        {
            //set inner status send to unit (code 2 )
            
           
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnSendOrderSons.ID.Replace("btn", "").Trim()).Tables[0];
            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "RequirementParentID=" + ViewState["RequirementID"].ToString() + ";GoremType=" + vResult[0]["isGoremMetapel"].ToString() + ";GoremCode=" + inpGormimMetaplim.SelectedValue + "&Unitmail=" + vResult[0]["Email"].ToString() + "&UnitFaxmail=" + vResult[0]["InterFax"].ToString();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }


            string RequirementsXML = "<Requirements>";
            string RequirementsList = "";
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                if (grdResult.DataKeys[myRow.RowIndex].Values[20].ToString().Equals("1"))
                {
                    if (inpGormimMetaplim.SelectedValue.Equals(grdResult.DataKeys[myRow.RowIndex].Values[5].ToString()))
                        RequirementsList += "<Requirement RequirementID='" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + "'/>";

                }
                else if (inpGormimMetaplim.SelectedValue.Equals(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString()))
                    RequirementsList += "<Requirement RequirementID='" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + "'/>";


            }
            if (RequirementsList.Length > 0)
            {
                RequirementsXML += RequirementsList + "</Requirements>";
                blRequirements objRequirements = new blRequirements();
                objRequirements.ChangeSubRequirementsStatus(RequirementsXML, 2, Session["UserName"].ToString());


            } GetSonRequirements();
            CheckRequirementExists();
        }
    }


    protected void inpPageQtySon_TextChanged(object sender, EventArgs e)
    {
        TextBox tmpText = (TextBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpText.Parent.Parent;
        if (!Utils.isInteger(tmpText.Text))
        {
            tmpText.Text = grdResult.DataKeys[tmpRow.RowIndex].Values[8].ToString();
        }
        else
        {
            blRequirements objRequirements = new blRequirements();
            long RequiremntID = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            int PageQty = 0;
            int.TryParse(tmpText.Text, out PageQty);

            objRequirements.SaveRequirementSonPageQty(RequiremntID, PageQty);
           
            CheckRequirementExists();
            ViewState["BasicCost"] = 0.0;
            CalulateTarif();
        }
   
    }
    protected void inpPhysPlacement_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetPysicalPlacement();
    }
    private void SetPysicalPlacement()
    {
        inpRealPhysPlacement.Items.Clear();
        inpRealPhysPlacement.Enabled = true;

        if (HttpContext.Current.Cache["units"] == null)
        {
            CacheManage objcache = new CacheManage();
            objcache.UpdateUnits();
        }
        if (HttpContext.Current.Cache["hosparchives"] == null)
        {
            CacheManage objcache = new CacheManage();
            objcache.UpdateHospArchives();
        }
        switch (int.Parse(inpFileType.SelectedValue))
        { 
            case 1:    // ishpuz
                if (inpPhysPlacement.SelectedValue.Length > 0)
                {
                    if (int.Parse(inpPhysPlacement.SelectedValue) == 20)   // reshumot    
                        inpRealPhysPlacement.Enabled = false;
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 10) // mahlaka
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["units"], inpRealPhysPlacement, "UnitCode", "UnitDesc", "UnitDesc", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and SugSimul=5", "בחר מיקום");
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 30)   // internal archive
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["hosparchives"], inpRealPhysPlacement, "FullArchiveCode", "FullArchiveName", "FullArchiveName", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and FileType=1 and isExternal=0", "בחר מיקום");
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 40)   // external archive
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["hosparchives"], inpRealPhysPlacement, "FullArchiveCode", "FullArchiveName", "FullArchiveName", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and FileType=0 and isExternal=1", "בחר מיקום");
                    else
                        inpRealPhysPlacement.Enabled = false;
                }
                else
                    inpRealPhysPlacement.Enabled = false;
                break;
            case 2:
                if (inpPhysPlacement.SelectedValue.Length > 0)
                {
                    if (int.Parse(inpPhysPlacement.SelectedValue) == 20)   // reshumot    
                        inpRealPhysPlacement.Enabled = false;
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 50) // miun
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["units"], inpRealPhysPlacement, "UnitCode", "UnitDesc", "UnitDesc", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and SugSimul=25", "בחר מיקום");
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 40)   // external archive
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["hosparchives"], inpRealPhysPlacement, "FullArchiveCode", "FullArchiveName", "FullArchiveName", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and FileType=0 and isExternal=1", "בחר מיקום");
                    else
                        inpRealPhysPlacement.Enabled = false;
                }
                else
                    inpRealPhysPlacement.Enabled = false;
                break;
            case 3:
                if (inpPhysPlacement.SelectedValue.Length > 0)
                {
                    if (int.Parse(inpPhysPlacement.SelectedValue) == 60) // mahlaka
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["units"], inpRealPhysPlacement, "UnitCode", "UnitDesc", "UnitDesc", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and SugSimul=35", "בחר מיקום");
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 30)   // internal archive
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["hosparchives"], inpRealPhysPlacement, "FullArchiveCode", "FullArchiveName", "FullArchiveName", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and FileType=3 and isExternal=0", "בחר מיקום");
                    else if (int.Parse(inpPhysPlacement.SelectedValue) == 40)   // external archive
                        BindDataUtils.BuildComboBoxWithOption((DataTable)HttpContext.Current.Cache["hosparchives"], inpRealPhysPlacement, "FullArchiveCode", "FullArchiveName", "FullArchiveName", "Mosad=" + ViewState["GeneralMosad"].ToString() + " and FileType=0 and isExternal=1", "בחר מיקום");
                    else
                        inpRealPhysPlacement.Enabled = false;
                }
                else
                    inpRealPhysPlacement.Enabled = false;
                break;
            default: break;
        }
    }
    protected void btnExternalArchiveCreate_Click(object sender, EventArgs e)
    {
        ViewState["ModeType"] = 3;
        bool isAllRows = false;
        bool isAllCheckedExternal = true;
        bool isNonExternalArchiveSubs=false;
        if (inpExternalArchive.SelectedIndex == 0) // choose option 
        {
            ViewMessage();
            lblMessage.Text = "להעברת הדרישות לארכיב חיצוני יש בחור ארכיב";
        }
        else
        {
            if (isCheckedRequirementsForMove(out isAllRows, out isAllCheckedExternal))
            {
                //if (!isAllRows)
                //{
                    if (isAllCheckedExternal)
                    {
                        lblDeleteSub.Text = " פעולה זו תעביר הדרישות פנימיות לארכיון חיצוני.<br></br> ?האם ברצונך להמשיך";
                    }
                    else
                    {
                        lblDeleteSub.Text = "לחלק מתתי דרישות מסומנות לא קיימת אפשרות לבקשת תיק מארכיון חיצוני. תיווצר דרישה משאר התיקים<br></br> ?האם ברצונך להמשיך";
                    }
                    divYesNoDeleteSub.Attributes["style"] = "position:absolute;width:400px;height:100px;display:inline; top:100px;left:300px;";
                //}
                //else
                //{
                //    ViewMessage();
                //    lblMessage.Text = "יש להשאיר לפחות שורה אחת ברשימת הדרישות";
                //}
            }
            else
            {
                if (!isAllCheckedExternal)
                {
                    lblMessage.Text = "לתתי דרישות מסומנות לא קיימת אפשרות לבקשת תיק מארכיון חיצוני";
                }
                else
                {
                    lblMessage.Text = "להעברת הדרישות יש לסמן דרישה אחת לפחות ברשימה";
                }
                ViewMessage();
                
            }
        }
      
    }
    public bool isCheckedRequirementsForMove(out bool isAllRows, out bool isAllCheckedExternal)
    {
        int Counter = 0;
        isAllCheckedExternal = true;
        
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkSign");
            if (chkTemp.Checked)
            {
                if (grdResult.DataKeys[myRow.RowIndex].Values[19].ToString().Equals("1"))  // has external archive
                {
                    Counter++;
                }
                else
                {
                    isAllCheckedExternal = false;
                 
                }
            }
        }
        if (Counter > 0)
        {
            isAllRows = Counter == grdResult.Rows.Count;
            return true;
        }
        else
            isAllRows = false;

        return false;
    }
    protected void inpChangeInnerStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        //int CurrentInnerStatus = int.Parse(inpChangeInnerStatus.SelectedValue);
        if ((int.Parse(inpChangeInnerStatus.SelectedValue) == 100 || int.Parse(inpChangeInnerStatus.SelectedValue) == 103) && int.Parse(ViewState["RequestStatus"].ToString()) == 6)
        {
            try
            {
                inpChangeInnerStatus.SelectedIndex = 0;
               // inpChangeInnerStatus.Items.FindByValue(CurrentInnerStatus.ToString()).Selected = true;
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
            if (int.Parse(inpChangeInnerStatus.SelectedValue) == 25 && int.Parse(ViewState["ZakautCodeTaarif"].ToString()) == 9)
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
            int CheckCode=0;
            string VasarErrorMessage = "";
            if (ctrVasarDeletedData.CheckVasarDeleted(ViewState["FullTZNumber"].ToString(), long.Parse(ViewState["RequestID"].ToString()),out CheckCode,out VasarErrorMessage))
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
        
        
   
    }
    void btnYesSave_Click(object sender, EventArgs e)
    {
        SetDataOnPage(true);
    }
    protected void btnMoveToNewRequirement_Click(object sender, EventArgs e)
    {
        ViewState["ModeType"] = 4;
        bool isAllRows = false;
        bool isAllCheckedSendToUnits = true;

        if (isCheckedRequirementsForNewReqMove(out isAllRows, out isAllCheckedSendToUnits))
        {
            if (!isAllRows)
            {
                if (isAllCheckedSendToUnits)
                {
                    lblDeleteSub.Text = " פעולה זו תעביר תתי דרישות לדרישת אב חדשה.<br></br> ?האם ברצונך להמשיך";
                    divYesNoDeleteSub.Attributes["style"] = "position:absolute;width:400px;height:100px;display:inline; top:100px;left:300px;";
                }
                else
                {
                    ViewMessage();
                    lblMessage.Text = "יש לסמן דרישה בסטטוס 'נשלחה בקשה ליחידה' בלבד";
                }

            }
            else
            {
                ViewMessage();
                lblMessage.Text = "יש להשאיר לפחות שורה אחת ברשימת הדרישות";
            }
        }
        else
        {
            ViewMessage();
            lblMessage.Text = "להעברת הדרישות יש לסמן דרישה אחת לפחות ברשימה";
        }

    }

    public bool isCheckedRequirementsForNewReqMove(out bool isAllRows, out bool isAllCheckedSendToUnits)
    {
        int Counter = 0;
        isAllCheckedSendToUnits = true;
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkSign");
            if (chkTemp.Checked)
            {
                if (grdResult.DataKeys[myRow.RowIndex].Values[7].ToString().Equals("2"))  // has external archive
                {
                    Counter++;
                }
                else
                    isAllCheckedSendToUnits = false;
            }
        }
        if (Counter > 0)
        {
            isAllRows = Counter == grdResult.Rows.Count;
            return true;
        }
        else
            isAllRows = false;

        return false;
    }
    public void UpdateTaarif()
    {
        if (long.Parse(ViewState["RequirementID"].ToString()) > 0)
        {
            dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
            dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

            blRequirements objRequirements = new blRequirements();
            RequirementsRow.UpdateUser = Session["UserName"].ToString();
            RequirementsRow.PaymentType = int.Parse(inpTarifim.SelectedValue);

            RequirementsRow.MainTarifCost = decimal.Parse(ViewState["BasicCost"].ToString());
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

  

    private void CheckAllRows()
    {

        foreach (GridViewRow ReqRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)ReqRow.FindControl("chkSign");
            chkTemp.Checked = chkisAllChecked.Checked;
        }
        
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckAllRows();
    }
    public bool isRequestedFileTypesChoosen()
    {
        bool isChoosen = false;
        foreach (ListItem item in chkRequestedFileType.Items)
        {
            if (item.Selected)
            {
                isChoosen = true;
                break;
            }
        }
        return isChoosen;
    }

    //public int GetAdministrationCode()
    //{
    //    return int.Parse(ViewState["AdministrationCode"].ToString());
    //}

    //public byte GetIsOriginalFile()
    //{
    //    return byte.Parse(ViewState["IsOriginalFile"].ToString());
    //}

    public short GetDeleteReason()
    {
        return short.Parse(ViewState["DeleteReason"].ToString());
    }
    public bool CheckisVasarDelete()
    {
        int CheckCode = 0;
        string VasarErrorMessage = "";
        if (ctrVasarDeletedData.CheckVasarDeleted(ViewState["FullTZNumber"].ToString(), long.Parse(ViewState["RequestID"].ToString()), out CheckCode,out VasarErrorMessage))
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

                CheckBox chkAllChecked = (CheckBox)grdServices.HeaderRow.FindControl("chkisAllServiceChecked");
                chkAllChecked.Checked = int.Parse(ViewState["isAllServiceChecked"].ToString()) == 1;
            }
            else
            {
                lnkServices.Enabled = false;
                lnkServices.Text = "0.00";
            }
        }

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

    protected void chkisAllServiceChecked_CheckedChanged(object sender, EventArgs e)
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
    protected void grdLetters_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // NavigateUrl='<%# Bind("RowID","javascript:OpenLetterFromHistory({0})") %>'   previouse grid version 
        HyperLink lnkForLetter = (HyperLink)e.Row.FindControl("lnkLetter");
        if (lnkForLetter != null)
        {
            if (grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString().Trim().Length > 0)
            {
                //lnkForLetter.NavigateUrl = "../MainSite/ViewDocFileFromOT.ashx?FileName=" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "&OT_GUID=" + grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString();
                // lnkForLetter.Target = "_blank";
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromOTService('" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "'," + grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString() + ",1);";
            }
            else
            {
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromHistory(" + grdLetters.DataKeys[e.Row.RowIndex].Values["RowID"].ToString() + ")";

            }
        }
    }

}
