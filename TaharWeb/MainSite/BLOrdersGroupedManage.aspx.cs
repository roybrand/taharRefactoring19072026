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
using System.Drawing;
using DALLibrary.DataSets;
using DemographyService;
using System.IO;
using System.Text;
using System.Security.Cryptography;
public partial class MainSite_BLOrdersGroupedManage : System.Web.UI.Page

{
    public static string ScrollPos = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        OrderFormTypes.OnChangedIsSelectedCheckBox += new EventHandler(OrderFormTypes_Show);
        OrderFormTypes.OnClickFormTypeDescLinkButton += new EventHandler(OrderFormTypes_Show);
        OrderFormTypes.OnSelectedIndexChangedFormStatusDropDownList += new EventHandler(OrderFormTypes_Show);
        OrderFormTypes.OnSelectedIndexChangedchkRequestedReasonCheckBoxList += new EventHandler(OrderFormTypes_Show);
        OrderFormTypes.OnClickOKButton += new EventHandler(OrderFormTypes_OnClickOKButton);
        OrderFormTypes.OnchkPsychRestrictionCheckedChanged += new EventHandler(OrderFormTypes_Show);
        CheckClalitTZnumber.OnClickOKTZButton += new EventHandler(CheckClalitTZnumber_OnClickOKTZButton);
        CheckClalitTZnumber.OnAnyActionTZ += new EventHandler(CheckClalitTZnumber_Show);

        divMessage.Attributes["style"] = "display:none";
        divYesNo.Attributes["style"] = "display:none;";


        ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();

        SessionCheck();

