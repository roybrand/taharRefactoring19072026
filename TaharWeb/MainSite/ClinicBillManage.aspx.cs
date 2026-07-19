using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using BLLibrary;
using System.Data;

public partial class MainSite_ClinicBillManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Visible = false;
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 52, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["SortOrder"] = "PayNumber";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        dsPayments.PaymentsDataTable tblTemp = new dsPayments.PaymentsDataTable();
        ViewState["tblPayments"] = tblTemp;
        trNoRowsMesage.Visible = false;
        GetRequesters();
    }
    private void GetRequesters()
    {
        blRequirements objblRequirements = new blRequirements();
        inpRequesters.DataSource = objblRequirements.GetRequestersForDTMPayments(int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0];
        inpRequesters.DataBind();
        inpRequesters.Enabled = inpRequesters.Items.Count > 0;
        if (inpRequesters.Items.Count > 0)
        {
            GetPaymentsForRequester();
            trNoRowsMesage.Visible = false;
        }
        else
            trNoRowsMesage.Visible = true;
    }
   
    protected void inpRequesters_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetPaymentsForRequester();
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
    private void GetPaymentsForRequester()
    {
       
        blRequirements objblRequests = new blRequirements();
        int RequesterCode = inpRequesters.Items.Count > 0 ? int.Parse(inpRequesters.SelectedValue) : 0;
        DataTable tblResult = objblRequests.GetRequesterPaymentsForDTM(RequesterCode, int.Parse(ViewState["GeneralMosad"].ToString()), inpСlinicBill.Text).Tables[0];
        ViewState["PaymentsResult"] = tblResult;
        SetDataOnGrid();

        if (grdResult.Rows.Count > 0)
        {
            CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
            chkAll.Checked = true;
            GridManipulationSetCheckForConfirm(chkAll.Checked);
        }

    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)ViewState["PaymentsResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " רשומות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            GridManipulationSetCheckForConfirm();
            tblTotal.Visible = true;
            trPanel.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו רשומות";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            tblTotal.Visible = false;
            trPanel.Visible = false;
           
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
            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        if (grdResult.PageIndex > 0)
        {
            if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (grdResult.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        }

        if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex > FromPage)
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



        //set text for paging 
        int CurrentPage = grdResult.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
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
        dsPayments.PaymentsDataTable tblTemp = (dsPayments.PaymentsDataTable)ViewState["tblPayments"];
        decimal TotalSum = 0;
        tblTemp.Rows.Clear();

        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            if (isAllChecked)
            {
                chkTemp.Checked = true;
                tblTemp.AddPaymentsRow(byte.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), 
                                              grdResult.DataKeys[myRow.RowIndex].Values[1].ToString(),
                                               grdResult.DataKeys[myRow.RowIndex].Values[2].ToString(),
                                               grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());
                TotalSum += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[4].ToString());
            }
        }

        txtTotalSum.Text = TotalSum.ToString("N");
        ViewState["tblPayments"] = tblTemp;
        if (tblTemp.Rows.Count > 0)
            btnUpdateClinicBill.Enabled = true;
        else
            btnUpdateClinicBill.Enabled = false;
        GridManipulationSetCheckForConfirm();
    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsPayments.PaymentsDataTable tblTemp = (dsPayments.PaymentsDataTable)ViewState["tblPayments"];

        foreach (GridViewRow myRow in grdResult.Rows)
        {
            DataRow[] Row = tblTemp.Select("PaymentType=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + " and PayNumber='" + grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Replace("'","''") + "'");
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = Row.Length > 0;

        }

        CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        chkAll.Checked = tblTemp.Rows.Count == grdResult.Rows.Count;
    }
    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        dsPayments.PaymentsDataTable tblTemp = (dsPayments.PaymentsDataTable)ViewState["tblPayments"];
        decimal TotalSum = decimal.Parse(txtTotalSum.Text);
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("PaymentType=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString() + " and PayNumber='" + grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString().Replace("'", "''") + "'");
            if (Row.Length == 0)
            {
                tblTemp.AddPaymentsRow(byte.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()),
                                            grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString(),
                                             grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString(),
                                             grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString());
                TotalSum += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString());
            }

        }
        else
        {
            foreach (dsPayments.PaymentsRow myRow in tblTemp.Rows)
            {
                if (myRow.PaymentType == byte.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()) && myRow.PayNumber.Equals(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString()))
                {
                    myRow.Delete();
                    TotalSum -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString());
                    break;
                }
            }
        }

        txtTotalSum.Text = TotalSum.ToString("N");
        ViewState["tblPayments"] = tblTemp;
        if (tblTemp.Rows.Count > 0)
            btnUpdateClinicBill.Enabled = true;
        else
            btnUpdateClinicBill.Enabled = false;
        GridManipulationSetCheckForConfirm();
    }
    
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetPaymentsForRequester();
    }
    protected void btnUpdateClinicBill_Click(object sender, EventArgs e)
    {
        if (txtClinicBill.Text.Trim().Length > 0)
        {

            string PaymentsIncludedXML = "<Payments>";
            dsPayments.PaymentsDataTable tblTemp = (dsPayments.PaymentsDataTable)ViewState["tblPayments"];

            foreach (dsPayments.PaymentsRow myRow in tblTemp.Rows)
            {
                PaymentsIncludedXML += "<Payment PaymentType='" + myRow.PaymentType + "'  PayNumber='" + myRow.PayNumber.Replace("'", "''") +
                                           "' BankNumber='" + myRow.BankNumber.Replace("'", "''") + "' BranchNumber='" + myRow.BranchNumber.Replace("'", "''")
                                           + "' />";
            }

            PaymentsIncludedXML += "</Payments>";

            tblTemp.Rows.Clear();
            ViewState["tblPayments"] = tblTemp;

            blRequirements objblRequirements = new blRequirements();
            int RequesterCode = inpRequesters.Items.Count > 0 ? int.Parse(inpRequesters.SelectedValue) : 0;
            objblRequirements.UpdateClinicBillInPayments(RequesterCode, int.Parse(ViewState["GeneralMosad"].ToString()), txtClinicBill.Text, PaymentsIncludedXML);

            txtClinicBill.Text = "";
            
             CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
             if (!chkAll.Checked)    // all rows or clinicbill
                 GetPaymentsForRequester();
             else
             {
                 GetRequesters();
                 inpСlinicBill.Text = "";
             }

        }
        else
        {
            divMessage.Visible = true;
            lblMessage.Text = "אנא הזן מספר קבלה";
        }
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        inpСlinicBill.Text = "";
        GetPaymentsForRequester();
    }
}