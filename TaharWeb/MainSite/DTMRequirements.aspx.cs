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

[assembly: log4net.Config.XmlConfigurator(Watch = true)]

public partial class MainSite_DTMRequirements : System.Web.UI.Page
{    
    protected void Page_Load(object sender, EventArgs e)
    {
        //this.DTMPaymentsInfo1.OnUpdateClinicBill += new EventHandler(DTMPaymentsInfo_GetPayments);
        this.DTMPaymentsCanceled1.OnPaymentsCanceledPageIndexChanging += new EventHandler(DTMPaymentsCanceled_Show);
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        SessionCheck();

        if (!IsPostBack)
            FormInit();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 7, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        divLetters.Visible = false;
        if (Request["DTMCode"] != null)
        {
            ViewState["SortOrder"] = "RequirementID desc";
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            ViewState["UserName"] = Session["UserName"].ToString();
            ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
            ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
            ViewState["DTMCode"] = Request["DTMCode"];
            ViewState["StatusCode"] = 0;
            dsNipukMerukaz.NipukMerukazDataTable tblTemp = new dsNipukMerukaz.NipukMerukazDataTable();
            ViewState["tblRequirements"] = tblTemp;
            dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = new dsNipukMerukaz.NipukMerukazDataTable();
            ViewState["tblRequirementsExclude"] = tblTempExclude;
            trNoRowsMesage.Visible = false;
            blSysTablesGeneral objSysTablesGeneral = new blSysTablesGeneral();
            ViewState["tblSugDeleteReasons"] = objSysTablesGeneral.GetSugDeleteReasons().Tables[0];
          

            inpSugDeleteReasons.DataSource = (DataTable)ViewState["tblSugDeleteReasons"];
            inpSugDeleteReasons.DataValueField = "DeleteReasonCode";
            inpSugDeleteReasons.DataTextField = "DeleteReasonDesc";
            btnYesLogicalDelete.Enabled = false;
            inpSugDeleteReasons.DataBind();
            ctrRequirementAutoChangeStatus.SetDTMCode(int.Parse(ViewState["DTMCode"].ToString()));
            GetDTMData();
            PaymentPanel.SetDTMID(long.Parse(ViewState["DTMCode"].ToString()));
            btnDeleteLogicalRequirement.Disabled = true;
            btnRemoveFromDTM.Enabled = false; 
            lblWarrning.Visible= int.Parse(Session["isLogicalMosad"].ToString()) == 0;
            if (Request["fromReq"] != null)
                btnExit.OnClientClick = "ExitWinFromRequirement()";

            
        
        }
        else
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent();", true);
        if (int.Parse(Session["isLogicalMosad"].ToString()) == 0)
        {

            divPayments.Attributes["Style"] = "display:none";

            if (Request["DTMStatus"] != null && Request["DTMStatus"].ToString() == "3")
            {
                divPayments.Attributes["Style"] = "display:inline";
            }
        }
        PaymentPanel.CheckPaymentFields();
        if (int.Parse(Session["isLogicalMosad"].ToString()) == 1)  //  for mor 
        {
            CheckUserRights();
        }
    }