        if (!IsPostBack)
            FormInit();

    }

    protected void OrderFormTypes_Show(object sender, EventArgs e)
    {
        mpeOrderFormTypes.Show();
    }
    protected void OrderFormTypes_OnClickOKButton(object sender, EventArgs e)
    {
        GetData();
        mpeOrderFormTypes.Hide();
        // check if vassar was comfirmed and has no requests 
        if (grdResult.SelectedIndex > -1)
        {
            DropDownList tmpDrop = (DropDownList)grdResult.Rows[grdResult.SelectedIndex].FindControl("sltStatus");
            if (tmpDrop.Enabled && tmpDrop.Items.Count <= 1)
            {
                CreateRequestWin(grdResult.SelectedIndex);
            }
        }



    }
    private void CreateRequestWin(int SelectedIndex)
    {
        ViewState["CurrentGridRowNumber"] = grdResult.SelectedIndex;
        lblSavemessage.Text = " האם ברצונך לייצור בקשה חדשה להזמנה " + grdResult.DataKeys[SelectedIndex].Values["OrderNumber"].ToString();
        divYesNo.Attributes["style"] = "position:absolute;top:300px;left:400px;display:inline;height:110px;width:400px;";
    }
    protected void CheckClalitTZnumber_Show(object sender, EventArgs e)
    {
        mpeCheckClalitTZnumber.Show();
    }

    protected void CheckClalitTZnumber_OnClickOKTZButton(object sender, EventArgs e)
    {
        GetData();
        mpeCheckClalitTZnumber.Hide();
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
        blSecurity.CreateStructObject(0);
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 66, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();

        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["SortOrder"] = "OrderNumber desc";
        ViewState["SortOrderDesc"] = "תאריך הזמנה בסדר יורד";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["MosadDemog"] = Session["UserMosadForDemo"].ToString();
        ViewState["RequesterGroup"] = 3; // bituah leumi ;
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["CurrentGridRowNumber"] = -1;
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
        SetSearchParams();
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        GetData();
        //CheckSumFile();   // for test only

    }



    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.SelectedIndex = -1;
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();

    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        grdResult.SelectedIndex = -1;
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdResult, e.SortExpression, ViewState["SortOrder"].ToString());
        dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrdersForSearchRow = (dsBLOrdersForSearch.BLOrdersForSearchParamsRow)Session["OrdersSearchParams"];
        OrdersForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        OrdersForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();
        Session["OrdersSearchParams"] = OrdersForSearchRow;
        SetDataOnGrid();
    }

    private void SetSearchParams()
    {
        dsBLOrdersForSearch.BLOrdersForSearchParamsDataTable OrdersForSearchTable = new dsBLOrdersForSearch.BLOrdersForSearchParamsDataTable();
        dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrderForSearchRow = OrdersForSearchTable.NewBLOrdersForSearchParamsRow();


        OrderForSearchRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
        OrderForSearchRow.Requester = int.Parse(inpRequester.SelectedValue);

        OrderForSearchRow.TZNumber = inpTZNumber.Text.Trim().Length > 0 ? long.Parse(inpTZNumber.Text) : long.Parse("0");
        OrderForSearchRow.LastName = inpLastName.Text;
        OrderForSearchRow.FirstName = inpFirstName.Text;

        OrderForSearchRow.OrderStatus = byte.Parse(inpOrderStatus.SelectedValue);
        OrderForSearchRow.VasarStatus = byte.Parse(inpVasarStatus.SelectedValue);
        OrderForSearchRow.GimlaType = byte.Parse(inpGimla.SelectedValue);

        if(inpOrderNumberType.SelectedIndex==0) //bituah leumi
            OrderForSearchRow.OrderNumber = inpOrderNo.Text.Trim().Length > 0 ? int.Parse(inpOrderNo.Text) : int.Parse("0");
        else
            OrderForSearchRow.OrderIDClalit = inpOrderNo.Text.Trim().Length > 0 ? int.Parse(inpOrderNo.Text) : int.Parse("0");

        OrderForSearchRow.RequesterDesc = inpRequester.SelectedItem.Text;

        OrderForSearchRow.RequestStatusDesc = inpOrderStatus.SelectedItem.Text;
        OrderForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        OrderForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();

        OrderForSearchRow.AnyMosad = short.Parse(inpAnyMosad.SelectedValue);
        OrderForSearchRow.FromDate = DateTime.Parse(inpFromDate.Text);
        OrderForSearchRow.ToDate = DateTime.Parse(inpToDate.Text);
        if (inpUploadDate.Text!=string.Empty)
        {
            OrderForSearchRow.UploadDate = DateTime.Parse(inpUploadDate.Text);
        }
        
        OrderForSearchRow.ByOrderDate = inpByOrderDate.Checked ? 1 : 0;
        OrderForSearchRow.ByUploadDate = inpByUploadDate.Checked ? 1 : 0;



        Session["OrdersSearchParams"] = OrderForSearchRow;

    }
    private void GetData()
    {
        GetNavigationRule();
        lblSearchResult.ForeColor = System.Drawing.Color.Black;
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            blBLOrdersManage objblOrders = new blBLOrdersManage();
            dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrdersForSearchRow = (dsBLOrdersForSearch.BLOrdersForSearchParamsRow)Session["OrdersSearchParams"];
            DataTable tblResult = objblOrders.GetOrdersGroupedList(OrdersForSearchRow).Tables[0];
            dsBLOrdersForSearch.OrderListDataTable tblOrdersList = new dsBLOrdersForSearch.OrderListDataTable();
            foreach (DataRow OrderRow in tblResult.Rows)
            {
                tblOrdersList.AddOrderListRow(int.Parse(OrderRow["OrderNumber"].ToString()));
            }
            DataTable tblRequestsList = objblOrders.GetRequetsForOrders(int.Parse(ViewState["GeneralMosad"].ToString()), tblOrdersList).Tables[0];
            ViewState["RequestsList"] = tblRequestsList;
            Session["OrdersManageResult"] = tblResult;
            SetDataOnGrid();
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblSearchResult.ForeColor = System.Drawing.Color.Red;
            lblSearchResult.Text = "לקבלת תוצאות חדשות יש להמתין " + ConfigurationManager.AppSettings["MinRequestTimeSpanSec"] + " שניות";
        }
        Session["LastRequestTime"] = DateTime.Now;
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["OrdersManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        lnkPrint.Visible = false;// grdResult.Rows.Count > 0;

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " הזמנות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו הזמנות בתחום המבוקש";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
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
    private void ClearFields()
    {

        blBLOrdersManage objOrders = new blBLOrdersManage();
        DataSet dsDPTables = objOrders.GetOrdersSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterGroup"].ToString())); // bituah leumi 
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);

        if (Session["OrdersSearchParams"] == null)
        {
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "BLOrdersManage", false, true, null);
            inpFromDate.Text = DateTime.Today.AddMonths(-1).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
            inpUploadDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
            inpOrderStatus.SelectedIndex = -1;
            inpGimla.SelectedIndex = -1;
            inpRequester.SelectedIndex = 0;
            inpAnyMosad.SelectedIndex = 0;
            inpByOrderDate.Checked = true;
            inpByUploadDate.Checked = false;
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["OrdersSearchParams"];
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "BLOrdersManage", true, true, tmpRow);

        }

        tblPaging.Visible = false;
        grdResult.DataSource = null;
        grdResult.DataBind();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["OrdersSearchParams"] = null;
        ClearFields();
        SetSearchParams();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {

        if (ValidateField())
        {
            grdResult.PageIndex = 0;
            SetSearchParams();
            GetData();
        }
    }
    private bool ValidateField()
    {
        string Error = "";

        if (inpTZNumber.Text.Trim().Length > 0)
        {
            if (!Utils.IsNumeric(inpTZNumber.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''ת.ז.''";
        }
        if (inpOrderNo.Text.Trim().Length > 0)
        {
            if (!Utils.isInteger(inpOrderNo.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''מס הזמנה.''";
        }
        if ((inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0) && inpOrderNo.Text.Trim().Length == 0)
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה לבחור טווח תאריכים ";
        }

        try
        {
            if (DateTime.Parse(inpFromDate.Text) > DateTime.Parse(inpToDate.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (DateTime.Parse(inpToDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
            if (DateTime.Parse(inpUploadDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''ת. קליטת קובץ'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }

        return true;
    }


    protected void btnOrderNumber_Click(object sender, EventArgs e)
    {
        //LinkButton btnTemp = (LinkButton)sender;
        //GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        //string RequestID = grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        //Response.Redirect("RequestMainForm.aspx?RequestID=" + RequestID);
    }

    protected void btnPaging_Click(object sender, EventArgs e)
    {
        grdResult.SelectedIndex = -1;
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

    private bool CheckDates()
    {
        string Error = "";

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

        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }
        return true;
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline;text-align:center";
    }


    protected void btnOpenBlockedTZNUmber_Click(object sender, EventArgs e)
    {

    }

    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            LinkButton tmpbtnCheckVasar = (LinkButton)e.Row.FindControl("lnkOrderFormTypes");
            if (tmpbtnCheckVasar != null)
                tmpbtnCheckVasar.Enabled = grdResult.DataKeys[e.Row.RowIndex].Values["Mosad"].ToString().Equals(ViewState["GeneralMosad"].ToString()) && int.Parse(grdResult.DataKeys[e.Row.RowIndex].Values["RequestQty"].ToString()) == 0; // allow only for main mosad 
            HyperLink tmpLink = (HyperLink)e.Row.FindControl("lnkFile");
            if (tmpLink != null)
            {
                if (grdResult.DataKeys[e.Row.RowIndex].Values["VasarFileName"].ToString().Length > 0)
                    tmpLink.NavigateUrl = grdResult.DataKeys[e.Row.RowIndex].Values["VasarFileName"].ToString();
                else
                {
                    tmpLink.NavigateUrl = "";
                    tmpLink.Text = "אין קובץ";
                }
            }
            int VasarStatus = 0;
            int.TryParse(grdResult.DataKeys[e.Row.RowIndex].Values["VasarStatus"].ToString(), out VasarStatus);
            DropDownList tmpDrop = (DropDownList)e.Row.FindControl("sltStatus");
            Button tmpButton = (Button)e.Row.FindControl("btnCreateUpdateRequest");

            if (tmpDrop != null && tmpButton != null)
            {
                if (VasarStatus == 1 || VasarStatus == 6)
                {
                    tmpDrop.Enabled = true;
                    tmpButton.Enabled = true;
                    DataTable RequestsList = (DataTable)ViewState["RequestsList"];
                    DataView vResult = new DataView(RequestsList); ;
                    vResult.RowFilter = "BLOrderNumber=" + grdResult.DataKeys[e.Row.RowIndex].Values["OrderNumber"].ToString();
                    tmpDrop.DataSource = vResult;
                    tmpDrop.DataBind();
                    tmpDrop.Items.Insert(0, "בחר בקשה");
                    tmpDrop.SelectedIndex = 0;
                    tmpbtnCheckVasar.ToolTip = "שם המעדכן: " + grdResult.DataKeys[e.Row.RowIndex].Values["StatusUpdateUserName"].ToString() + ", בתאריך: " + grdResult.DataKeys[e.Row.RowIndex].Values["StatusUpdateDate"].ToString();
                    e.Row.Cells[0].ToolTip = "";
                }
                else
                {
                    tmpDrop.Enabled = false;
                    tmpButton.Enabled = false;
                    e.Row.Cells[0].ToolTip = VasarStatus == 0 ? "ניתן ליצור בקשות לאחר אישור וס''ר" : "לא ניתן לייצור בקשות. וס''ר שגוי";
                    tmpbtnCheckVasar.ToolTip = VasarStatus == 0 ? "טיפול במסמך וס''ר להזמנה" : "שם המעדכן: " + grdResult.DataKeys[e.Row.RowIndex].Values["StatusUpdateUserName"].ToString() + ", בתאריך: " + grdResult.DataKeys[e.Row.RowIndex].Values["StatusUpdateDate"].ToString();
                }
            }




            HyperLink tmpLinkRows = (HyperLink)e.Row.FindControl("lnkOrderRows");
            if (tmpLinkRows != null)
            {
                tmpLinkRows.NavigateUrl = "../MainSite/BlOrdersRowsManage.aspx?OrderNumber=" + grdResult.DataKeys[e.Row.RowIndex].Values["OrderNumber"].ToString() + "&isServices=1";
                tmpLinkRows.Attributes["onclick"] = "SetSelectedRow(this) ; return GB_showCenter('פרטי הזמנה', this.href,500,990)";
            }
            DateTime DeathDate, DeathClalit;
            DateTime.TryParse(grdResult.DataKeys[e.Row.RowIndex].Values["DeathDate"].ToString(), out DeathDate);
            DateTime.TryParse(grdResult.DataKeys[e.Row.RowIndex].Values["DeathDateClalit"].ToString(), out DeathClalit);

            if (DeathDate > DateTime.MinValue)
            {
                Label lblTemp = (Label)e.Row.FindControl("lblFullTZnumber");
                if (lblTemp != null)
                {
                    lblTemp.CssClass = "MapFatherRed";
                    lblTemp.Text += "*";// + lblTemp.Text;
                    e.Row.ToolTip = "תאריך פטירה: " + DeathDate.ToString("dd/MM/yyyy");
                }
            }
            if (DeathClalit > DateTime.MinValue)
            {
                e.Row.Cells[10].BackColor = System.Drawing.Color.Salmon;
                e.Row.Cells[10].ToolTip = "מטופל נפטר. תאריך פטירה: " + DeathClalit.ToString("dd/MM/yyyy");


            }
            if (grdResult.DataKeys[e.Row.RowIndex].Values["TZNumber"].ToString().Substring(0, 2).Equals("77"))   //  Tourist
            {
                Label lblTZ = (Label)e.Row.FindControl("lblFullTZnumber");
                LinkButton lnkTZ = (LinkButton)e.Row.FindControl("lnkTouristTZNumber");
                if (lblTZ != null && lnkTZ != null)
                {
                    lblTZ.Visible = false;
                    lnkTZ.Visible = true;
                    if (grdResult.DataKeys[e.Row.RowIndex].Values["FullTZnumberClalit"].ToString().Length > 0)
                    {
                        lnkTZ.ToolTip = "ת.ז. בכללית: " + grdResult.DataKeys[e.Row.RowIndex].Values["FullTZnumberClalit"].ToString();

                    }
                    else
                    {
                        if (tmpDrop != null && tmpButton != null)
                        {
                            tmpDrop.Enabled = false;
                            tmpButton.Enabled = false;
                        }
                    }
                }
            }
            e.Row.Cells[8].Text = e.Row.Cells[8].Text.Substring(0, e.Row.Cells[8].Text.Length - 2);


        }

    }

    private void CheckSumFile()
    {
        
        blBLOrdersManage objblOrders = new blBLOrdersManage();
        dsBLOrdersForSearch.OrdersVasarListDataTable tblOrdersVasarsList = new dsBLOrdersForSearch.OrdersVasarListDataTable();
        DataTable tblResult = objblOrders.GetVasarFilesForCheckSum(1).Tables[0];
        byte[] CurrentCheckSumResult;
        
        foreach (DataRow OrderRows in tblResult.Rows)
        {
            
            string FullFilePath= OrderRows["FullVasarFileName"].ToString();
            if (File.Exists(FullFilePath))
            {
                MD5 CheckFile = MD5.Create();
                try
                {
                    FileStream stream = File.OpenRead(FullFilePath);
                    CurrentCheckSumResult = CheckFile.ComputeHash(stream);

                }
                catch
                {
                    CurrentCheckSumResult = null;
                }
                tblOrdersVasarsList.AddOrdersVasarListRow(long.Parse(OrderRows["OrderRowID"].ToString()), CurrentCheckSumResult != null ? System.Text.Encoding.Default.GetString(CurrentCheckSumResult, 0, CurrentCheckSumResult.Length) : "FileError-" + OrderRows["VasarFileName"].ToString());
                

            }
        }
        objblOrders.UpdateBLVasarCheckSumValue(tblOrdersVasarsList);
        //if (storedFileHash.SequenceEqual(md5.ComputeHash(stream)) == false)
        //{
        //    ResultTB.AppendText(file.Replace(FirstFolderTB.Text, SecondFolderTB.Text) + "\n");
        //}

    }

    protected void btnExcelExport_Click(object sender, EventArgs e)
    {
        //  SetSearchParams();
        //  ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);

    }
    protected void sltStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList tmpList = (DropDownList)sender;
        GridViewRow tmpRow = (GridViewRow)tmpList.Parent.Parent;
        grdResult.SelectedIndex = tmpRow.RowIndex;
        Button tmpButton = (Button)tmpRow.FindControl("btnCreateUpdateRequest");

        if (tmpList.SelectedIndex > 0)
        {
            tmpButton.Text = "עדכן בקשה";

        }
        else
        {
            tmpButton.Text = "צור בקשה";

        }
    }
    protected void CreateNewRequest(int GridRowIndex)
    {

        int OrderNumber = int.Parse(grdResult.DataKeys[GridRowIndex].Values["OrderNumber"].ToString());
        long TZNumber = long.Parse(grdResult.DataKeys[GridRowIndex].Values["TZNumberClalit"].ToString());
        int RequesterRowID = int.Parse(grdResult.DataKeys[GridRowIndex].Values["RequesterRowID"].ToString());
        int MorRequesterRowID = int.Parse(grdResult.DataKeys[GridRowIndex].Values["MorRequesterRowID"].ToString());
        DateTime UploadTime;
        DateTime.TryParse(grdResult.DataKeys[GridRowIndex].Values["UploadTime"].ToString(), out UploadTime);
        DateTime OrderDate;
        DateTime.TryParse(grdResult.DataKeys[GridRowIndex].Values["OrderDate"].ToString(), out OrderDate);
        bool isExistPrevRequest = int.Parse(grdResult.DataKeys[GridRowIndex].Values["RequestQty"].ToString()) > 0;
        int VasarAttachmentType = int.Parse(grdResult.DataKeys[GridRowIndex].Values["VasarAttachmentType"].ToString());
        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataRow tmpDemoRow = null;
        long NewRequestID = 0;

        string ErrorMessage = "";
        tmpDemoRow = objDemographyInfo.GetPacientInformation(TZNumber, int.Parse(ViewState["MosadDemog"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
        if (tmpDemoRow != null)
        {
            blSecurity objSecurity = new blSecurity();
            blRequests objRequests = new blRequests();
            objSecurity.AddNewTZNumberLog(int.Parse(ViewState["GeneralMosad"].ToString()), TZNumber, tmpDemoRow["FirstName"].ToString() + ' ' + tmpDemoRow["LastName"].ToString(), Session["UserName"].ToString());

            dsRequests.RequestsDataTable tblTemp = new dsRequests.RequestsDataTable();
            dsRequests.RequestsRow tmpRow = tblTemp.NewRequestsRow();

            blRequests objRequest = new blRequests();
            int ZakautCode = 0;
            int.TryParse(tmpDemoRow["ZakautCode"].ToString(), out ZakautCode);

            tmpRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
            tmpRow.RequestYear = DateTime.Today.Year;
            tmpRow.FormType = 0;
            tmpRow.FormStatus = 0;
            tmpRow.ReceiveDate = UploadTime;
            tmpRow.EventDate = OrderDate;
            tmpRow.WriteDate = DateTime.Today;
            tmpRow.WriteTime = DateTime.Now.ToString("HH:mm");
            tmpRow.RequesterRowID = tmpRow.Mosad == 860000 ? MorRequesterRowID : RequesterRowID;
            tmpRow.TZnumber = TZNumber;
            tmpRow.UpdateUser = Session["UserName"].ToString();
            tmpRow.Comments = "";
            tmpRow.Target4Copy = 5; //אתר אינטרנט
            tmpRow.isNalan = 0;
            tmpRow.isAutoLetterDevelope = 0;
            tmpRow.DeliveryTypeSend = (byte)DeliveryTypeEnum.Interface;
            tmpRow.DeliveryTypeReceive = (byte)DeliveryTypeEnum.Safe;
            tmpRow.RequesterSimuhin = OrderNumber.ToString();
            tmpRow.isPrePaidRequired = 0;
            tmpRow.PayRequesterRowID = 0;
            tmpRow.ManualZakautCode = 3;  // bituah leumi 
            ViewState["ZakautCodeTaarif"] = tmpRow.ManualZakautCode;
            tmpRow.MainContactPerson = "";
            tmpRow.UrgenTaarifType = 0;
            tmpRow.RequestReason = 0;
            tmpRow.AgeAtRequest = Utils.CalculatePatientAge(tmpDemoRow["DeathDate"].ToString(), tmpDemoRow["BirthDate"].ToString());
            tmpRow.DiscountPersonal = 0;

            NewRequestID = objRequests.CreateRequest(tmpRow);

            if (NewRequestID > 0)
            {
                objRequests.AddRequestStatus(NewRequestID, 1, 0, Session["UserName"].ToString());

                blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
                objblSysTablesRequests.UpdateLastDateCallToRequester(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterRowID);

                string FileName = FileUpload(grdResult.DataKeys[GridRowIndex].Values["VasarFileName"].ToString(), NewRequestID);

                if (FileName.Length > 0)
                {
                    DataTable tblResult = objblSysTablesRequests.AddAttachmentToRequest(NewRequestID, "מסמך מביטוח לאומי", VasarAttachmentType, FileName, Session["UserName"].ToString()).Tables[0];
                    SendFileToOT(tblResult);
                }

                //update Order data in new request 
                blBLOrdersManage obj = new blBLOrdersManage();
                obj.UpdateBLOrderDataInRequest(OrderNumber, NewRequestID);

                if (!isExistPrevRequest)
                    CreateRequestRows(OrderNumber, NewRequestID);

                Response.Redirect("RequestMainForm.aspx?RequestID=" + NewRequestID);

                // GetData();
                // ViewMessage();
                // lblMessage.Text = " בקשה נוצרה בהצלחה  ";
                //  inpLastName.Text = "";
            }
            else
            {
                ViewMessage();
                lblMessage.Text = " תקלה ביצירת בקשה חדשה  ";
                inpLastName.Text = "";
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
    private void CreateRequestRows(int OrderNumber, long RequestID)
    {
        blBLOrdersManage objblOrders = new blBLOrdersManage();
        DataTable tblResult = objblOrders.GetOrdersRows(OrderNumber).Tables[0];
        dsBLOrdersForSearch.OrderListDataTable tblOrdersList = new dsBLOrdersForSearch.OrderListDataTable();

        int MosadCode = int.Parse(ViewState["GeneralMosad"].ToString());
        CacheManage objCasheManage = new CacheManage();
        bool isLogical = Session["isLogicalMosad"].ToString().Equals("1");
        DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);


        foreach (DataRow OrderRow in tblResult.Rows)
        {
            DateTime FromDate, ToDate, FromDateArchive, ToDateArchive;
            int Profession = 0;
            DateTime.TryParse(OrderRow["FileFromDate"].ToString(), out FromDate);
            DateTime.TryParse(OrderRow["FileToDate"].ToString(), out ToDate);
            int.TryParse(OrderRow["SugFile"].ToString(), out Profession);
            bool hasRequirements = false;
            long TZNumber = long.Parse(OrderRow["TZNumberClalit"].ToString());
            short CheckDigit = short.Parse(OrderRow["SifratBikoretClalit"].ToString());
            long CurrentOrderRowID = long.Parse(OrderRow["OrderRowID"].ToString());

            if (FromDate.Year < 1995)
            {
                FromDateArchive = FromDate;
                DateTime.TryParse("01/01/1996", out FromDate);
                DateTime.TryParse("31/12/1995", out ToDateArchive);
            }
            else
            {
                FromDateArchive = DateTime.MinValue;
                ToDateArchive = DateTime.MinValue;
            }
            if (ToDate.Year > 1995)
            {
                switch (Profession)
                {
                    //physiotherapy visits
                    case 87:
                        hasRequirements = CreateRequrementForPhysioVists(RequestID, CurrentOrderRowID, TZNumber, MosadCode, FromDate, ToDate, isLogical, vMosdotLogic, Profession);
                        break;
                    //taasukatit visits
                    case 4:
                        hasRequirements = CreateRequirementForTaasukatitVisits(RequestID, CurrentOrderRowID, TZNumber, CheckDigit, MosadCode, FromDate, ToDate, isLogical, vMosdotLogic, Profession);
                        break;
                    //comunity visits
                    default:
                        hasRequirements = CreateRequirementForCommunityVisits(RequestID, CurrentOrderRowID, TZNumber, MosadCode, FromDate, ToDate, isLogical, vMosdotLogic, Profession);
                        break;
                }
            }
            // data before 1995 and not taasukatit
            if (FromDateArchive > DateTime.MinValue && Profession != 4)
            {
                CreateRequirementForArchive(RequestID, CurrentOrderRowID, TZNumber, MosadCode, FromDateArchive, ToDateArchive, isLogical, vMosdotLogic, Profession);
            }
            if (hasRequirements)   
            {
                // add Clicks Data Allow service 
                ClicksDataPatients obj = new ClicksDataPatients();
                string ErrorMessage = obj.SetPatientTZToClicks(TZNumber, 1000, User.Identity.Name);
                if (ErrorMessage.Trim().Length > 0)
                {
                    Session["ClicksDataError"] = "1";
                }
            }

        }





    }
    private bool CreateRequirementForCommunityVisits(long RequestID, long CurrentOrderRowID, long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        bool isCreateRequirement = false;
        string OtherMosdot = "";
        string OtherUnits = "";
        CommunityVisitsInfo objVisits = new CommunityVisitsInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));

        blRequirements objCreate = new blRequirements();

        GeneralFunctions objFunc = new GeneralFunctions();
        DateTime RecieveDate;
        int DaysToReceive;
        int rowNumber;
        decimal UrgenTaarifPref;
        objFunc.SetUrgenMekademToTarif(0, out RecieveDate, out UrgenTaarifPref, out DaysToReceive, MosadCode, DateTime.MinValue);

        string ErrorMessage = "";
        DataSet dsResult = objVisits.GetPatientVisits(TZNumber, int.Parse(ViewState["MosadDemog"].ToString()),
         FromDate, ToDate, out OtherMosdot, out OtherUnits, isLogical, vMosdotLogic, MosadCode, 0, out ErrorMessage);

        if (ErrorMessage == "")
        {
            DataView vResult = new DataView(dsResult.Tables[0]);
            DataView vVisits = new DataView(dsResult.Tables[1]);
            vVisits.RowFilter = "DoctorProfessionCode=" + Profession;
            vVisits.Sort = "VisitDate desc";

            vResult.RowFilter = "DoctorProfessionCode=" + Profession;
            vResult.Sort = "RowNumber asc";

            if (vVisits.Count > 0)
            {
                rowNumber = FindMostRecentVisitForResult(vVisits, vResult);
                vResult.RowFilter = "RowNumber=" + rowNumber;



                //"RowNumber=" + vVisits[0]["MainRowNumber"].ToString();

            }


            //if (vResult.Count > 0)
            //    vResult.RowFilter = "RowNumber=" + vVisits[1]["MainRowNumber"].ToString();

            else
                vResult.RowFilter = "1=2";
            //vVisits[0]["MainRowNumber"] exists in vResult[i]=vVisits[0]["MainRowNumber"] 
            //if (Profession > 0)
            //    vResult.RowFilter = " and DoctorProfessionCode=" + Profession;
            //else
            //    vResult.RowFilter = "";
            if (vResult.Count > 0)   // if has visits 
            {
                dsUnitsForOrder.UnitsDataTable tblUnitsList = new dsUnitsForOrder.UnitsDataTable();
                for (int i = 0; i < vResult.Count; i++)
                {
                    dsUnitsForOrder.UnitsRow myFileRow = tblUnitsList.NewUnitsRow();
                    myFileRow.UnitCode = int.Parse(vResult[i]["UnitCode"].ToString());
                    myFileRow.DoctorName = vResult[i]["DoctorFullName"].ToString();
                    myFileRow.DoctorProfesion = vResult[i]["DoctorProfessionDesc"].ToString();
                    myFileRow.RowID = int.Parse(vResult[i]["RowNumber"].ToString());
                    myFileRow.DoctorLicense = int.Parse(vResult[i]["DoctorLicense"].ToString());
                    myFileRow.DoctorProfesionCode = int.Parse(vResult[i]["DoctorProfessionCode"].ToString());
                    myFileRow.Mosad = int.Parse(vResult[i]["Mosad"].ToString());
                    tblUnitsList.Rows.Add(myFileRow);
                }
                for (int i = 0; i < tblUnitsList.Rows.Count; i++)
                {
                    if (!isCreateRequirement)
                        isCreateRequirement = true;
                    objCreate.CreateRequirementsFromCommunityVisits(RequestID, tblUnitsList, Session["UserName"].ToString(), FromDate.ToString("dd/MM/yyyy"),
                                                 ToDate.ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, 0, i, CurrentOrderRowID);
                }

            }
        }
        return isCreateRequirement;
    }


    private int FindMostRecentVisitForResult(DataView visits, DataView results)
    {
        int result = 0;
        if (visits == null || results == null)
            return 0; //or exception throw   


        if (results.Count == 0)
            return 0;

        if (visits.Count == 0)
            return 0;


        for (int i = 0; i < visits.Count; i++)
        {
            for (int j = 0; j < results.Count; j++)
            {
                if ((int)results[j]["RowNumber"] == (int)visits[i]["MainRowNumber"])
                {
                    result = (int)visits[i]["MainRowNumber"];
                    return result;
                }
            }
        }
        return (int)results[0]["RowNumber"];
    }


    private bool CreateRequrementForPhysioVists(long RequestID, long CurrentOrderRowID, long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        PhysioTherapyInfo objPhysioVisits = new PhysioTherapyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        blRequirements objCreate = new blRequirements();

        string OtherMosdot = "";
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdottoLogical"] == null)
            objCasheManage.GetMosdotLogical();

        string ErrorMessage = "";

        DataSet dsResult = objPhysioVisits.GetPatientPhysioTherapyInfo(TZNumber, FromDate, ToDate, int.Parse(ViewState["MosadDemog"].ToString()), out OtherMosdot, MosadCode, isLogical, vMosdotLogic,out  ErrorMessage );

        if (ErrorMessage == "")
        {
            DataView vUnits = new DataView(dsResult.Tables[0]);
            DataView vVisits = new DataView(dsResult.Tables[1]);
            vVisits.Sort = "EntranceDate DESC";
            if (vVisits.Count > 0)
            {
                vUnits.RowFilter = "UnitCode=" + vVisits[0]["UnitCode"].ToString();
                if (vUnits.Count > 0)
                {
                    string UnitsList, MosdotList;

                    UnitsList = vUnits[0]["UnitCode"].ToString();
                    MosdotList = vUnits[0]["Mosad"].ToString();


                    GeneralFunctions objFunc = new GeneralFunctions();
                    DateTime RecieveDate;
                    int DaysToReceive;
                    decimal UrgenTaarifPref;
                    objFunc.SetUrgenMekademToTarif(0, out RecieveDate, out UrgenTaarifPref, out DaysToReceive, MosadCode, DateTime.MinValue);

                    objCreate.CreateRequirementsFromPhysioTherapy(RequestID, UnitsList, Session["UserName"].ToString(), FromDate.ToString("dd/MM/yyyy"), ToDate.ToString("dd/MM/yyyy"), RecieveDate, DaysToReceive, UrgenTaarifPref, 0, MosdotList, CurrentOrderRowID);

                    return true;
                }
                return false;
            }
            else
                return false;
        }
        else
            return false;

    }

    private bool CreateRequirementForTaasukatitVisits(long RequestID, long CurrentOrderRowID, long TZNumber, short CheckDigit, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        TasukatitLastVisitInfo obj = new TasukatitLastVisitInfo();
        string ErrorMessage = "";
        DataTable tblRRsult = obj.GetPatientTasukatitLastVisitInfo(TZNumber, CheckDigit, int.Parse(ViewState["GeneralMosad"].ToString()), User.Identity.Name, isLogical, vMosdotLogic,out ErrorMessage);
        if (tblRRsult.Rows.Count > 0)   // has taasukatit visit 
        {
            dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
            dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();
            dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
            dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();
            blRequirements objRequirements = new blRequirements();

            blBLOrdersManage objCreate = new blBLOrdersManage();
            int DefaultUnitCode, InnerStatus, FileType, DeliveryType, TaarifType, FreePageQty, SystemCode = 10, TaasukatitUnitCode, ClinicMosad;
            decimal TarifCost;
            DateTime LastVisitDate;
            DateTime.TryParse(tblRRsult.Rows[0]["LastVisitDate"].ToString(), out LastVisitDate);
            int.TryParse(tblRRsult.Rows[0]["UnitCode"].ToString(), out TaasukatitUnitCode);
            int.TryParse(tblRRsult.Rows[0]["Mosad"].ToString(), out ClinicMosad);
            SetDefaultValues(MosadCode, SystemCode, out DefaultUnitCode, out DeliveryType, out FileType, out InnerStatus);
            CheckTarifForRequesterGroup(RequestID, SystemCode, out TaarifType);
            CalculateTarif(MosadCode, out TarifCost, TaarifType, out FreePageQty);

            RequirementsRow.ClientRecievingDate = DateTime.MinValue;
            RequirementsRow.CommentToRequester = "";
            RequirementsRow.CommentToUnit = "";
            if (LastVisitDate > DateTime.MinValue)
                RequirementsRow.Comments = "ביקור אחרון היה בתאריך " + LastVisitDate.ToString("dd/MM/yyyy");
            else
                RequirementsRow.Comments = "";
            RequirementsRow.ConfidenceVisit = 0;

            RequirementsRow.CopierCode = 0;
            RequirementsRow.CreateUser = Session["UserName"].ToString();
            RequirementsRow.Date4PaymentLetter = DateTime.MinValue; ;
            RequirementsRow.DaysToClinicRecieve = 0;
            RequirementsRow.DeliveryType = DeliveryType == 0 ? (byte)13 : (byte)DeliveryType;

            RequirementsRow.DiskQty = 0;
            RequirementsRow.DoctorID = 0;
            RequirementsRow.DoctorLicenseNumber = 0;
            RequirementsRow.FileFromDate = FromDate;
            RequirementsRow.FileToDate = ToDate;
            RequirementsRow.FileType = FileType == 0 ? (byte)25 : (byte)FileType;    // general taasukatit code 

            RequirementsRow.PaymentType = TaarifType == 0 ? 51004 : TaarifType;
            RequirementsRow.FreePagesQy = FreePageQty;
            RequirementsRow.MainTarifCost = TarifCost;


            RequirementsRow.FromClinicReceiveDate = DateTime.MinValue;



            RequirementsRow.PDFContactPerson = "";
            RequirementsRow.PageQty = 0;
            RequirementsRow.PagesCost = 0;

            RequirementsRow.PrintOptionCode = 1;

            RequirementsRow.SugMirpaaMikumFileGroup = 0;
            RequirementsRow.SystemCode = SystemCode;

            RequirementsRow.UpdateUser = Session["UserName"].ToString();
            RequirementsRow.UrgenTaarifType = 0;
            RequirementsRow.isAutoLetterDevelope = 0;
            RequirementsRow.isExceptionalTaarif = 0;

            RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
            RequirementsRow.Status = 1;
            RequirementsRow.DoctorLicenseNumber = 0;
            RequirementsRow.isAutoLetterDevelope = 0;
            RequirementsRow.RequestID = RequestID;

            RequirementsRow.DiscountPersent = 0;
            RequirementsRow.isInternal = 0;
            RequirementsRow.SugMirpaaMikumFileGroup = 0;
            RequirementsRow.DiskBasicTaarifCost = 0;

            RequirementsRow.UnitCode = TaasukatitUnitCode > 0 ? TaasukatitUnitCode : MosadCode;  // because of archive 
            RequirementsRow.MosadCode = ClinicMosad > 0 ? ClinicMosad : MosadCode;
            RequirementsRow.InnerStatus = 2;// (byte)InnerStatus;

            long NewRequieremntID = objRequirements.CreateRequirement(RequirementsRow, CurrentOrderRowID);
            if (NewRequieremntID > 0)
            {


                RequirementsAdditionalFieldsRow.RequirementId = NewRequieremntID;
                RequirementsAdditionalFieldsRow.AdministrationCode = 0;//RequirementInfo.GetAdministrationCode();
                RequirementsAdditionalFieldsRow.IsOriginalFile = 0;
                RequirementsAdditionalFieldsRow.DeleteReasonCode = 0;

                objRequirements.CreateRequirementAdditionalFields(RequirementsAdditionalFieldsRow);
                objRequirements.UpdateRequestedFileTypes(NewRequieremntID, Profession.ToString(), true);



            }
        }

        return tblRRsult.Rows.Count > 0;
    }

    private void CreateRequirementForArchive(long RequestID, long CurrentOrderRowID, long TZNumber, int MosadCode, DateTime FromDate, DateTime ToDate, bool isLogical, DataView vMosdotLogic, int Profession)
    {
        dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();
        dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();
        blRequirements objRequirements = new blRequirements();

        blBLOrdersManage objCreate = new blBLOrdersManage();
        int DefaultUnitCode, InnerStatus, FileType, DeliveryType, TaarifType, FreePageQty, SystemCode = 4;
        decimal TarifCost;
        SetDefaultValues(MosadCode, SystemCode, out DefaultUnitCode, out DeliveryType, out FileType, out InnerStatus);
        CheckTarifForRequesterGroup(RequestID, SystemCode, out TaarifType);
        CalculateTarif(MosadCode, out TarifCost, TaarifType, out FreePageQty);

        RequirementsRow.ClientRecievingDate = DateTime.MinValue;
        RequirementsRow.CommentToRequester = "";
        RequirementsRow.CommentToUnit = "";
        RequirementsRow.Comments = "";
        RequirementsRow.ConfidenceVisit = 0;

        RequirementsRow.CopierCode = 0;
        RequirementsRow.CreateUser = Session["UserName"].ToString();
        RequirementsRow.Date4PaymentLetter = DateTime.MinValue; ;
        RequirementsRow.DaysToClinicRecieve = 0;
        RequirementsRow.DeliveryType = DeliveryType == 0 ? (byte)13 : (byte)DeliveryType;

        RequirementsRow.DiskQty = 0;
        RequirementsRow.DoctorID = 0;
        RequirementsRow.DoctorLicenseNumber = 0;
        RequirementsRow.FileFromDate = FromDate;
        RequirementsRow.FileToDate = ToDate;
        RequirementsRow.FileType = FileType == 0 ? (byte)135 : (byte)FileType;    // general archive code 

        RequirementsRow.PaymentType = TaarifType == 0 ? 51004 : TaarifType;
        RequirementsRow.FreePagesQy = FreePageQty;
        RequirementsRow.MainTarifCost = TarifCost;


        RequirementsRow.FromClinicReceiveDate = DateTime.MinValue;



        RequirementsRow.PDFContactPerson = "";
        RequirementsRow.PageQty = 0;
        RequirementsRow.PagesCost = 0;

        RequirementsRow.PrintOptionCode = 1;

        RequirementsRow.SugMirpaaMikumFileGroup = 0;
        RequirementsRow.SystemCode = SystemCode;

        RequirementsRow.UpdateUser = Session["UserName"].ToString();
        RequirementsRow.UrgenTaarifType = 0;
        RequirementsRow.isAutoLetterDevelope = 0;
        RequirementsRow.isExceptionalTaarif = 0;

        RequirementsRow.Date4PaymentLetter = DateTime.MinValue;
        RequirementsRow.Status = 1;
        RequirementsRow.DoctorLicenseNumber = 0;
        RequirementsRow.isAutoLetterDevelope = 0;
        RequirementsRow.RequestID = RequestID;

        RequirementsRow.DiscountPersent = 0;
        RequirementsRow.isInternal = 0;
        RequirementsRow.SugMirpaaMikumFileGroup = 0;
        RequirementsRow.DiskBasicTaarifCost = 0;

        RequirementsRow.UnitCode = DefaultUnitCode;  // because of archive 
        RequirementsRow.MosadCode = MosadCode;
        RequirementsRow.InnerStatus = (byte)InnerStatus;

        long NewRequieremntID = objRequirements.CreateRequirement(RequirementsRow, CurrentOrderRowID);
        if (NewRequieremntID > 0)
        {


            RequirementsAdditionalFieldsRow.RequirementId = NewRequieremntID;
            RequirementsAdditionalFieldsRow.AdministrationCode = 0;//RequirementInfo.GetAdministrationCode();
            RequirementsAdditionalFieldsRow.IsOriginalFile = 0;
            RequirementsAdditionalFieldsRow.DeleteReasonCode = 0;

            objRequirements.CreateRequirementAdditionalFields(RequirementsAdditionalFieldsRow);
            objRequirements.UpdateRequestedFileTypes(NewRequieremntID, Profession.ToString(), true);



        }
    }

    protected void lnkOrderFormTypes_Click(object sender, EventArgs e)
    {
        LinkButton btnTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        grdResult.SelectedIndex = tmpRow.RowIndex;
        int OrderNumber = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values["OrderNumber"].ToString());
        long TZNumber = long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values["TZNumberClalit"].ToString());
        string FullName = grdResult.DataKeys[tmpRow.RowIndex].Values["LastNameHeb"].ToString().Trim() + " " + grdResult.DataKeys[tmpRow.RowIndex].Values["FirstNameHeb"].ToString().Trim();
        blBLOrdersManage objOrder = new blBLOrdersManage();
        DataSet dsDPTables = objOrder.GetOrderGeneralDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterGroup"].ToString()), TZNumber, OrderNumber);
        OrderFormTypes.GetDataFromOrder(OrderNumber, dsDPTables, grdResult.DataKeys[tmpRow.RowIndex].Values["FullTZnumber"].ToString(), FullName);
        mpeOrderFormTypes.Show();
    }

    private string FileUpload(string SourceFileName, long RequestID)
    {
        FileInfo FileProp = new FileInfo(SourceFileName);
        string FileName = "";
        string DirPath = ConfigurationManager.AppSettings["RequestAttachmentsDir"] + "Mosad" + ViewState["GeneralMosad"].ToString() + "\\Request" + RequestID.ToString();
        if (!Directory.Exists(DirPath))
            Directory.CreateDirectory(DirPath);

        FileName = DirPath + "\\" + FileProp.Name;
        try
        {
            File.Copy(SourceFileName, FileName);
            FileName = "\\Request" + RequestID.ToString() + "\\" + FileProp.Name;
        }
        catch
        {
            FileName = "";
        }

        return FileName;
    }


    protected void btnCreateUpdateRequest_Click(object sender, EventArgs e)
    {
        Button btnTemp = (Button)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        grdResult.SelectedIndex = tmpRow.RowIndex;
        DropDownList tmpDrop = (DropDownList)tmpRow.FindControl("sltStatus");
        if (tmpDrop != null)
        {
            if (tmpDrop.SelectedIndex > 0) //  choosen existing request
            {
                SetNavigationRule();
                string RequestID = tmpDrop.SelectedValue.ToString();
                Response.Redirect("RequestMainForm.aspx?RequestID=" + RequestID);
            }
            else // create new request 
            {
                CreateRequestWin(tmpRow.RowIndex);

            }

        }
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        int RowIndex = -1;
        //try
        //{
        RowIndex = int.Parse(ViewState["CurrentGridRowNumber"].ToString());
        grdResult.SelectedIndex = RowIndex;
        ViewState["CurrentGridRowNumber"] = -1;
        SetNavigationRule();
        CreateNewRequest(RowIndex);

        //}
        //catch 
        //{
        //    ViewState["CurrentGridRowNumber"] = -1;

        //}


    }
    private void CalculateTarif(int MosadCode, out decimal CurrentTaarifCost, int TarifType, out int FreePageQty)
    {
        CurrentTaarifCost = 0;
        FreePageQty = 0;

        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["tarifs"] == null)
            objCasheManage.GetTarifs();

        DataView vTarifs = new DataView((DataTable)HttpContext.Current.Cache["tarifs"]);

        DataView vResult = objblSysTablesGeneral.GetCurrentTarifInfo(vTarifs, DateTime.Today.ToString(), TarifType, MosadCode, int.Parse(ViewState["ZakautCodeTaarif"].ToString()), int.Parse(ViewState["MosadDemog"].ToString()), 0);

        if (vResult.Count > 0)
        {
            FreePageQty = int.Parse(vResult[0]["ToPageNumber"].ToString());
            CurrentTaarifCost = decimal.Parse(vResult[0]["TotalCost"].ToString());

        }


    }
    private void SetDefaultValues(int MosadCode, int SystemCode, out int DefaultUnitCode, out int DeliveryType, out int FileType, out int InnerStatus)
    {
        DefaultUnitCode = MosadCode;
        InnerStatus = 99; FileType = 0; DeliveryType = 1;
        blRequirements objRequirements = new blRequirements();
        DataView vDefaults = new DataView(objRequirements.GetRequirementDefaultValues(MosadCode, SystemCode).Tables[0]);
        vDefaults.RowFilter = "ValueCode='DefaultUnit'";
        if (vDefaults.Count > 0)
        {
            char[] delimiter = new char[1] { ':' };
            string[] VList = vDefaults[0]["Value"].ToString().Split(delimiter);
            DefaultUnitCode = int.Parse(VList[0]);

        }
        vDefaults.RowFilter = "ValueCode='DefaultInnerStatus'";
        if (vDefaults.Count > 0)
        {
            InnerStatus = int.Parse(vDefaults[0]["Value"].ToString());

        }
        vDefaults.RowFilter = "ValueCode='DefaultDeliveryCode'";
        if (vDefaults.Count > 0)
        {
            DeliveryType = int.Parse(vDefaults[0]["Value"].ToString());

        }


        vDefaults.RowFilter = "ValueCode='DefaultMainFileType'";
        if (vDefaults.Count > 0)
        {
            FileType = int.Parse(vDefaults[0]["Value"].ToString());

        }

    }
    private void CheckTarifForRequesterGroup(long RequestID, int SystemCode, out int TaarifType)
    {
        TaarifType = 0;
        blRequests objblRequests = new blRequests();

        try
        {

            TaarifType = objblRequests.CheckTarifForRequesterGroup(RequestID, SystemCode);


        }
        catch
        {
            TaarifType = 0;
        }

    }
    protected void lnkTouristTZNumber_Click(object sender, EventArgs e)
    {
        LinkButton btnTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        int OrderNumber = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values["OrderNumber"].ToString());
        string BLOrderNumbers = grdResult.DataKeys[tmpRow.RowIndex].Values["BLOrderNumbers"].ToString();
        CheckClalitTZnumber.FormInit(OrderNumber, BLOrderNumbers);
        mpeCheckClalitTZnumber.Show();
    }
    private void SetNavigationRule()
    {
        dsSiteNavigation.NavigateURLDataTable tblURL = new dsSiteNavigation.NavigateURLDataTable();
        tblURL.AddNavigateURLRow(HttpContext.Current.Request.Url.AbsoluteUri, grdResult.PageIndex, ((HtmlInputHidden)scrollPos).Value, "RequestMainForm", "BLOrdersManage", grdResult.SelectedIndex);
        Session["PageNavigation"] = tblURL;
    }
    private void GetNavigationRule()
    {
        if (Session["PageNavigation"] != null)
        {
            dsSiteNavigation.NavigateURLDataTable tblURL = (dsSiteNavigation.NavigateURLDataTable)Session["PageNavigation"];
            DataRow[] Result = tblURL.Select("FromPageName='BLOrdersManage'");
            if (Result.Length > 0)
            {

                grdResult.PageIndex = int.Parse(Result[0]["PageNumber"].ToString());
                grdResult.SelectedIndex = int.Parse(Result[0]["GridRowIndex"].ToString());
                scrollPos.Value = Result[0]["ScrollPosition"].ToString();

                ClientScript.RegisterStartupScript(this.GetType(), this.GetType().Name, "setScrollFromCache();", true);

            }
            Session["PageNavigation"] = null;
        }

    }
    private void SendFileToOT(DataTable tblResult)
    {
        if (tblResult.Rows.Count > 0)
        {
            OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
            long CurrentRow = 0;
            long.TryParse(tblResult.Rows[0]["NewDocID"].ToString(), out CurrentRow);
            objOT.RunOTProcess(CurrentRow, tblResult.Rows[0]["DocTableName"].ToString());
        }

    }


}