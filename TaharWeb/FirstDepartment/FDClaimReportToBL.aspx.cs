using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using DALLibrary.DataSets;
using System.Text;
using System.Text.RegularExpressions;
using System.Drawing;
using System.IO;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Data;
using System.Threading;


public partial class FirstDepartment_FDClaimReportToBL : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        divYesNo.Attributes["style"] = "display:none;";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 203, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();
        ViewState["ActivityCode"] = 0;
        ViewState["CurrentGridRowID"] = -1;
        ViewState["SortOrder"] = "CreateDate desc";
        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] =  ConfigurationManager.AppSettings["PageSize"];
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ClearFields();
        SetSearchParams();
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        InitReportSearchControls();
        ClearFieldsSearch();
        SearchReports();
    }

    private void SetSearchParams()
    {
        dsFDSearchParamas.FDSearchParamsDataTable SearchTable = new dsFDSearchParamas.FDSearchParamsDataTable();
        dsFDSearchParamas.FDSearchParamsRow SearchRow = SearchTable.NewFDSearchParamsRow();
        SearchRow.FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue.AddYears(1900);
        SearchRow.ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        SearchRow.CurrentMosad = int.Parse(ViewState["GeneralMosad"].ToString());
        SearchRow.MosadCode = int.Parse(inpMosadList.SelectedValue);
        SearchRow.ReportType = 101;
        Session["ClaimSearchParams"] = SearchRow;
    }

    private void ClearFields()
    {
        inpFromDate.Text = DateTime.Today.AddMonths(-1).ToString("01/MM/yyyy");
        inpToDate.Text = DateTime.Today.AddMonths(-1).ToString(DateTime.DaysInMonth(DateTime.Today.AddMonths(-1).Year, DateTime.Today.AddMonths(-1).Month) + "/MM/yyyy");

    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();

    }

    private bool ValidateField()
    {
        string Error = "";

        if (!(inpFromDate.Text.Trim().Length == 0 && inpToDate.Text.Trim().Length == 0))
        {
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
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage(Error,true);
            
            return false;
        }

        return true;
    }


    private void ViewMessage(string Message,bool isError)
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:550px;display:inline";
        lblMessage.Text = Message;
        lblMessage.CssClass = isError ? "NewsHeadUrgen" : "NewsHead";
    }

    private void HideGrid()
    {
        trNoRowsMesage.Visible = false;
    }



    protected void btnListToExcel_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {

            SetSearchParams();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);

        }
    }

    #region Reports Managment block
    private void InitReportSearchControls()
    {
        blFDClaimsManage objblFD = new blFDClaimsManage();
        DataSet dsResult = objblFD.GetSearchReportParams();
        BindDataUtils.BuildAjaxComboBoxWithOption(dsResult.Tables["CreatorsList"], inpCreatorsList, dsResult.Tables["CreatorsList"].Columns[0].ColumnName, dsResult.Tables["CreatorsList"].Columns[1].ColumnName, "", "", "הכל");
        BindDataUtils.BuildAjaxComboBoxWithOption(dsResult.Tables["SendersList"], inpSendersList, dsResult.Tables["SendersList"].Columns[0].ColumnName, dsResult.Tables["SendersList"].Columns[1].ColumnName, "", "", "הכל");

    }

    private bool CheckDates()
    {
        string Error = "";
        dsFDSearchParamas.FDSearchReportsParamRow SearchRow = (dsFDSearchParamas.FDSearchReportsParamRow)Session["ReportsSearchParams"];

        try
        {
            if (SearchRow.FromDate > SearchRow.ToDate)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (SearchRow.ToDate > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage(Error, true);
            
            return false;
        }
        return true;
    }


    private void SearchReports()
    {
        SetSearchReportsParams();

        dsFDSearchParamas.FDSearchReportsParamRow SearchRow = (dsFDSearchParamas.FDSearchReportsParamRow)Session["ReportsSearchParams"];
        if (CheckDates())
        {
            GetData();
        }
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        SearchReports();
    }


    private void SendReportToBLandOT()
    {
        long ReportRowID = 0;// add data from future grid
        string ReportFileName = "";
        OTProcessFunctions objOT = new OTProcessFunctions(Session["UserDomain"].ToString() + "/" + Session["UserName"].ToString(), int.Parse(Session["UserMosad"].ToString()));
        if (SendToBTLFolder(ReportFileName))
        {
            // objOT.RunOTProcess(ReportRowID, "Tbl_ReportSendingLog");
        }
    }
    private bool SendToBTLFolder(string ReportFileName)
    {
        //FDClaimsDetails FDParams;
        FDClaimsDetails FDParams = new FDClaimsDetails();
        String TempPDFFilespath = FDParams.FDTempPDFFiles;
        String CyberArcToBTLpath = FDParams.FDCyberArcToBTL;
        bool res = true;

        if (File.Exists(TempPDFFilespath + ReportFileName))
        {
            File.Copy(TempPDFFilespath + ReportFileName, CyberArcToBTLpath + ReportFileName, true);
        }

        res = File.Exists(CyberArcToBTLpath + ReportFileName);

        return res;
    }

    protected void btnClearSearch_Click(object sender, EventArgs e)
    {
        ClearFieldsSearch();
        SearchReports();
    }

    private void ClearFieldsSearch()
    {
        inpFromDateSearch.Text = DateTime.Today.AddMonths(-6).ToString("dd/MM/yyyy");
        inpToDateSearch.Text = DateTime.Today.ToString("dd/MM/yyyy");
        inpActivityType.SelectedIndex = 0;
        inpSendersList.SelectedIndex = 0;
        inpCreatorsList.SelectedIndex = 0;
        inpReportFileName.Text = "";

        ViewState["SortOrder"] = "CreateDate desc";
    }
    private void SetSearchReportsParams()
    {
        dsFDSearchParamas.FDSearchReportsParamDataTable SearchTable = new dsFDSearchParamas.FDSearchReportsParamDataTable();
        dsFDSearchParamas.FDSearchReportsParamRow SearchRow = SearchTable.NewFDSearchReportsParamRow();
        SearchRow.FromDate = inpFromDateSearch.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDateSearch.Text) : DateTime.MinValue.AddYears(1900);
        SearchRow.ToDate = inpToDateSearch.Text.Trim().Length > 0 ? DateTime.Parse(inpToDateSearch.Text) : DateTime.Today;
        SearchRow.ActivityType = int.Parse(inpActivityType.SelectedValue);
        SearchRow.CreatorUserName = inpCreatorsList.SelectedValue;
        SearchRow.SenderUserName = inpSendersList.SelectedValue;
        SearchRow.ReportFileName = inpReportFileName.Text;
        Session["ReportsSearchParams"] = SearchRow;
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        DataRow tmpRow = (DataRow)Session["ReportsSearchParams"];
        tmpRow["OrderByText"] = ViewState["SortOrder"].ToString();
        Session["ReportsSearchParams"] = tmpRow;
        SetDataOnGrid();

    }
    private void GetData()
    {
        blFDClaimsManage objblFD = new blFDClaimsManage();

        dsFDSearchParamas.FDSearchReportsParamRow SearchRow = (dsFDSearchParamas.FDSearchReportsParamRow)Session["ReportsSearchParams"];
        DataTable tblResult = objblFD.GetReportsListForSending(SearchRow, 1).Tables[0];
        Session["ReportsManageResult"] = tblResult;
        SetDataOnGrid();


    }

    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["ReportsManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        ltrPages.Text = "";
        lblPagesText.Text = "";
        lblResultMsg.Text = "";

        if (grdResult.Rows.Count > 0)
        {
            //trNoRowsMesage.Visible = false;
            lblSearchResult.Text = "רשימת דוחות שהופקו במערכת ";
            tblPaging.Visible = true;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דוחות ";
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
        else
        {
            lblSearchResult.Text = "לא נמצאו דוחות בתחום הנבחר";
            //trNoRowsMesage.Visible = true;
        }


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
    protected void lnkViewReport_Click(object sender, EventArgs e)
    {
        LinkButton tmpLink = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)tmpLink.Parent.Parent;
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "GetExcelReport(" + grdResult.DataKeys[tmpRow.RowIndex]["ReportID"].ToString() + ");", true);
    }

    protected void btnCreateFinish_Click(object sender, EventArgs e)
    {
        ViewMessage("דוח הופק בהצלחה",false);
        ClearFieldsSearch();
        SearchReports();
    }
    protected bool isView(object SenderName)
    {
        return (SenderName.ToString().Trim().Length == 0);
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        Button tmpButt = (Button)sender;
        GridViewRow tmpRow = (GridViewRow)tmpButt.Parent.Parent;
        ViewState["ActivityCode"] = 2;
        ViewState["CurrentGridRowID"] = tmpRow.RowIndex;
        divYesNo.Attributes["style"] = "position:absolute;top:300px;left:550px;display:inline;height:110px;width:500px;";
        lblSavemessage.Text = " האם ברצונך למחוק דוח " + grdResult.DataKeys[tmpRow.RowIndex]["OTFileName"].ToString() +"?";
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        Button tmpButt = (Button)sender;
        GridViewRow tmpRow = (GridViewRow)tmpButt.Parent.Parent;
        ViewState["ActivityCode"] = 1;
        ViewState["CurrentGridRowID"] = tmpRow.RowIndex; //grdResult.DataKeys[tmpRow.RowIndex]["ReportID"].ToString();
        divYesNo.Attributes["style"] = "position:absolute;top:300px;left:550px;display:inline;height:110px;width:500px;";
        lblSavemessage.Text = " האם ברצונך לשלוח דוח " + grdResult.DataKeys[tmpRow.RowIndex]["OTFileName"].ToString() + " לביטוח לאומי?";
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        blFDClaimsManage objFD = new blFDClaimsManage();
        int GridRowIndex = 0;
        
        if (!ViewState["CurrentGridRowID"].ToString().Equals("-1"))
        {
            GridRowIndex = (int)ViewState["CurrentGridRowID"];
            long ReportID = 0;
            long.TryParse(grdResult.DataKeys[GridRowIndex]["ReportID"].ToString(), out ReportID);
            bool isSuccess = true;
            if (ReportID > 0)
            {
                string filePath = grdResult.DataKeys[GridRowIndex]["ReportFilePath"].ToString()+ grdResult.DataKeys[GridRowIndex]["OTFileName"].ToString();
                string ReportFileName = grdResult.DataKeys[GridRowIndex]["OTFileName"].ToString();
                switch (ViewState["ActivityCode"].ToString())
                {
                    case "1": //  send report 
                        FDClaimsDetails FDParams = new FDClaimsDetails();
                        String CyberArcToBTLpath = FDParams.FDCyberArcToBTL;

                        try
                        {
                            if (File.Exists(filePath))
                                File.Copy(filePath, CyberArcToBTLpath + ReportFileName, true);
                            objFD.UpdateReportSendingLog(ReportID, 1, Session["UserName"].ToString());

                        }
                        catch 
                        {
                            ViewMessage("תקלה בשליחת דוח לביטוח לאומי",true) ;
                            isSuccess = false;
                        }
                      

                        break;
                    case "2": // delete report
                       
                        try
                        {
                            if (File.Exists(filePath))
                                File.Delete(filePath);
                            objFD.UpdateReportSendingLog(ReportID, 2, Session["UserName"].ToString());

                        }
                        catch
                        {
                            ViewMessage("תקלה במחיקת הדוח", true);
                            isSuccess = false;
                        }
                        break;
                    default:
                        break;
                }
                if(isSuccess)
                    SearchReports();
            }
            ViewState["CurrentGridRowID"] = -1;
        }
    }
        #endregion



    }