    public void CheckUserRights()
    {
        blSecurity objblSecurity = new blSecurity();
        btnDelete.Visible = objblSecurity.IsObjectPermittedForUser(btnDelete.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();

    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdResult, e.SortExpression, ViewState["SortOrder"].ToString());
        SetDataOnGrid();
    }
    private void GetDTMData()
    {
        int DTMCode = int.Parse(ViewState["DTMCode"].ToString());
                
        blRequirements objblRequests = new blRequirements();
        DataSet dsResult = objblRequests.GetRequirementsListForDTM(DTMCode);
        GetLettersHistory();
        inpRequester.Text = dsResult.Tables[0].Rows[0]["RequesterName"].ToString();
        inpDtm.Text = dsResult.Tables[0].Rows[0]["DTMNumberMosad"].ToString();        
        inpStatus.Text = dsResult.Tables[0].Rows[0]["DTMStatusDesc"].ToString();
        inpDTMType.Text = dsResult.Tables[0].Rows[0]["PaymentSug"].ToString();
        inpCreateDate.Text = DateTime.Parse(dsResult.Tables[0].Rows[0]["DTMDevelopeDate"].ToString()).ToString("dd/MM/yyyy");
        inpRequrementQty.Text = dsResult.Tables[0].Rows[0]["RequrementQty"].ToString();
        inpFileTypeQty.Text = dsResult.Tables[0].Rows[0]["RequestedFilesQty"].ToString();

        inpPhoneNumber.Text = dsResult.Tables[0].Rows[0]["Phone1Full"].ToString();
        inpMobilePhone.Text = dsResult.Tables[0].Rows[0]["Phone2Full"].ToString();
        

        ViewState["DTMTypeCode"] = dsResult.Tables[0].Rows[0]["DTMType"].ToString();
        ViewState["DTMisChanged"] = dsResult.Tables[0].Rows[0]["isChanged"].ToString(); 
        ViewState["StatusCode"] = dsResult.Tables[0].Rows[0]["DTMStatus"].ToString();
        ViewState["RequesterRowID"] = dsResult.Tables[0].Rows[0]["RequesterRowID"].ToString();
        ViewState["RequirementsResult"] = dsResult.Tables[1];
        ViewState["PayRequesterName"] = dsResult.Tables[0].Rows[0]["PayRequesterName"].ToString();
        ViewState["RequestID"] = dsResult.Tables[0].Rows[0]["RequestID"].ToString();


        //  add comment to DTM 
        if (ViewState["DTMTypeCode"].ToString().Equals("1"))  //  simple pay requieremnt
        {
            inpComments.Text = dsResult.Tables[0].Rows[0]["GeneralComment"].ToString();
        }
        else
        {
            trDTmGeneralComment.Visible = false;
        }

        if (int.Parse(dsResult.Tables[0].Rows[0]["DTmStatus"].ToString()) == 5)
        {
            trNoRowsMesage.Visible = false;
            trCanceledDTM.Visible = true;
            btnAutoCloseReq.Visible = false;
            if (dsResult.Tables[2].Rows.Count > 0)
            {
                inpCancelReason.Text = dsResult.Tables[2].Rows[0]["ReasonDesc"].ToString();
                inpUserName.Text = dsResult.Tables[2].Rows[0]["UserFullName"].ToString();
                inpCancelDate.Text = dsResult.Tables[2].Rows[0]["CancelDate"].ToString();
                inpCancelComments.Text = dsResult.Tables[2].Rows[0]["CancelComments"].ToString();
            }
            btnUpdateComment.Visible = false;
            inpComments.Attributes["readonly"] = "readonly";
        }
        else
            trCanceledDTM.Visible = false;


        SetDataOnGrid();
        divPayments.Attributes["style"] = "display:inline";
        divblank.Visible = false;
        
        if (int.Parse(ViewState["StatusCode"].ToString()) == 3) //payed
        {
            btnDTMReminder.Visible = false;
            btnNonEqual.Visible = false;
            btnRepeatSend.Visible = false;
            btnSendDTmUpdated.Visible = false;
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
            btnDelete.Visible = false;
            btnDeleteLogicalRequirement.Visible = false;
            btnRemoveFromDTM.Visible = false;
            btnAutoCloseReq.Visible = false;
            btnUpdateComment.Visible = false;
            inpComments.Attributes["readonly"] = "readonly";
        }
        else if (int.Parse(ViewState["StatusCode"].ToString()) == 6) //wait for reminder
        {
            btnNonEqual.Visible = false;
            btnRepeatSend.Visible = false;
            btnSendDTmUpdated.Visible = false;
           // divPayments.Attributes["style"] = "display:none";
            //divblank.Visible = true;
            btnDTMReminder.Visible = true;
            btnDeleteLogicalRequirement.Visible = true;
            btnRemoveFromDTM.Visible = true;
           
        }

        if ( int.Parse(Session["isLogicalMosad"].ToString())==1)
        {
              divblank.Visible = true;
            divPayments.Attributes["style"] = "display:none";
        }

        btnSendDTmUpdated.Visible = true;// int.Parse(ViewState["DTMisChanged"].ToString()) == 1;
        //if (grdResult.Rows.Count > 0)
        //{
        //    CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        //    chkAll.Checked = true;
        //    GridManipulationSetCheckForConfirm(chkAll.Checked);
        //}
        DTMPaymentsInfo1.GetPayments( int.Parse(ViewState["DTMCode"].ToString()));
        DTMPaymentsCanceled1.GetPayments(int.Parse(ViewState["DTMCode"].ToString()));


        int AutoCloseStatus = 0, ChangeToAutoStatus = 0;
        int.TryParse(dsResult.Tables[0].Rows[0]["CloseStatus"].ToString(), out AutoCloseStatus);
        int.TryParse(dsResult.Tables[0].Rows[0]["ChangeToAutoStatus"].ToString(), out ChangeToAutoStatus);
        ctrRequirementAutoChangeStatus.SetDefaultIFExists(AutoCloseStatus, ChangeToAutoStatus);
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)ViewState["RequirementsResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            trTotalRow.Visible = true;
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = false;
            GridManipulationSetCheckForConfirm();
            btnPrint.Visible = false;
            btnDTMReminder.Visible = false;
            //if (grdResult.Rows.Count == 1)   // only one requirement
            //{
            //    btnDeleteLogicalRequirement.Visible = false;
               
            //}
        }
        else
        {
            trTotalRow.Visible = false;
            lblSearchResult.Text = "לא נמצאו דרישות לדת''ם";
            trNoRowsMesage.Visible =! trCanceledDTM.Visible;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            btnPrint.Visible = false;
            btnDTMReminder.Visible = false;
        }

