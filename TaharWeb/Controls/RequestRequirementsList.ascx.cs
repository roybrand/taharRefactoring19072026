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
using Org.BouncyCastle.Asn1.Ocsp;
using DocumentFormat.OpenXml.Math;
using Infrastructure.Configuration.Interfaces;
using Infrastructure.Configuration;
using System.Diagnostics;
using Tahar.Utilities.LoginManagment;


public partial class Controls_RequestRequirementsList : System.Web.UI.UserControl
{
    private long _RequestID; int _OrderNumber;
    private short _RequestStatus;
    public static string ScrollPos = String.Empty;
    public long RequestID
    {
        get
        { return _RequestID; }
        set
        { _RequestID = value; }

    }

    public short RequestStatus
    {
        get
        { return _RequestStatus; }
        set
        { _RequestStatus = value; }

    }
    public int OrderNumber
    {
        get
        { return _OrderNumber; }
        set
        { _OrderNumber = value; }

    }
    public string EndTreatmentComment
    {
        set
        { inpEndTreatmentComments.Text = value; }
    }

    public string ReceiveDataConfirm
    {
        set
        { inpReceiveDataConfirm.Text = value; }
    }


    protected void Page_Load(object sender, EventArgs e)
    {
        BLOrderRowsListPanel.OnChangedSelectedIndex += new EventHandler(SetOrderRowFilter);
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        divClicksDataError.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";

        ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {

        if (_RequestID > 0)
        {
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            ViewState["GeneralMosadMF"] = Session["UserMosadForDemo"].ToString();
            ViewState["RequestID"] = _RequestID;
            ViewState["RequestStatus"] = _RequestStatus;
            ViewState["SortOrder"] = "RequirementID desc";
            lnkCreateRequirement.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequestID=" + _RequestID + "&Internal=0";
            ViewState["CurrentInnerStatusForChange"] = 0;
            lnkCreateRequirementServices.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequestID=" + _RequestID + "&Internal=0&isServices=1";
            ViewState["RequirementsQtyForChange"] = 0;
            //lnkCreateInternalRequirement.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequestID=" + _RequestID + "&Internal=1";
            dsRequirements.RequirementsDataTable tblRequirements = new dsRequirements.RequirementsDataTable();
            ViewState["RequirementsForChange"] = tblRequirements;
            ViewState["OrderNumber"] = OrderNumber;
            ViewState["OrderRowID"] = 0;
            lblSearchResult.Text = "";
            SetRequirementPanelForBLOrders();
            SetLinks(true);
            GetData();
        }
        else
        {
            ViewState["OrderNumber"] = 0;
            ViewState["OrderRowID"] = 0;
            lblSearchResult.Text = "אין דרישות לבקשה";
            SetLinks(false);
        }
    }
    private void SetLinks(bool isExists)
    {
        btnOpenEndTreatmentLetter.Visible = isExists;
        btnOpenReceiveDataConfirm.Visible = isExists;
        lnkCreateRequirement.Visible = isExists;
        lnkArchive.Visible = isExists;
        lnkHospitals.Visible = isExists;
        lnkPhisio.Visible = isExists;
        inpSubInnerStatus.Visible = isExists;
        lblSubInnerStatus.Visible = isExists;
        // lnkCreateInternalRequirement.Visible = isExists;
        lnkClicksKehila.Visible = isExists;
        lnkBirthDay.Visible = isExists;
        int OrderNumber = 0;
        int.TryParse(ViewState["OrderNumber"].ToString(), out OrderNumber);

        lnkCreateRequirementServices.Visible = isExists && int.Parse(Session["isLogicalMosad"].ToString()) == 1 && OrderNumber == 0;

        if (isExists)
        {
            lnkCreateRequirement.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequestID=" + ViewState["RequestID"].ToString() + "&OrderRowID=" + ViewState["OrderRowID"].ToString();
            lnkHospitals.NavigateUrl = "../MainSite/PatientHospitalVisits.aspx?RequestID=" + ViewState["RequestID"].ToString();
            lnkArchive.NavigateUrl = "../MainSite/PatientFileLocation.aspx?RequestID=" + ViewState["RequestID"].ToString(); ;
            lnkPhisio.NavigateUrl = "../MainSite/PacientPhysioTherapyInfo.aspx?RequestID=" + ViewState["RequestID"].ToString() + "&OrderRowID=" + ViewState["OrderRowID"].ToString();
            lnkClicksKehila.NavigateUrl = "../MainSite/PatientCommunityVisitsInfo.aspx?RequestID=" + ViewState["RequestID"].ToString() + "&OrderRowID=" + ViewState["OrderRowID"].ToString();
            lnkBirthDay.NavigateUrl = "../MainSite/BirthdayWindow.aspx?RequestID=" + ViewState["RequestID"].ToString();
            lnkRentgen.NavigateUrl = "../MainSite/PatientRentgenVisitsInfo.aspx?RequestID=" + ViewState["RequestID"].ToString();
        }
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetData();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        GetData();
    }
    private void GetData()
    {
        blSecurity objblSecurity = new blSecurity();
        ViewState["AllowViewMedInfoFromOT"] = objblSecurity.IsObjectPermittedForUser("lnkViewMedInfoFromOT", "RequirementsRows", Session["UserName"].ToString());


        blRequirements objblRequirements = new blRequirements();
        DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);

        vResult.Sort = ViewState["SortOrder"].ToString();
        long OrderRowID;
        long.TryParse(ViewState["OrderRowID"].ToString(), out OrderRowID);
        if (OrderRowID > 0)
            vResult.RowFilter = "OrderRowID=" + OrderRowID;
        else
            vResult.RowFilter = "";
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        foreach (GridViewRow gridRow in grdResult.Rows)
        {
            HyperLink lnkTmp = (HyperLink)gridRow.FindControl("lnkRequirement");
            if (grdResult.DataKeys[gridRow.RowIndex].Values[2].ToString().Equals("1"))
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementFatherMainForm.aspx?RequirementID=" + grdResult.DataKeys[gridRow.RowIndex].Values[0].ToString();
                lnkTmp.ToolTip = "דרישה מרוכזת";
                //lnkTmp.ForeColor = System.Drawing.Color.White;
                gridRow.Cells[1].BackColor = System.Drawing.Color.LightSkyBlue;
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה מרוכזת', this.href,600,990)";
                if (grdResult.DataKeys[gridRow.RowIndex].Values[5].ToString().Equals("0"))   // not all inner status are same
                {
                    lnkTmp.Text += " **";
                    lnkTmp.ToolTip = "דרישה מרוכזת, דרישות פנימיות עם סטטוס שונה";
                }
            }
            else if (grdResult.DataKeys[gridRow.RowIndex].Values[10].ToString().Equals("55"))// for mor services
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequirementID=" + grdResult.DataKeys[gridRow.RowIndex].Values[0].ToString() + "&isServices=1" + "&OrderRowID=" + grdResult.DataKeys[gridRow.RowIndex].Values["OrderRowID"].ToString();
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה', this.href,600,990)";
            }
            else
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequirementID=" + grdResult.DataKeys[gridRow.RowIndex].Values[0].ToString() + "&OrderRowID=" + grdResult.DataKeys[gridRow.RowIndex].Values["OrderRowID"].ToString(); ;
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה', this.href,600,990)";

            }

            int InnerStatus = int.Parse(grdResult.DataKeys[gridRow.RowIndex].Values[4].ToString());
            TextBox txtPages = (TextBox)gridRow.FindControl("txtPageQty");
            txtPages.Enabled = false;
            if (InnerStatus == 99 || InnerStatus == 2 || InnerStatus == 4)
            {
                txtPages.Enabled = true;
            }
        }
        if (grdResult.Rows.Count > 0)
        {
            ViewState["TotalRequestPages"] = vResult[0]["TotalRequestPages"].ToString();
            ViewState["BasicTaarifType"] = 0;
            long RequirementIDBasicPay = 0;
            long.TryParse(vResult[0]["RequirementIDBasicPay"].ToString(), out RequirementIDBasicPay);
            if (RequirementIDBasicPay > 0)   // has basic payment requirement
            {
                DataTable tblBasic = objblRequirements.GetRequirementGeneralProperites(RequirementIDBasicPay, 0).Tables[0];
                if (tblBasic.Rows.Count > 0)
                {
                    ViewState["BasicTaarifType"] = tblBasic.Rows[0]["PaymentType"].ToString();
                }
            }

            lblSearchResult.Text = "קיימות " + vResult.Count + " דרישות ";
            inpSubInnerStatus.Visible = true;
            lblSubInnerStatus.Visible = true;
            if (int.Parse(ViewState["CurrentInnerStatusForChange"].ToString()) > 0)
            {
                inpSubInnerStatus.Enabled = true;
                lblSubInnerStatus.Enabled = true;
            }
            else
            {
                inpSubInnerStatus.Enabled = false;
                lblSubInnerStatus.Enabled = false;
            }
            dsRequirements.RequirementsDataTable tblRequirements = (dsRequirements.RequirementsDataTable)ViewState["RequirementsForChange"];
            for (int i = 0; i < grdResult.Rows.Count; i++)
            {
                DataRow[] tmpRow = tblRequirements.Select("RequirementID=" + grdResult.DataKeys[i].Values[0].ToString());
                CheckBox tmpCheck = (CheckBox)grdResult.Rows[i].FindControl("chkSign");
                if (tmpRow.Length > 0)
                {

                    tmpCheck.Checked = true;
                }
                else
                {
                    tmpCheck.Checked = false;
                }
            }
        }
        else
        {
            lblSearchResult.Text = "אין דרישות לבקשה";
            inpSubInnerStatus.Visible = false;
            lblSubInnerStatus.Visible = false;
        }

        blRequests objRequest = new blRequests();
        DataTable tblResult = objRequest.GetRequestGeneralProperites(long.Parse(ViewState["RequestID"].ToString())).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            btnOpenEndTreatmentLetter.Visible = true;
            btnOpenReceiveDataConfirm.Visible = true;
            if (int.Parse(tblResult.Rows[0]["RequestStatusCode"].ToString()) == 1 || int.Parse(tblResult.Rows[0]["RequestStatusCode"].ToString()) == 6)   //open or meukav 
            {
                int OrderNumber = 0;
                int.TryParse(ViewState["OrderNumber"].ToString(), out OrderNumber);

                lnkCreateRequirement.Visible = true;
                lnkCreateRequirementServices.Visible = int.Parse(Session["isLogicalMosad"].ToString()) == 1 && OrderNumber == 0;
                lnkArchive.Visible = true;
                lnkHospitals.Visible = true;
                lnkBirthDay.Visible = true;
                //  lnkCreateInternalRequirement.Visible = true;
                tdHospitalArchive.Visible = false; Session["MosadType"].ToString().Equals("2");
                tdHospitalVisits.Visible = Session["MosadType"].ToString().Equals("2");
                tdPhysio.Visible = Session["MosadType"].ToString().Equals("1");
                tdClicksKehila.Visible = Session["MosadType"].ToString().Equals("1");
                lnkBirthDay.Visible = Session["MosadType"].ToString().Equals("2");
                tdRentgen.Visible = false;// Session["MosadType"].ToString().Equals("1");
                ViewState["RequesterCode"] = tblResult.Rows[0]["RequesterCode"].ToString();
            }
            else
            {
                lnkCreateRequirement.Visible = false;
                lnkCreateRequirementServices.Visible = false;
                lnkArchive.Visible = false;
                lnkHospitals.Visible = false;
                //    lnkCreateInternalRequirement.Visible = false;
                tdHospitalArchive.Visible = false;
                tdHospitalVisits.Visible = false;
                tdPhysio.Visible = false;
                tdClicksKehila.Visible = false;
                lnkBirthDay.Visible = false;
                tdRentgen.Visible = false;

            }
            ViewState["GoremMeshalem"] = tblResult.Rows[0]["GoremMeshalem"].ToString();
        }
        else
        {
            btnOpenEndTreatmentLetter.Visible = false;
            btnOpenReceiveDataConfirm.Visible = false;

        }
        // Check Clicks Data Allow service 
        if (Session["ClicksDataError"] != null)
        {
            if (Session["ClicksDataError"].ToString().Equals("1"))
            {
                divClicksDataError.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
                lblClicksErrorMessage.Text = "קיימת בעיה בהכנסת הת.ז הנ''ל לאוכלוסיות קליקס לשימוש בתע''ר. יתכן ולא ניתן יהיה להפיק  את התיק בקליקס";
                Session["ClicksDataError"] = "0";
            }
        }



    }

    public void RefreshData()
    {
        GetData();
    }
    public void SetNewRequestID()
    {

        ViewState["RequestID"] = _RequestID;
        ViewState["OrderNumber"] = 0;
        ViewState["SortOrder"] = "RequirementID desc";

        //  lnkCreateInternalRequirement.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequestID=" + _RequestID+"&Internal=1";
        SetLinks(true);
        GetData();
    }



    private void ApplyRowSelection(GridViewRow myRow, bool isChecked)
    {
        long requirementID = Convert.ToInt64(grdResult.DataKeys[myRow.RowIndex].Values[0]);
        int innerStatus = Convert.ToInt32(grdResult.DataKeys[myRow.RowIndex].Values[4]);

        var tblRequirements = (dsRequirements.RequirementsDataTable)ViewState["RequirementsForChange"];
        var tmpRow = tblRequirements.NewRequirementsRow();

        if (isChecked)
        {
            if (Convert.ToInt32(ViewState["CurrentInnerStatusForChange"]) == 0) // first sign
            {
                ViewState["RequirementsQtyForChange"] = 1;
                ViewState["CurrentInnerStatusForChange"] = innerStatus;

                tmpRow.RequirementID = requirementID;
                tblRequirements.AddRequirementsRow(tmpRow);

                GetInnerStatuses(requirementID);
            }
            else
            {
                if (innerStatus == Convert.ToInt32(ViewState["CurrentInnerStatusForChange"]))
                {
                    int reqQty = Convert.ToInt32(ViewState["RequirementsQtyForChange"]) + 1;
                    ViewState["RequirementsQtyForChange"] = reqQty;

                    tmpRow.RequirementID = requirementID;
                    tblRequirements.AddRequirementsRow(tmpRow);
                }
                else
                {
                    // not suitable for change: do not select
                    // NOTE: caller should ensure the UI checkbox reflects this (set back to false)
                    // Here we do nothing to tblRequirements / viewstate
                    var chk = (CheckBox)myRow.FindControl("chkSign");
                    if (chk != null) chk.Checked = false;
                }
            }
        }
        else
        {
            if (Convert.ToInt32(ViewState["CurrentInnerStatusForChange"]) != 0)
            {
                int reqQty = Convert.ToInt32(ViewState["RequirementsQtyForChange"]) - 1;
                ViewState["RequirementsQtyForChange"] = reqQty;

                if (reqQty == 0) // last requirement
                {
                    ViewState["CurrentInnerStatusForChange"] = 0;
                    inpSubInnerStatus.Items.Clear();
                    lblSubInnerStatus.Enabled = false;
                    inpSubInnerStatus.Enabled = false;
                }

                for (int i = 0; i < tblRequirements.Rows.Count; i++)
                {
                    if (Convert.ToInt64(tblRequirements.Rows[i]["RequirementID"]) == requirementID)
                    {
                        tblRequirements.Rows[i].Delete();
                        break;
                    }
                }
            }
        }

        ViewState["RequirementsForChange"] = tblRequirements;
    }



    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        var headerCheckBox = (CheckBox)sender;
        foreach (GridViewRow row in grdResult.Rows)
        {
            if (row.RowType != DataControlRowType.DataRow) continue;

            var chk = (CheckBox)row.FindControl("chkSign");
            if (chk == null || !chk.Enabled) continue;

            // Set UI first (so if rule rejects selection, we’ll flip it back in ApplyRowSelection)
            chk.Checked = headerCheckBox.Checked;

            // Apply the exact same business logic and ViewState updates
            ApplyRowSelection(row, headerCheckBox.Checked);
        }
    }


    protected void chkSign_CheckedChanged(object sender, EventArgs e)
    {
        var tmpCheck = (CheckBox)sender;
        var myRow = (GridViewRow)tmpCheck.NamingContainer; // safer than Parent.Parent
        ApplyRowSelection(myRow, tmpCheck.Checked);
    }


    private void GetInnerStatuses(long RequirementID)
    {
        blRequirements objblRequirements = new blRequirements();
        string MosadType = int.Parse(Session["MosadType"].ToString()) == 1 ? "מ" : "ב";
        BindDataUtils.BuildComboBoxWithOption(objblRequirements.GetInnerStatusesForRequirement(RequirementID, MosadType).Tables[0], inpSubInnerStatus, "ToInnerStatus", "ToStatusDesc", "ToStatusDesc", "", "בחר מצב");
        if (inpSubInnerStatus.Items.Count > 1)
        {
            lblSubInnerStatus.Enabled = true;
            inpSubInnerStatus.Enabled = true;
        }
        else
        {
            lblSubInnerStatus.Enabled = false;
            inpSubInnerStatus.Enabled = false;
        }
    }
    protected void lblSubInnerStatus_Click(object sender, EventArgs e)
    {
        if (inpSubInnerStatus.SelectedIndex > 0)
        {
            if ((int.Parse(inpSubInnerStatus.SelectedValue) == 100 || int.Parse(inpSubInnerStatus.SelectedValue) == 103) && int.Parse(ViewState["RequestStatus"].ToString()) == 6)
            {
                try
                {
                    inpSubInnerStatus.SelectedIndex = 0;
                    //ViewState["InnerStatus"] = ViewState["CurrentInnerStatus"];
                    //inpChangeInnerStatus.Items.FindByValue(CurrentInnerStatus.ToString()).Selected = true;
                }
                catch
                {

                }
                ViewMessage();
                lblMessage.Text = "בקשה מעוכבת בשל טופס שגוי. לא ניתן להעביר לגורם המבקש";
            }
            else
            {
                blRequirements objblRequirements = new blRequirements();
                DataView vResult = new DataView(objblRequirements.GetRequirementsListForRequest(long.Parse(ViewState["RequestID"].ToString())).Tables[0]);

                dsRequirements.RequirementsDataTable tblRequirements = (dsRequirements.RequirementsDataTable)ViewState["RequirementsForChange"];
                string RequirementsXML = "<Requirements>";
                string RequirementsList = "";
                int CurrentInnnerStatus = int.Parse(inpSubInnerStatus.SelectedValue);
                foreach (dsRequirements.RequirementsRow myRow in tblRequirements.Rows)
                {
                    if ((CurrentInnnerStatus == 8 || CurrentInnnerStatus == 16 || CurrentInnnerStatus == 25) && int.Parse(Session["MosadType"].ToString()) == 2) // for hospital file not exists change taarif 
                    {
                        vResult.RowFilter = "RequirementID=" + myRow.RequirementID;
                        if (vResult.Count > 0)
                        {

                            UpdateTaarif(long.Parse(vResult[0]["RequirementID"].ToString()), int.Parse(vResult[0]["PageQty"].ToString()), int.Parse(vResult[0]["UrgenTaarifType"].ToString()), 51004, decimal.Parse(vResult[0]["PagesCost"].ToString()), 0);
                        }
                    }
                    RequirementsList += "<Requirement RequirementID=\"" + myRow.RequirementID.ToString() + "\"/>";

                }
                if (RequirementsList.Length > 0)
                {
                    RequirementsXML += RequirementsList + "</Requirements>";
                    blRequirements objBL = new blRequirements();
                    objBL.ChangeRequirementListStatus(RequirementsXML, int.Parse(inpSubInnerStatus.SelectedValue), Session["UserName"].ToString());
                }
                tblRequirements.Clear();
                ViewState["RequirementsForChange"] = tblRequirements;
                ViewState["CurrentInnerStatusForChange"] = 0;
                ViewState["RequirementsQtyForChange"] = 0;
                GetData();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "RefreshFather", "RefreshRequest();", true);
            }
        }
        else
        {
            lblMessage.Text = "בחר סטטוס פנימי לשינוי";
            divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
        }
    }


    protected void txtPageQty_TextChanged(object sender, EventArgs e)
    {
        TextBox tmpText = (TextBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpText.Parent.Parent;
        int PageQty = 0, DiskQty = 0;
        if (grdResult.DataKeys[tmpRow.RowIndex].Values[6].ToString().Equals("51014"))   // check if disk 
        {
            PageQty = 0;
            DiskQty = int.Parse(tmpText.Text);
        }
        else   //if pages
        {
            PageQty = int.Parse(tmpText.Text);
            DiskQty = 0;
        }
        if (Utils.isInteger(tmpText.Text))
        {
            CalulateTarif(PageQty, tmpRow.RowIndex, DiskQty);
            GetData();
        }
        else
        {
            tmpText.Text = "0";
        }
    }
    private void CalulateTarif(int PageQtyParam, int RowIndex, int DiskQtyParam)
    {

        int PageQty = PageQtyParam;
        int DiskQty = DiskQtyParam;
        decimal PagesCost = 0;

        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        DataView vTarifsToCheck = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);
        DataView vTarifsException = new DataView((DataTable)HttpContext.Current.Cache["tarifsExceptions"]);

        decimal UrgenTaarifMekadem = 1;
        vTarifs.RowFilter = "taariftype=" + grdResult.DataKeys[RowIndex].Values[7].ToString();
        if (vTarifs.Count > 0)
        {
            UrgenTaarifMekadem = decimal.Parse(vTarifs[0]["MekademTaarif"].ToString());

        }




        int TarifCode = int.Parse(grdResult.DataKeys[RowIndex].Values[6].ToString());
        decimal TotalPaymentCost = 0;
        blRequirements objRequirements = new blRequirements();
        DataSet dsResult = objRequirements.GetRequirementGeneralProperites(0, long.Parse(grdResult.DataKeys[RowIndex].Values[1].ToString()));

        int ZakautCodeTaarif = int.Parse(dsResult.Tables[0].Rows[0]["ManualZakautCode"].ToString());

        int TaarifToCheck = int.Parse(ViewState["BasicTaarifType"].ToString()) > 0 ? int.Parse(ViewState["BasicTaarifType"].ToString()) : TarifCode;
        DataView vTaarifToCheck = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifsToCheck, dsResult.Tables[0].Rows[0]["RequestSignDate"].ToString(), TaarifToCheck, int.Parse(ViewState["GeneralMosad"].ToString()), ZakautCodeTaarif, int.Parse(ViewState["GeneralMosadMF"].ToString()), int.Parse(ViewState["GoremMeshalem"].ToString()));
        int ToPageNumber = 0;

        DataView vResult = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifs, dsResult.Tables[0].Rows[0]["RequestSignDate"].ToString(), TarifCode, int.Parse(ViewState["GeneralMosad"].ToString()), ZakautCodeTaarif, int.Parse(ViewState["GeneralMosadMF"].ToString()), int.Parse(ViewState["GoremMeshalem"].ToString()));
        if (vResult.Count > 0)
        {
            if (vTaarifToCheck.Count > 0)
                ToPageNumber = int.Parse(vTaarifToCheck[0]["ToPageNumber"].ToString());
            else
                ToPageNumber = int.Parse(vResult[0]["ToPageNumber"].ToString());

            TotalPaymentCost = decimal.Parse(vResult[0]["TotalCost"].ToString()) * UrgenTaarifMekadem;
            vTarifsException.RowFilter = "TaarifCode=" + grdResult.DataKeys[RowIndex].Values[6].ToString() + " and Mosad=" + ViewState["GeneralMosad"].ToString() + " and RequesterCode=" + ViewState["RequesterCode"].ToString();
            if (vTarifsException.Count > 0)   // if has exceptional taarif
            {
                ViewState["isExceptionalTaarif"] = true;
                TotalPaymentCost = decimal.Parse(vTarifsException[0]["TotalCostExceptional"].ToString());

            }
            else

            if (int.Parse(Session["MosadType"].ToString()) == 2) // hospitals
            {
                if (TaarifToCheck > 0 && TaarifToCheck != int.Parse(grdResult.DataKeys[RowIndex].Values[6].ToString()) && !grdResult.DataKeys[RowIndex].Values[6].ToString().Equals("51014"))  // not basic requirement and not disks
                {
                    TotalPaymentCost = 0;
                }
            }
            int pageNumbers = PageQty;


            if (int.Parse(Session["MosadType"].ToString()) == 2) // hospitals
            {
                //int NewTotalPages = int.Parse(ViewState["TotalRequestPages"].ToString()) - int.Parse(grdResult.DataKeys[RowIndex].Values[9].ToString());
                //if (NewTotalPages + pageNumbers >= ToPageNumber)
                //{
                //    if (NewTotalPages >= ToPageNumber)
                //        // pageNumbers = pageNumbers;// -int.Parse(vResult[0]["ToPageNumber"].ToString());
                //        TotalPaymentCost = TotalPaymentCost + pageNumbers * decimal.Parse(vResult[0]["OverPageCost"].ToString());
                //    else
                //        TotalPaymentCost = TotalPaymentCost + (pageNumbers - (ToPageNumber - NewTotalPages)) * decimal.Parse(vResult[0]["OverPageCost"].ToString());

                //}
            }
            else  // mahozot
            {

                if (pageNumbers > int.Parse(vResult[0]["ToPageNumber"].ToString()))
                {
                    pageNumbers = pageNumbers - int.Parse(vResult[0]["ToPageNumber"].ToString());
                    PagesCost = pageNumbers * decimal.Parse(vResult[0]["OverPageCost"].ToString());
                }
            }
            // disk cost
            if (DiskQty > 0)
            {
                TotalPaymentCost = DiskQty * TotalPaymentCost;
            }
            else if (TarifCode == 51014)   // if disk 
                TotalPaymentCost = 0;

        }

        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();


        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.PaymentType = TarifCode;

        RequirementsRow.MainTarifCost = TotalPaymentCost;
        RequirementsRow.PagesCost = PagesCost;
        RequirementsRow.PageQty = PageQtyParam;
        RequirementsRow.DiskQty = DiskQtyParam;
        RequirementsRow.UrgenTaarifType = int.Parse(grdResult.DataKeys[RowIndex].Values[7].ToString());
        RequirementsRow.RequirementID = long.Parse(grdResult.DataKeys[RowIndex].Values[0].ToString());
        if (RequirementsRow.PaymentType == 51014 && RequirementsRow.DiskQty > 0)   //disks 
        {
            RequirementsRow.DiskBasicTaarifCost = RequirementsRow.MainTarifCost / RequirementsRow.DiskQty;
        }
        else
            RequirementsRow.DiskBasicTaarifCost = 0;


        blRequirements objRequirement = new blRequirements();
        objRequirement.UpdateRequirementTaarif(RequirementsRow);




    }
    protected void btnEndThreatment_Click(object sender, EventArgs e)
    {
        blRequests objblRequests = new blRequests();
        objblRequests.UpdateEndTreatmentComment(long.Parse(ViewState["RequestID"].ToString()), inpEndTreatmentComments.Text);
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters;
        tblLetters = objblSysTablesGeneral.GetLettersForAction(btnEndThreatment.ID.Replace("btn", "").Trim()).Tables[0];
        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "RequestID=" + ViewState["RequestID"].ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "openEndLetter", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
        }
    }

    public void UpdateTaarif(long RequiremntID, int PageQty, int Urgency, int Taarif, decimal PagesCost, decimal BasicCost)
    {


        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

        blRequirements objRequirements = new blRequirements();
        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.PaymentType = Taarif;



        RequirementsRow.MainTarifCost = BasicCost;
        RequirementsRow.PageQty = PageQty;
        RequirementsRow.UrgenTaarifType = Urgency;
        RequirementsRow.RequirementID = RequiremntID;
        RequirementsRow.isExceptionalTaarif = (byte)0;
        RequirementsRow.PagesCost = PagesCost;
        blRequirements objRequirement = new blRequirements();
        objRequirement.UpdateRequirementTaarif(RequirementsRow);


    }

    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }

    protected void btnReceiveDataConfirm_Click(object sender, EventArgs e)
    {
        lblReceiveDataError.Text = "";
        bool isSuccess = true;
        if (Utils.isInteger(inpPagesQty.Text))
        {
            if (int.Parse(inpPagesQty.Text) > 0)
            {
                blRequests objblRequests = new blRequests();
                objblRequests.UpdateReceiveDataConfirm(long.Parse(ViewState["RequestID"].ToString()), inpReceiveDataConfirm.Text, int.Parse(inpPagesQty.Text));
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable tblLetters;
                tblLetters = objblSysTablesGeneral.GetLettersForAction(btnReceiveDataConfirm.ID.Replace("btn", "").Trim()).Tables[0];
                if (tblLetters.Rows.Count > 0)
                {
                    string ParamList = "RequestID=" + ViewState["RequestID"].ToString();
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "openEndLetter", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "') ; RefreshRequest();", true);
                }
                divReceiveDataConfirm.Attributes["style"] = "position:absolute;width:520px;height:130px;display:none; right: 450px; top:350px";
            }
            else
                isSuccess = false;
        }
        else
            isSuccess = false;
        if (!isSuccess)
        {
            lblReceiveDataError.Text = "חובה להזין מספר דפים.";
            divReceiveDataConfirm.Attributes["style"] = "position:absolute;width:520px;height:130px;display:inline; right: 450px; top:350px";
        }

    }

    public void HideControls()
    {
        tblCreateLinks.Visible = false;
        //btnEndThreatment.Visible = false;
        btnOpenEndTreatmentLetter.Visible = false;
        lblSubInnerStatus.Visible = false;
        inpSubInnerStatus.Visible = false;
        foreach (GridViewRow gridRow in grdResult.Rows)
        {
            TextBox txtPages = (TextBox)gridRow.FindControl("txtPageQty");
            CheckBox chkTmp = (CheckBox)gridRow.FindControl("chkSign");
            if (txtPages != null)
                txtPages.Enabled = false;
            if (chkTmp != null)
                chkTmp.Enabled = false;
        }

    }
    private void SetRequirementPanelForBLOrders()
    {

        if (int.Parse(ViewState["OrderNumber"].ToString()) > 0)  //  form BL order
        {
            divScroll.Attributes["style"] = "width:100%;overflow-y:scroll;height:160px;vertical-align:top";
            BLOrderRowsListPanel.Visible = true;
            BLOrderRowsListPanel.FormInit(int.Parse(ViewState["OrderNumber"].ToString()), long.Parse(ViewState["RequestID"].ToString()));
        }
        else
        {
            BLOrderRowsListPanel.Visible = false;
            divScroll.Attributes["style"] = "width:100%;overflow-y:scroll;height:300px;vertical-align:top";
        }

    }
    protected void SetOrderRowFilter(object sender, EventArgs e)
    {
        ViewState["OrderRowID"] = BLOrderRowsListPanel.GetCurrentOrderRowID();
        SetLinks(true);
        GetData();
    }


    //<!--<asp:BoundField DataField = "FileTypeDesc" HeaderText="סוג תיק" 
    //                   SortExpression="FileTypeDesc" >
    //                <HeaderStyle HorizontalAlign = "Right" ForeColor=White/>
    //                   <ItemStyle CssClass = "MapFather" HorizontalAlign="Right" Width=140px  />
    //               </asp:BoundField >-->



    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType != DataControlRowType.DataRow)
            return;
        HyperLink lnkViewMedInfo = (HyperLink)e.Row.FindControl("lnkViewMedInfoFromOT");
        Label lblFileTypeDesc = (Label)e.Row.FindControl("lblFileTypeDesc");
        if (lnkViewMedInfo != null)
        {
            if ((bool)ViewState["AllowViewMedInfoFromOT"] && int.Parse(grdResult.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString()) > 0 && int.Parse(grdResult.DataKeys[e.Row.RowIndex].Values["Status"].ToString()) == 1)   //  open requirement only 
            {
                lnkViewMedInfo.Visible = true;
                lblFileTypeDesc.Visible = false;
                lnkViewMedInfo.NavigateUrl = "javascript:OpenLetterFromOTService('" + grdResult.DataKeys[e.Row.RowIndex].Values["OTFileName"].ToString() + "'," + grdResult.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString() + ",4);";

            }
        }
        int hasLetters = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "HasLetters"));
        HyperLink lnkLetterHistory = (HyperLink)e.Row.FindControl("lnkLetterHistory");
        Label lblNoLetterHistory = (Label)e.Row.FindControl("lblNoLetterHistory");
        string RequirementID=string.Empty;
        if (lnkLetterHistory != null && lblNoLetterHistory != null)
        {
            RequirementID = DataBinder.Eval(e.Row.DataItem, "RequirementID").ToString();
            lnkLetterHistory.Visible = (hasLetters == 1);
            lblNoLetterHistory.Visible = (hasLetters == 0);
        }

        //צרופות        
        LinkButton lnkAttachments = (LinkButton)e.Row.FindControl("tblLnkAttachments");
        Label lblNoAttachments = (Label)e.Row.FindControl("tblLblNoAttachments");

        IPdfAutoAttachConfig config = new PdfAutoAttachWebConfigReader();

        if (lnkAttachments != null && lblNoAttachments != null)
        {            
            string baseUrl = config.GetReadOpenTextFile();

            insertLog(string.Format("baseUrl: {0}", baseUrl));

            object otGuidObj = DataBinder.Eval(e.Row.DataItem, "OT_GUID");
            string OT_GUID = otGuidObj == DBNull.Value ? "" : otGuidObj.ToString();

            insertLog(string.Format("OT_GUID: {0}, RequirementID: {1}", OT_GUID, RequirementID));

            bool hasAttachments = !string.IsNullOrWhiteSpace(OT_GUID) && OT_GUID != "0";           

            lnkAttachments.Visible = hasAttachments;
            lblNoAttachments.Visible = !hasAttachments;
        }
    }

    #region log
    private void insertLog(string msg, long ClientId = 0)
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
}
