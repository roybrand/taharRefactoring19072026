using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;
using System.Drawing;
using DALLibrary.DataSets;
using DemographyService;
using System.Configuration;
using System.Data;


public partial class MainSite_AllPaymentsManagment : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 5, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        lblSearchResult.Visible = false;
        WriteToLog();
        txtTotalSum.Text = "0";
        ViewState["SortOrder"] = "DTMCode desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["DTMIDForPayment"] = 0;
        dsDTMs.DTMsDataTable tblTemp = new dsDTMs.DTMsDataTable();
        ViewState["tblDTM"] = tblTemp;
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
        inpRequesterSearch.Attributes.Add("style", "display:none");
        //if (int.Parse(Session["isLogicalMosad"].ToString()) == 1) //for logical mosad
        //{
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        //}

        PaymentPanel.CheckPaymentFields();
        //GetData();               
    }

    private void ClearFields()
    {

        blRequirements objRequest = new blRequirements();
        DataSet dsDPTables = objRequest.GetDTMSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 0);
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpFromDate.Text = DateTime.Today.AddMonths(-2).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        inpDTmStatus.SelectedIndex = -1;
        inpRequester.SelectedIndex = 0;
        inpSumType.SelectedIndex = 0;
        inpDateType.SelectedIndex = 0;
        inpPaymentSug.SelectedIndex = 0;
        inpSearchBy.SelectedIndex = 0;
        inpSearchValue.Text = "";
        inpRequesterGroup.SelectedIndex = 0;
        inpRequesterSearch.Text = "";
        inpSumFrom.Text = "";
        inpSumTo.Text = "";
        grdResult.DataSource = null;
        grdResult.DataBind();
        tblPaging.Visible = false;
        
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
        DataRow tmpRow = (DataRow)Session["RequestSearchParams"];
        tmpRow["OrderByText"] = ViewState["SortOrder"].ToString();
        tmpRow["OrderByTextDesc"] = ViewState["SortOrderDesc"].ToString();
        Session["RequestSearchParams"] = tmpRow;
        SetDataOnGrid();
    }
    private void SetSearchParams()
    {
        dsDTMs.DTMSearchParamsDataTable dtmTableParams = new dsDTMs.DTMSearchParamsDataTable();

        int RequesterRowID, Status, SearchType, MosadCode, DateType, SumType, PaymentSug, RequesterGroup;
        string SearchValue;
        DateTime FromDate, ToDate;
        decimal SumFrom, SumTo;
        int.TryParse(inpRequester.SelectedValue, out RequesterRowID);
        int.TryParse(inpDTmStatus.SelectedValue, out Status);
        int.TryParse(inpSearchBy.SelectedValue, out SearchType);
        int.TryParse(inpRequesterGroup.SelectedValue, out RequesterGroup);
        MosadCode = int.Parse(ViewState["GeneralMosad"].ToString());
        int.TryParse(inpDateType.SelectedValue, out DateType);
        int.TryParse(inpSumType.SelectedValue, out SumType);
        int.TryParse(inpPaymentSug.SelectedValue, out PaymentSug);
        SearchValue = inpSearchValue.Text;
        decimal.TryParse(inpSumFrom.Text, out SumFrom);
        decimal.TryParse(inpSumTo.Text, out SumTo);
        FromDate = DateTime.Parse(inpFromDate.Text);
        ToDate = DateTime.Parse(inpToDate.Text);
        // <!--<asp:ListItem Selected="True" Value="0">הכל</asp:ListItem>-->


        dtmTableParams.AddDTMSearchParamsRow(RequesterRowID, Status, SearchType, MosadCode, DateType, SumType, PaymentSug, RequesterGroup, SearchValue,
                                               FromDate, ToDate, SumFrom, SumTo, inpRequester.SelectedItem.Text, inpDTmStatus.SelectedItem.Text,
                                               inpSearchBy.SelectedItem.Text, "", inpDateType.SelectedItem.Text, inpSumType.SelectedItem.Text, inpPaymentSug.SelectedItem.Text, inpRequesterGroup.SelectedItem.Text, int.Parse(inpReportType.SelectedValue), inpReportType.SelectedItem.Text);

        Session["DTMSearchParams"] = dtmTableParams;
    }

    private void GetData()
    {
        tblButtons.Attributes["style"] = "display:inline";
        SetSearchParams();

        int RequesterRowID, Status, SearchType, MosadCode, DateType, SumType, PaymentSug, RequesterGroup;
        string SearchValue;
        DateTime FromDate, ToDate;
        decimal SumFrom, SumTo;
        int.TryParse(inpRequester.SelectedValue, out RequesterRowID);
        int.TryParse(inpDTmStatus.SelectedValue, out Status);
        int.TryParse(inpSearchBy.SelectedValue, out SearchType);
        int.TryParse(inpRequesterGroup.SelectedValue, out RequesterGroup);
        MosadCode = int.Parse(ViewState["GeneralMosad"].ToString());
        int.TryParse(inpDateType.SelectedValue, out DateType);
        int.TryParse(inpSumType.SelectedValue, out SumType);
        int.TryParse(inpPaymentSug.SelectedValue, out PaymentSug);
        SearchValue = inpSearchValue.Text;
        decimal.TryParse(inpSumFrom.Text, out SumFrom);
        decimal.TryParse(inpSumTo.Text, out SumTo);
        FromDate = DateTime.Parse(inpFromDate.Text);
        ToDate = DateTime.Parse(inpToDate.Text);
        //btnDTMReminder.Visible = inpRequester.SelectedIndex>0 ;
        //  btnNonEqual.Visible = true;
        btnRepeatSend.Visible = true;

        if (inpRequester.SelectedIndex > 0)
        {
            divPayments.Attributes["style"] = "display:inline";
            divblank.Visible = false;
        }
        else
        {
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }

        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetDTMForRequester(RequesterRowID, Status, SearchValue, SearchType, MosadCode, DateType, FromDate, ToDate, SumType, SumFrom, SumTo, PaymentSug, RequesterGroup, 0).Tables[0];
        //if (DTMNumber == 0 && inpClinicBill.Text.Trim().Length == 0 && tblResult.Rows.Count > 0)
        //{
        //    btnPrint.Visible = true;
        //    btnPrint.OnClientClick = "javascript:PrintDTMs(" + RequesterRowID + "," + inpStatus.SelectedValue + ")";
        //}
        //else
        //    btnPrint.Visible = false;

        ViewState["tblResult"] = tblResult;
        SetDataOnGrid();

        if (grdResult.Rows.Count > 0)
        {
            // add chek for buttons when search by dtm number
            //if (txtDatamNumber.Text.Trim().Length > 0 && grdResult.Rows.Count == 1)
            //{
            int DTMStatus = int.Parse(grdResult.DataKeys[0].Values[2].ToString());
            if (DTMStatus == 3 || DTMStatus == 5 || int.Parse(Session["isLogicalMosad"].ToString()) == 1) //payed or canceled 
            {
                divPayments.Attributes["style"] = "display:none";
                divblank.Visible = true;
            }

            if (DTMStatus == 3 || DTMStatus == 5 || DTMStatus == 2 || DTMStatus == 1) //payed or canceled or reminder was sended  or  Send pay requirement
            {
                //btnDTMReminder.Visible = false;
                //btnNonEqual.Visible = false;
                btnRepeatSend.Visible = false;

            }
            else if (DTMStatus == 6) //wait for reminder
            {
                btnNonEqual.Visible = false;
                btnRepeatSend.Visible = true;
                //  divPayments.Attributes["style"] = "display:none";
                //divblank.Visible = true;
            }
            else if (DTMStatus == 7) //debt
            {
                btnNonEqual.Visible = false;
                btnRepeatSend.Visible = false;
                //btnDTMReminder.Visible = false;
            }
            //}

        }
        if (grdResult.Rows.Count > 0)
        {
            CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
            chkAll.Checked = true;

            GridManipulationSetCheckForConfirm(chkAll.Checked);
        }
        btnRepeatSend.Enabled = grdResult.Rows.Count == 1;

        //if (int.Parse(inpStatus.SelectedValue) == -1)
        //{
        //    btnDTMReminder.Visible = false;
        //    btnNonEqual.Visible = false;
        //    btnRepeatSend.Visible = false;
        //}
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)ViewState["tblResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {

            lblResultMsg.Text = "נמצאו " + vResult.Count + " דתמ''ים ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            
            GridManipulationSetCheckForConfirm();
            tblTotals.Visible = true;

        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דתמ''ים בתחום המבוקש";
            tblTotals.Visible = false;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }

        int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
        if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
            PageNumber++;
        ViewState["TotalPageQty"] = PageNumber;

        //PAGE NUMBERING
        int PageSize = int.Parse(ViewState["PagesinList"].ToString());

        int FromPage = PageSize * ((grdResult.PageIndex) / PageSize);
        int ToPage = PageSize + PageSize * ((grdResult.PageIndex) / PageSize); ;
        if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (grdResult.PageIndex > 0)
            ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>";
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "<<" + "</a>";
        if (grdResult.PageIndex > 0)
        {
            if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex - 1) + ");\">" + "קודם" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "קודם" + "</a>";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (grdResult.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
        }

        if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex > FromPage)
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + "הבא" + "</a>";

        if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>";
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + " >> " + "</a>";



        //set text for paging 
        int CurrentPage = grdResult.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            grdResult.PageIndex = 0;

            GetData();
        }

    }

    private bool ValidateField()
    {
        string Error = "";
        if (inpSearchBy.SelectedValue.Equals("1") || inpSearchBy.SelectedValue.Equals("4"))   // check numeric
        {
            if (inpSearchValue.Text.Trim().Length > 0)
            {
                if (!Utils.IsNumeric(inpSearchValue.Text.Trim()))
                {
                    Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''מספר.''";
                }
            }
            else
            {
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה להזין ערך לשדה ''מספר'' ";
            }
        }

        inpFromDate.Text = Utils.BuildDate(inpFromDate.Text);
        inpToDate.Text = Utils.BuildDate(inpToDate.Text);


        if ((inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0))
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה לבחור טווח תאריכים ";
        }

        try
        {
            if (DateTime.Parse(inpFromDate.Text) > DateTime.Parse(inpToDate.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (DateTime.Parse(inpToDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }


        if (inpSumFrom.Text.Trim().Length > 0 && !Utils.IsNumeric(inpSumFrom.Text.Trim()))
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''מסכום.''";
        }
        if (inpSumTo.Text.Trim().Length > 0 && !Utils.IsNumeric(inpSumTo.Text.Trim()))
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''לסכום.''";
        }
        if (Utils.IsNumeric(inpSumFrom.Text.Trim()) && Utils.IsNumeric(inpSumTo.Text.Trim()))
        {
            if (decimal.Parse(inpSumFrom.Text.Trim()) > decimal.Parse(inpSumTo.Text.Trim()))
            {
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מסכום'' גדול משדה ''עד סכום''";
            }
        }
        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }
        return true;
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
    }
    private void GridManipulationSetCheckForConfirm(bool isAllChecked)
    {
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        decimal TotalSum = 0;
        tblTemp.Rows.Clear();

        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            if (isAllChecked)
            {
                chkTemp.Checked = true;
                tblTemp.AddDTMsRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()));
                decimal DTMSumToPay = 0;
                decimal.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[4].ToString(), out DTMSumToPay);
                TotalSum += DTMSumToPay;
                if (myRow.RowIndex == 0)
                {
                    // PaymentPanel.SetDTMID(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()));
                    ViewState["DTMIDForPayment"] = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                }
            }
            else
            {
                chkTemp.Checked = false;
            }
        }
        txtTotalSum.Text = TotalSum.ToString("N");

        dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];
        //if(TotalSum <= 0 || int.Parse(Session["isLogicalMosad"].ToString()) == 1)
        if (TotalSum <= 0 || 
            int.Parse(Session["isLogicalMosad"].ToString()) == 1 || 
            (dtmTableParams[0].RequesterGroup == 0 && dtmTableParams[0].RequesterRowID == 0 &&
            !(dtmTableParams[0].SearchType == 4 && dtmTableParams[0].SearchValue != "")))  // || !isAllChecked
        {
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }
        else
        {
            divPayments.Attributes["style"] = "display:inline";
            divblank.Visible = false;
        }
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblDTM"] = tblTemp;
        BuildDTMFilter();
        PaymentPanel.SetDTMTable(tblTemp);

    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        bool isFirstDTM = true;
        decimal TotalSum = decimal.Parse(txtTotalSum.Text);

        foreach (GridViewRow myRow in grdResult.Rows)
        {
            DataRow[] Row = tblTemp.Select("DTMCode=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = Row.Length > 0;
            if (chkTemp.Checked && isFirstDTM)
            {
                //  PaymentPanel.SetDTMID(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()));
                ViewState["DTMIDForPayment"] = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                isFirstDTM = false;
            }
        }
        CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        chkAll.Checked = tblTemp.Rows.Count == grdResult.Rows.Count;        

         dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];

        if (TotalSum <= 0 ||
           int.Parse(Session["isLogicalMosad"].ToString()) == 1 ||
           (dtmTableParams[0].RequesterGroup == 0 && dtmTableParams[0].RequesterRowID == 0 &&
           !(dtmTableParams[0].SearchType == 4 && dtmTableParams[0].SearchValue != "")) )//|| !(chkAll.Checked))
        {
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }
        else
        {
            divPayments.Attributes["style"] = "display:inline";
            divblank.Visible = false;
        }
    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];

        decimal TotalSum = decimal.Parse(txtTotalSum.Text);
        DataRow[] Row = tblTemp.Select("DTMCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
        if (tmpCheck.Checked)
        {

            if (Row.Length == 0)
            {
                tblTemp.AddDTMsRow(int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()));
                decimal DTMSumToPay = 0;
                decimal.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString(), out DTMSumToPay);
                TotalSum += DTMSumToPay;
            }

        }
        else
        {
            if (Row.Length > 0)
            {
                tblTemp.Select("DTMCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString())[0].Delete();
                decimal DTMSumToPay = 0;
                decimal.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString(), out DTMSumToPay);
                TotalSum -= DTMSumToPay;
            }
        }

        txtTotalSum.Text = TotalSum.ToString("N");        

        //dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];

        //if (TotalSum <= 0 ||
        //   int.Parse(Session["isLogicalMosad"].ToString()) == 1 ||
        //   (dtmTableParams[0].RequesterGroup == 0 && dtmTableParams[0].RequesterRowID == 0 &&
        //   !(dtmTableParams[0].SearchType == 4 && dtmTableParams[0].SearchValue != "")) || )
        //{
        //    divPayments.Attributes["style"] = "display:none";
        //    divblank.Visible = true;
        //}
        //else
        //{
        //    divPayments.Attributes["style"] = "display:inline";
        //    divblank.Visible = false;
        //}
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblDTM"] = tblTemp;
        BuildDTMFilter();
        PaymentPanel.SetDTMTable(tblTemp);
        btnRepeatSend.Enabled = tblTemp.Rows.Count == 1;
        GridManipulationSetCheckForConfirm();
    }
    private void BuildDTMFilter()
    {
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        string DTMList = "";
        foreach (dsDTMs.DTMsRow myRow in tblTemp.Rows)
        {
            DTMList += DTMList.Length > 0 ? "," + myRow.DTMCode.ToString() : myRow.DTMCode.ToString();
        }
        Session["DTMList"] = DTMList;
    }
    protected void btnMakePayment_Click(object sender, EventArgs e)
    {

        //string DTMIncludedXML = "<DTMs>";
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        //foreach (dsDTMs.DTMsRow myRow in tblTemp.Rows)
        //{
        //    DTMIncludedXML += "<DTM DTMCode='" + myRow.DTMCode + "' />";
        //}

        //DTMIncludedXML += "</DTMs>";





        blRequirements objblRequirements = new blRequirements();
        //objblRequirements.CreatePaymentForDTMMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), DTMIncludedXML, long.Parse(ViewState["DTMIDForPayment"].ToString()));
        objblRequirements.CreatePaymentForDTMMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), tblTemp, long.Parse(ViewState["DTMIDForPayment"].ToString()));
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        tblTemp.Rows.Clear();
        ViewState["tblDTM"] = tblTemp;
        PaymentPanel.SetDTMTable(tblTemp);

        GetData();


    }

    protected void btnPayment_Click(object sender, EventArgs e)
    {

    }
    protected void btnDTMReminder_Click(object sender, EventArgs e)
    {
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequesterREquirementsForPaymentReminder(int.Parse(inpRequester.SelectedValue), int.Parse(ViewState["GeneralMosad"].ToString()), 0, 1, 0,0).Tables[0];

        string RequirementsIncludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        DataView vTemp = new DataView((dsDTMs.DTMsDataTable)ViewState["tblDTM"]);
        blRequirements objblRequirements = new blRequirements();
        foreach (DataRow myRow in tblResult.Rows)
        {
            vTemp.RowFilter = "DTMCode=" + myRow["DTMNumber"].ToString();
            //  
            if (vTemp.Count > 0)
            {
                objblRequirements.ChangeDTMStatus(int.Parse(myRow["DTMNumber"].ToString()), 2, ViewState["UserName"].ToString());
                RequirementsIncludedXML += "<Requirement RequirementID='" + myRow["RequirementID"].ToString() + "' />";
            }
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
                //Session["CurrentDTMCode"] = long.Parse(ViewState["DTMNumber"].ToString());
                string ParamList = "PayReminderMerukazID=" + MerukazID;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }
    }
    protected void btnRepeatSend_Click(object sender, EventArgs e)
    {
       
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];

        long ItemID = long.Parse(tblTemp.Rows[0]["DTMCode"].ToString());
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetMerukazLettersHistoryForItem(ItemID, 2).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            long OT_GUID = 0;
            long.TryParse(tblResult.Rows[0]["OT_GUID"].ToString(),out OT_GUID);
            if (OT_GUID == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterMerukazimFromHistory(" + tblTemp.Rows[0]["DTMCode"].ToString() + ",2)", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterFromOTService('" + tblResult.Rows[0]["LetterFileName"].ToString() + "'," + OT_GUID + ",2)", true);
            }
        }
        
        
    }
    protected void inpFilterType_SelectedIndexChanged(object sender, EventArgs e)
    {

    }


    protected void btnNonEqual_Click(object sender, EventArgs e)
    {

    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        // GetStatuses();
        grdResult.PageIndex = 0;
        GetData();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
    }
    protected void inpRequesterGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetRequestersByGroup();
    }
    private void SetRequestersByGroup()
    {
        inpRequesterSearch.Text = "";
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue));
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpRequesterGroup.SelectedIndex = -1;
        inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;

        if ((CurrentGroup == "2" || CurrentGroup == "5" || CurrentGroup == "9") && Session["isLogicalMosad"].ToString().Equals("1"))
        {
            inpRequester.ClearSelection();
            inpRequester.Visible = false;
            inpRequesterSearch.Attributes["style"] = "display:inline";
            inpRequesterSearchAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString() + ":" + Session["isLogicalMosad"].ToString() + ":" + CurrentGroup;
        }
        else
        {
            inpRequester.Visible = true;
            inpRequesterSearch.Attributes["style"] = "display:none";
        }
    }
    protected void btnPrintDTM_Click(object sender, EventArgs e)
    {

    }
    protected void inpSearchBy_SelectedIndexChanged(object sender, EventArgs e)
    {
        inpSearchValue.Text = "";
        inpSearchValue.Enabled = inpSearchBy.SelectedIndex > 0;
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }

    protected void inpReportType_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetSearchParams();
        dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];
        if (dtmTableParams.Rows.Count > 0)
        {
            dtmTableParams.Rows[0]["ReportType"] = int.Parse(inpReportType.SelectedValue);
            Session["DTMSearchParams"] = dtmTableParams;
        }
    }

    // Requester Search TextBox
    protected void inpRequesterSearch_TextChanged(object sender, EventArgs e)
    {
        if (inpRequesterSearch.Text.Trim().Length > 0)
            CheckRequesterString();
    }
    protected void btnCheckRequester_Click(object sender, EventArgs e)
    {
        if (inpRequesterSearch.Text.Trim().Length > 0)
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
    protected void btnExcelExport_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            SetSearchParams();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);
        }
    }
    protected void btnListToExcel_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            SetSearchParams();
            dsDTMs.DTMSearchParamsDataTable dtmTableParams = (dsDTMs.DTMSearchParamsDataTable)Session["DTMSearchParams"];
            dtmTableParams.Rows[0]["ReportType"] = 0;
            Session["DTMSearchParams"] = dtmTableParams;
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);
        }
    }
}