        //int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
        //if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
        //    PageNumber++;
        //ViewState["TotalPageQty"] = PageNumber;

        ////PAGE NUMBERING
        //int PageSize = int.Parse(ViewState["PagesinList"].ToString());

        //int FromPage = PageSize * ((grdResult.PageIndex) / PageSize);
        //int ToPage = PageSize + PageSize * ((grdResult.PageIndex) / PageSize); ;
        //if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
        //    ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        //if (grdResult.PageIndex > 0)
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        //if (grdResult.PageIndex > 0)
        //{
        //    if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex == FromPage) //first page in set 
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
        //    else
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        //}
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        //for (int i = FromPage; i < ToPage; i++)
        //{
        //    int RealPage = i + 1;
        //    if (grdResult.PageIndex == i)
        //        ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        //    else
        //        ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        //}

        //if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        //{
        //    if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex > FromPage)
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
        //    else
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        //}
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        //if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        //    ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



        ////set text for paging 
        //int CurrentPage = grdResult.PageIndex + 1;
        //lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }
    protected void btnPaging_Click(object sender, EventArgs e)
    {
        int CurrentPage = int.Parse(hidPageCode.Value);
        if (CurrentPage < 0)
            grdResult.PageIndex = 0;
        else if (CurrentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            grdResult.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["PagesinList"].ToString());
        else
        {
            if (grdResult.PageIndex - CurrentPage == int.Parse(ViewState["PagesinList"].ToString())) //change page 
                grdResult.PageIndex--;
            else
                grdResult.PageIndex = CurrentPage;
        }

        SetDataOnGrid();
    }
    protected void chkisAllChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkAll = (CheckBox)sender;
        GridManipulationSetCheckForConfirm(chkAll.Checked);
        if (int.Parse(Session["isLogicalMosad"].ToString()) == 0)
        {
            divPayments.Attributes["Style"] = chkAll.Checked ? "display:inline" : "display:none";
        }
    }
    private void GridManipulationSetCheckForConfirm(bool isAllChecked)
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirementsExclude"];
        decimal TotalSum = 0;
        tblTemp.Rows.Clear();
        tblTempExclude.Clear();
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            int DTMNumber = 0;
            int.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[8].ToString(), out DTMNumber);
            if (isAllChecked )//&& grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Trim().Length == 0)
            {                
                chkTemp.Checked = true;
                tblTemp.AddNipukMerukazRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[4].ToString()), DTMNumber);
                TotalSum += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString());
            }
            else
            {
                tblTempExclude.AddNipukMerukazRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[4].ToString()), DTMNumber);
            }
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblRequirements"] = tblTemp;
        ViewState["tblRequirementsExclude"] = tblTempExclude;
        btnDeleteLogicalRequirement.Disabled = !isAllChecked;
        btnRemoveFromDTM.Enabled = isAllChecked;

        GridManipulationSetCheckForConfirm();
    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];

        foreach (GridViewRow myRow in grdResult.Rows)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = Row.Length > 0;
        }
        CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        chkAll.Checked = tblTemp.Rows.Count == grdResult.Rows.Count;
        if (int.Parse(Session["isLogicalMosad"].ToString()) == 0)
        {
            divPayments.Attributes["Style"] = tblTemp.Rows.Count == grdResult.Rows.Count ? "display:inline" : "display:none";
        }
        
    }
    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirementsExclude"];
        decimal TotalSum = 0;
        decimal.TryParse(txtTotalSum.Text,out TotalSum);
        bool isPayed=false;
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[8].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString()), DTMNumber);
                TotalSum += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
            }
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTempExclude.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    break;
                }
            }
            isPayed=grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString().Equals("1");
        }
        else
        {
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    TotalSum -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                    int DTMNumber = 0;
                    int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[8].ToString(), out DTMNumber);
                    tblTempExclude.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString()), DTMNumber);
                    break;
                }
            }
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblRequirements"] = tblTemp;
        ViewState["tblRequirementsExclude"] = tblTempExclude;
        btnDeleteLogicalRequirement.Disabled = tblTemp.Rows.Count == 0 || isPayed;
        btnRemoveFromDTM.Enabled = tblTemp.Rows.Count> 0 && !isPayed;
        GridManipulationSetCheckForConfirm();
    }
    protected void btnCreateDTM_Click(object sender, EventArgs e)
    {


    }
    protected void btnRepeatSend_Click(object sender, EventArgs e)
    {
        long ItemID = long.Parse(ViewState["DTMCode"].ToString());
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetMerukazLettersHistoryForItem(ItemID, 2).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            long OT_GUID = 0;
            long.TryParse(tblResult.Rows[0]["OT_GUID"].ToString(), out OT_GUID);
            if (OT_GUID == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterMerukazimFromHistory(" + ViewState["DTMCode"].ToString() + ",2)", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterFromOTService('" + tblResult.Rows[0]["LetterFileName"].ToString() + "'," + OT_GUID + ",2)", true);
            }
        }
        
        
    }
    protected void btnDTMReminder_Click(object sender, EventArgs e)
    {
        DataTable tblResult = (DataTable)ViewState["RequirementsResult"];

        string RequirementsIncludedXML = "<Requirements>";

        blRequirements objblRequirements = new blRequirements();
        objblRequirements.ChangeDTMStatus(int.Parse(ViewState["DTMCode"].ToString()), 2, ViewState["UserName"].ToString());
        foreach (DataRow myRow in tblResult.Rows)
        {
            RequirementsIncludedXML += "<Requirement RequirementID='" + myRow["RequirementID"].ToString() + "' />";
        }

        RequirementsIncludedXML += "</Requirements>";

        long MerukazID;
        MerukazID = objblRequirements.CreatePayReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML);


        if (MerukazID > 0)
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters;
            tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderSingle").Tables[0];

            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "PayReminderMerukazID=" + MerukazID;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }
    }
    protected void btnPayment_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = "<Requirements>", RequirementsExcludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirementsExclude"];
        foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
        {
            RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
        }
        foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTempExclude.Rows)
        {
            RequirementsExcludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
        }

        RequirementsIncludedXML += "</Requirements>";
        RequirementsExcludedXML += "</Requirements>";


        blRequirements objblRequirements = new blRequirements();

        if (tblTempExclude.Rows.Count > 0)
        {
            btnExit.OnClientClick = "RefreshParent()";
            blRequirements objRequirements = new blRequirements();
            long MerukazID;
            MerukazID = objRequirements.CreateDTM(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsExcludedXML, int.Parse(ViewState["RequesterRowID"].ToString()), 2);
            if (MerukazID > 0)
            {
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTM").Tables[0];
                if (tblLetters.Rows.Count > 0)
                {
                    string ParamList = "DTMCode=" + MerukazID;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
                }
            }
        }
        objblRequirements.CreatePaymentForSingleDTM(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML, long.Parse(ViewState["DTMCode"].ToString()));
        tblTemp.Rows.Clear();
        tblTempExclude.Rows.Clear();
        ViewState["tblRequirements"] = tblTemp;
        ViewState["tblRequirementsExclude"] = tblTempExclude;
        GetDTMData();


    }
    protected void btnNonEqual_Click(object sender, EventArgs e)
    {

    }

    protected void btnSendDTmUpdated_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        blRequirements objDTM = new blRequirements();
        objDTM.UpdateDTMTotal(int.Parse(ViewState["DTMCode"].ToString()), ViewState["UserName"].ToString());
       
        DataTable tblLetters;
        if (int.Parse(ViewState["DTMTypeCode"].ToString()) == 1)  //  regular payment
        {
            if (ViewState["PayRequesterName"].ToString().Trim().Length > 0)    //  for court payment
                tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestCourt").Tables[0];
            else
                if (int.Parse(Session["MosadType"].ToString()) == 1)
                {
                    if (Session["isLogicalMosad"].ToString().Equals("0"))
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequest").Tables[0];
                    else
                    {
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestMor").Tables[0];
                        long RequestID = objDTM.GetFirstRequestIDbyDTM(long.Parse(ViewState["DTMCode"].ToString()));
                        if(RequestID>0)
                            Session["RequestIDUpdateDTmMor"] =  RequestID;
                    }

                }
                else
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("PayRequestHosp").Tables[0];
            if (tblLetters.Rows.Count > 0)
            {
                //Session["CurrentDTMCode"] = inpDtm.Text;
                //string ParamList = "RequestID=" + ViewState["RequestID"].ToString() + ";requesterid=" + ViewState["RequesterRowID"].ToString() + ";DTMCode=" + inpDtm.Text; // +"&Unitmail=" + RequirementInfo.GetUnitMail();
                string ParamList = "DTMCode=" + ViewState["DTMCode"].ToString();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "'); ", true);
            }
        }
        else
        {
            if (int.Parse(Session["MosadType"].ToString()) == 1)
            {
                if (Session["isLogicalMosad"].ToString().Equals("0"))
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTM").Tables[0];
                else
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTMMor").Tables[0];
            }
            else
                tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTMHosp").Tables[0];
            blRequirements objblrequirements = new blRequirements();
            objblrequirements.DTmResetisChangedFlag(int.Parse(ViewState["DTMCode"].ToString()));

            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "DTMCode=" + ViewState["DTMCode"].ToString();
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }
        //if (int.Parse(Session["MosadType"].ToString()) == 1)
        //{
        //    if (Session["isLogicalMosad"].ToString().Equals("0"))
        //        tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTM").Tables[0];
        //    else
        //        tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTMMor").Tables[0];
        //}
        //else
        //    tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTMHosp").Tables[0];
        //blRequirements objblrequirements = new blRequirements();
        //objblrequirements.DTmResetisChangedFlag(int.Parse(ViewState["DTMCode"].ToString()));

        //if (tblLetters.Rows.Count > 0)
        //{
        //    string ParamList = "DTMCode=" + ViewState["DTMCode"].ToString();
        //    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
        //}
        GetDTMData();
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetDTMData();
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        ModalPopupExtender.Show();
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
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        foreach (GridViewRow gridRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)gridRow.FindControl("chkisChecked");
            if (chkTemp.Checked)
            {
                int AdministrationCode = 0;
                int.TryParse(grdResult.DataKeys[gridRow.RowIndex].Values[7].ToString(), out AdministrationCode);
                tmpRow.RequirementId = long.Parse(grdResult.DataKeys[gridRow.RowIndex].Values[0].ToString());
                tmpRow.IsOriginalFile = short.Parse(grdResult.DataKeys[gridRow.RowIndex].Values[6].ToString());
                tmpRow.AdministrationCode = AdministrationCode;
                tmpRow.DeleteReasonCode = short.Parse(inpSugDeleteReasons.SelectedValue);
                obj.LogicalDeleteRequirementAdditionalFields(tmpRow, Session["UserName"].ToString());
            }
        }
        tblTemp.Rows.Clear();
        inpSugDeleteReasons.SelectedIndex = -1;
        txtTotalSum.Text = "";
        ViewState["tblRequirements"] = tblTemp;
        GetDTMData();
        GridManipulationSetCheckForConfirm();
        divYesNoLogicalDelete.Attributes["style"] = "position:absolute;width:400px;height:150px;display:none; top:100px;left:300px;";
        
    }
    protected void btnRemoveFromDTM_Click(object sender, EventArgs e)
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        tblTemp.Rows.Clear();
        ViewState["tblRequirements"] = tblTemp;
        blRequirements objReq=new blRequirements();
        int InnerStatus = int.Parse(ViewState["DTMTypeCode"].ToString()) == 1 ? 4 : 93;
        foreach (GridViewRow gridRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)gridRow.FindControl("chkisChecked");
            if (chkTemp.Checked)
            {
                objReq.UpdateRequirementInnerStatus(long.Parse(grdResult.DataKeys[gridRow.RowIndex].Values[0].ToString()), InnerStatus, Session["UserName"].ToString());
            }
        }
        tblTemp.Rows.Clear();
        txtTotalSum.Text = "";
        ViewState["tblRequirements"] = tblTemp;
        GetDTMData();
        GridManipulationSetCheckForConfirm();
    }
    protected void btnPaymentsInfo_Click(object sender, EventArgs e)
    {
        DTMPaymentsInfo1.GetPayments(int.Parse(ViewState["DTMCode"].ToString()));
        ModalPopUpPayments.Show();
    }
    protected void btnCanceled_Click(object sender, EventArgs e)
    {
        ModalPopUpCanceled.Show();
    }

    private void GetLettersHistory()
    {
        blRequests objblRequests = new blRequests();
        grdLetters.DataSource = objblRequests.GetLettersHistoryForDTMNumber(int.Parse(ViewState["DTMCode"].ToString())).Tables[0];
        grdLetters.DataBind();
        btnDTMLetters.Visible = grdLetters.Rows.Count > 0;
    }

    protected void DTMPaymentsCanceled_Show(object sender, EventArgs e)
    {
        ModalPopUpCanceled.Show();
    }

    //protected void DTMPaymentsInfo_GetPayments(object sender, EventArgs e)
    //{
    //    this.DTMPaymentsInfo1.GetPayments(int.Parse(ViewState["DTMCode"].ToString()));
    //}   
    protected void btnDTMLetters_Click(object sender, EventArgs e)
    {
        GetLettersHistory();
        divLetters.Visible = !divLetters.Visible;
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "viewlist", "viewLetters()", true);        
    }
    protected void btnUpdateComment_Click(object sender, EventArgs e)
    {
        blRequirements objRequirement = new blRequirements();
        objRequirement.UpdateDTMGeneralComments(int.Parse(ViewState["DTMCode"].ToString()), inpComments.Text);

    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            // check if locked by other user 
            int DTMCode = 0;
            int.TryParse(ViewState["DTMCode"].ToString(), out DTMCode);
            if (DTMCode > 0)
            {
                blSysTablesGeneral obj = new blSysTablesGeneral();
                string Message = "";
                if (obj.CheckIfEntityLocked(3, DTMCode, Session["UserName"].ToString(), out Message))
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
        btnRepeatSend.Visible = false;
        btnSendDTmUpdated.Visible = false;
        btnDTMReminder.Visible = false;
        btnNonEqual.Visible = false;
        btnDelete.Visible = false;
        btnDeleteLogicalRequirement.Visible = false;
        btnRemoveFromDTM.Visible = false;
        btnAutoCloseReq.Visible = false;

    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }



    protected void btnExit_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral obj = new blSysTablesGeneral();
        obj.UnlockEntity(Session["UserName"].ToString());
    }
    protected void grdLetters_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        // NavigateUrl='<%# Bind("RowID","javascript:OpenLetterMerukazFromHistory({0})") %>''   previouse grid version 
        HyperLink lnkForLetter = (HyperLink)e.Row.FindControl("lnkLetter");
        if (lnkForLetter != null)
        {
            if (grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString().Trim().Length > 0)
            {
                //lnkForLetter.NavigateUrl = "ViewDocFileFromOT.ashx?FileName=" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "&OT_GUID=" + grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString();
                // lnkForLetter.Target = "_blank";
                lnkForLetter.NavigateUrl = "javascript:OpenLetterFromOTService('" + grdLetters.DataKeys[e.Row.RowIndex].Values["LetterFileName"].ToString() + "'," + grdLetters.DataKeys[e.Row.RowIndex].Values["OT_GUID"].ToString() + ",2);";
            }
            else
            {
                lnkForLetter.NavigateUrl = "javascript:OpenLetterMerukazFromHistory(" + grdLetters.DataKeys[e.Row.RowIndex].Values["RowID"].ToString() + ")";

            }
        }
    }
}