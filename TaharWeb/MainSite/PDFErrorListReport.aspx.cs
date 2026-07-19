using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Configuration;
using System.Data;


public partial class MainSite_PDFErrorListReport : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
        blSecurity.CreateStructObject(0);     
      
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 68, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["SortOrder"] = "RowID desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big 
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
       
        ClearFields();
        //GetData();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();

    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        SetDataOnGrid();
    }

    private void GetData()
    {
        blPDFFiles objblPDFFiles = new blPDFFiles();
      
        long TZNumber = 0;
        int ErrorType = 0;
        DateTime FromDate, ToDate;
        if (inpTZNumber.Text.Trim().Length > 0)
        {
            long.TryParse(inpTZNumber.Text, out TZNumber);
            if (TZNumber == 0)
                inpTZNumber.Text = "";
            FromDate = DateTime.MinValue;
            ToDate = DateTime.Today;
        }
        else
        {
            DateTime.TryParse(inpFromDate.Text,out FromDate);
            DateTime.TryParse(inpToDate.Text, out ToDate);
        }
        if (inpErrorType.SelectedIndex > 0)
        {
            int.TryParse(inpErrorType.SelectedValue, out ErrorType);
           
        }

        DataSet dsResult = objblPDFFiles.GetPDFErrorList(int.Parse(ViewState["GeneralMosad"].ToString()),TZNumber, FromDate,ToDate,ErrorType);
        Session["PDFErrorManageResult"] = dsResult.Tables[0];
        Session["PDFErrorManageResultTotal"]= dsResult.Tables[1];
        SetDataOnGrid();


    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["PDFErrorManageResult"]);
       
        vResult.Sort = ViewState["SortOrder"].ToString();
       

        grdResult.DataSource = vResult;
        grdResult.DataBind();
       
        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " קבצים ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
          
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                CheckBox tmpcheck = (CheckBox)myRow.FindControl("chkisDelete");
                tmpcheck.Checked = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");
            }
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו קבצים שגוים";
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


    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
   
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        GetData();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetData();
    }

    private void ClearFields()
    {
        blPDFFiles objRequest = new blPDFFiles();
        DataSet dsDPTables = objRequest.GetPDFErrorDPTTables(); 
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpFromDate.Text = DateTime.Today.AddMonths(-1).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        inpTZNumber.Text = "";
    }




    protected void chkisDelete_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpcheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpcheck.Parent.Parent;
        long UploadRowID = long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString());
        int Status = tmpcheck.Checked ? 2 : 0;
        blPDFFiles objblPDFFiles = new blPDFFiles();
        objblPDFFiles.UpdatePDFRowStatus(UploadRowID, Status, 0);  // for deleting 
        GetData();
    }
}