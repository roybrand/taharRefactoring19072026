using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;
using DALLibrary.DataSets;
using System.Text;
using System.Text.RegularExpressions;



public partial class MainSite_RequirementsManagment : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 50, 0, blSecurity.objQueryParams);
    }
    
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "";
        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];        
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());        
        ClearFields();
        SetSearchParams();
        inpRequesterSearch.Attributes.Add("style", "display:none");
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        HideGrid();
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
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdResult, e.SortExpression, ViewState["SortOrder"].ToString());
        DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
        tmpRow["OrderByText"] = ViewState["SortOrder"].ToString();
        Session["RequirementSearchParams"] = tmpRow;
        SetDataOnGrid();
    }
    
    private void SetSearchParams()
    {        
        dsRequirementForSearch.RequirementForSearchParamsDataTable RequirementsTable = new dsRequirementForSearch.RequirementForSearchParamsDataTable();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsTable.NewRequirementForSearchParamsRow();
        RequirementsForSearchRow.FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue.AddYears(1900);
        RequirementsForSearchRow.ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        RequirementsForSearchRow.RequesterGroup = short.Parse(inpRequesterGroup.SelectedValue);
        RequirementsForSearchRow.Requester = int.Parse(inpRequester.SelectedValue);
        RequirementsForSearchRow.RequesterGroupDesc = inpRequesterGroup.SelectedItem.Text;
        RequirementsForSearchRow.RequesterDesc = inpRequester.SelectedItem.Text;

        Session["RequirementSearchParams"] = RequirementsForSearchRow;
    }
    private void GetData()
    {       
        lblSearchResult.ForeColor = System.Drawing.Color.Black;
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            blRequirements objReuirement = new blRequirements();
            dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];

            //DateTime DateFrom = DateTime.Parse(inpFromDate.Text);
            //DateTime DateTo = DateTime.Parse(inpToDate.Text);


            DataTable tblResult = objReuirement.GetRequirementsForMashhabat(RequirementsForSearchRow).Tables[0];
            Session["RequirementSearchResult"] = tblResult;
            //if(!(toExcel))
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
        DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
        DataView vResult = new DataView((DataTable)Session["RequirementSearchResult"]);
        
        if(ViewState["SortOrder"] != null && ViewState["SortOrder"] != "")
            vResult.Sort = ViewState["SortOrder"].ToString();
        
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        grdResult.Visible = true;
                
        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;            
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            lnkPrint.Visible = true;
        }                               
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות בתחום המבוקש";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            lnkPrint.Visible = false;
        }
        
        int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
        if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
            PageNumber++;
        ViewState["TotalPageQty"] = PageNumber;
        GridView grdTemp;        
        grdTemp = grdResult;
        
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
       

        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 0);
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        if (Session["RequirementSearchParams"] == null)
        {
            inpFromDate.Text = "";
            inpToDate.Text = "";
            inpRequester.SelectedIndex = 0;
            inpRequesterGroup.SelectedIndex = 0;
            inpRequesterSearch.Text = "";
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
            tmpRow["FromDate"] = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue.AddYears(1900);
            tmpRow["ToDate"] = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
            inpFromDate.Text = "";
            inpToDate.Text = "";
        }

        ViewState["SortOrder"] = "";
    }
      
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["RequirementSearchParams"] = null;
        ClearFields();
        HideGrid();
        //GetData();                
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            grdResult.PageIndex = 0;
            SetSearchParams();
            ViewState["SortOrder"] = "";
            GetData();                        
        }
    }
    private bool ValidateField()
    {
        string Error = "";
       

        //inpFromDate.Text = Utils.BuildDate(inpFromDate.Text);
        //inpToDate.Text = Utils.BuildDate(inpToDate.Text);


        if (!(inpFromDate.Text.Trim().Length == 0 && inpToDate.Text.Trim().Length == 0))
        {

            //Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה לבחור טווח תאריכים ";        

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
        else if (int.Parse(inpRequester.SelectedValue) == 0)
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "להפקת הדוח יש לבחור גורם מבקש ספציפי";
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
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
    
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //if (e.Row.RowType == DataControlRowType.DataRow)
        //{
        //    HyperLink tmpHyperLink = (HyperLink)e.Row.FindControl("lnkRequirement");

        //    if (grdResult.DataKeys[e.Row.RowIndex].Values[1].ToString().Equals("1"))
        //    {
        //        tmpHyperLink.NavigateUrl = "../MainSite/RequirementFatherMainForm.aspx?RequirementID=" + grdResult.DataKeys[e.Row.RowIndex].Values[0].ToString();
        //        e.Row.Cells[1].BackColor = System.Drawing.Color.LightSkyBlue;
        //        tmpHyperLink.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה מרוכזת', this.href,555,920)";
        //    }
        //    else
        //    {
        //        tmpHyperLink.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequirementID=" + grdResult.DataKeys[e.Row.RowIndex].Values[0].ToString();
        //        tmpHyperLink.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה', this.href,555,920)";
        //    }
        //}
    }

    private void HideGrid()
    {
        grdResult.Visible = false;
        lnkPrint.Visible = false;
       
        trNoRowsMesage.Visible = false;
        lblResultMsg.Visible = false;
        tblPaging.Visible = false;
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
        DataSet dsDPTTableRequesters = new DataSet();
        dsDPTTableRequesters.Tables.Add(dsDPTables.Tables[1].Copy());

        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTTableRequesters);
        //inpRequester.DataSource = dsDPTables.Tables[1];
        //inpRequester.DataBind();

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
    // Requester Search TextBox
    protected void inpRequesterSearch_TextChanged(object sender, EventArgs e)
    {
        CheckRequesterString();
    }
    protected void btnCheckRequester_Click(object sender, EventArgs e)
    {
        CheckRequesterString();
    }
    private void CheckRequesterString()
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none;text-align:center";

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
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;text-align:center";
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
}

