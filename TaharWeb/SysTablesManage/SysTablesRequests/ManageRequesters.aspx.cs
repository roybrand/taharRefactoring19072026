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

public partial class ManageRequesters : System.Web.UI.Page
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
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 43, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        blSecurity objblSecurity = new blSecurity();        
        WriteToLog();
        ViewState["SortOrder"] = "RequesterName";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());// big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        lnkClalMosdi.Visible = Session["isLogicalMosad"].ToString().Equals("0") && objblSecurity.IsObjectPermittedForUser(lnkClalMosdi.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        ClearFields();
        grdResult.DataSource = null;
        grdResult.DataBind();
        
        lnkCreateRequester.Visible = objblSecurity.IsObjectPermittedForUser(lnkCreateRequester.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        //lnkClalMosdi.Visible = objblSecurity.IsObjectPermittedForUser(lnkClalMosdi.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());        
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
        DataRow tmpRow = (DataRow)Session["RequestersSearchParams"];
        tmpRow["OrderByText"] = ViewState["SortOrder"].ToString();
        Session["RequestersSearchParams"] = tmpRow;
        SetDataOnGrid();
       
    }
    private void SetSearchParams()
    {
        dsTbl_RequestersForSearch.Tbl_RequestersForSearchDataTable Tbl_RequestersForSearchTable = new dsTbl_RequestersForSearch.Tbl_RequestersForSearchDataTable();
        dsTbl_RequestersForSearch.Tbl_RequestersForSearchRow Tbl_RequestersForSearchRow = Tbl_RequestersForSearchTable.NewTbl_RequestersForSearchRow();


        Tbl_RequestersForSearchRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
        Tbl_RequestersForSearchRow.RequesterGroup = int.Parse(inpRequesterGroup.SelectedValue);
        Tbl_RequestersForSearchRow.RequesterGroupDesc = inpRequesterGroup.SelectedItem.Text;
        Tbl_RequestersForSearchRow.RequesterName = inpRequesterName.Text;

        Tbl_RequestersForSearchRow.isDebt = inpDept.Checked ? (byte)1 : (byte)0;
        Tbl_RequestersForSearchRow.isDebtDesc = inpDept.Checked ? "יש" : "ללא חובות";

        Tbl_RequestersForSearchRow.isPermanent = inpPermanent.Checked ? (byte)1 : (byte)0;
        Tbl_RequestersForSearchRow.isPermanentDesc = inpPermanent.Checked ? "כן" : "לא";
        Tbl_RequestersForSearchRow.OrderByText = ViewState["SortOrder"].ToString();

        Tbl_RequestersForSearchRow.isDeleted = inpDeleted.Checked ? (byte)1 : (byte)0;
        Tbl_RequestersForSearchRow.isDeletedDesc = inpDeleted.Checked ? "כן" : "לא";

        Session["RequestersSearchParams"] = Tbl_RequestersForSearchRow;

    }
    private void GetData()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();

        dsTbl_RequestersForSearch.Tbl_RequestersForSearchRow Tbl_RequestersForSearchRow = (dsTbl_RequestersForSearch.Tbl_RequestersForSearchRow)Session["RequestersSearchParams"];
        DataTable tblResult = objblSysTablesRequests.GetRequestersBySearch(Tbl_RequestersForSearchRow, Session["isLogicalMosad"].ToString().Equals("1")).Tables[0];
        Session["RequestersManageResult"] = tblResult;
        SetDataOnGrid();


    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["RequestersManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        lnkPrint.Visible = grdResult.Rows.Count > 0;
        ltrPages.Text = "";
        lblPagesText.Text = "";
        lblResultMsg.Text = "";

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            tblPaging.Visible = true;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " גורמים מבקשים ";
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
             lblSearchResult.Text = "לא נמצאו גורמים מבקשים בתחום הנבחר";
            trNoRowsMesage.Visible = true;
        }

       
    }
    private void ClearFields()
    {

        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataSet dsDPTables = objblSysTablesRequests.GetRequesterSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()));
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        if (Session["RequestersSearchParams"] == null)
        {
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestersManage", false, true, null);
            inpDept.Checked = false;
            inpPermanent.Checked = true;
            inpRequesterName.Text = "";
            SetSearchParams();
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["RequestersSearchParams"];
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestersManage", true, true, tmpRow);          
        }

        grdResult.DataSource = null;
        grdResult.DataBind();
        tblPaging.Visible = false;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["RequestersSearchParams"] = null;
        ClearFields();
       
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
        divMessage.Visible = false;

       // checking fields
        if (Error.Trim().Length > 0)
        {
            divMessage.Visible = true;
            lblMessage.Text = Error;
            return false;
        }

        return true;
    }
  
   
    protected void btnRequestNumber_Click(object sender, EventArgs e)
    {
        LinkButton btnTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        string RequesterRowID = grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        string isClali = grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString().Equals("0") ? "1" : "0";
        Response.Redirect("RequesterMainForm.aspx?RequesterRowID=" + RequesterRowID + "&isClali=" + isClali);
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
}
