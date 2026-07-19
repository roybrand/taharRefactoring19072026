using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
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

public partial class MainSite_RequirementsUndoneAUtoStat : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 61, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "CreateDate";
        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        HideGrid();
        SetSearchParams();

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
    private void GetData()
    {
        lblSearchResult.ForeColor = System.Drawing.Color.Black;
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        //if (timespan.TotalSeconds >= minTimeRequest)
        //{
            blRequirements objReuirement = new blRequirements();
            DataTable tblResult = objReuirement.GetUndoneRequirementAutoStat(DateTime.Parse(inpFromDate.Text), DateTime.Parse(inpToDate.Text), int.Parse(ViewState["GeneralMosad"].ToString()),inpViewed.Checked?1:0).Tables[0];
            Session["RequirementUndoSearchResult"] = tblResult;
            //if(!(toExcel))
            SetSearchParams();
            SetDataOnGrid();
        //}
        //else
        //{
        //    trNoRowsMesage.Visible = true;
        //    lblSearchResult.ForeColor = System.Drawing.Color.Red;
        //    lblSearchResult.Text = "לקבלת תוצאות חדשות יש להמתין " + ConfigurationManager.AppSettings["MinRequestTimeSpanSec"] + " שניות";
        //}
        Session["LastRequestTime"] = DateTime.Now;


    }
    private void SetSearchParams()
    {
        dsRequirementForSearch.RequirementForSearchParamsDataTable RequirementsTable = new dsRequirementForSearch.RequirementForSearchParamsDataTable();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsTable.NewRequirementForSearchParamsRow();
        RequirementsForSearchRow.FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue.AddYears(1900);
        RequirementsForSearchRow.ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        RequirementsForSearchRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
        RequirementsForSearchRow.ViewType = inpViewed.Checked ? (short)1 : (short)0;
        Session["RequirementSearchParams"] = RequirementsForSearchRow;
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["RequirementUndoSearchResult"]);
        string AdditionalSort = "";
        vResult.Sort = ViewState["SortOrder"].ToString();

        grdResult.DataSource = vResult;
        grdResult.DataBind();


        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            lblResultMsg.Visible = true;
            grdResult.Visible = true;
            tblPaging.Visible = true;
            lnkPrint.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות בתחום המבוקש";
            lblSearchResult.Visible = true;
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            grdResult.Visible = false;
            tblPaging.Visible = false;
            lnkPrint.Visible = false;
        }
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            myRow.Attributes.Remove("onmouseover");
            myRow.Attributes.Remove("onmouseout");

            DropDownList tmpList = (DropDownList)myRow.FindControl("inpYesNo");
            try
            {
                tmpList.SelectedIndex = -1;
                tmpList.Items.FindByValue(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString()).Selected = true;
            }
            catch
            {
                tmpList.SelectedIndex = 0;
            }

            HyperLink lnkTmp = (HyperLink)myRow.FindControl("lnkRequirement");
            if (grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1"))
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementFatherMainForm.aspx?RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                lnkTmp.ToolTip = "דרישה מרוכזת";
                //lnkTmp.ForeColor = System.Drawing.Color.White;
                myRow.Cells[0].BackColor = System.Drawing.Color.LightSkyBlue;
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה מרוכזת', this.href,555,920)";
            }
            else
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה', this.href,555,920)";
            }
        }

        int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
        if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
            PageNumber++;
        ViewState["TotalPageQty"] = PageNumber;
        GridView grdTemp;
        grdTemp = grdResult;
        //PAGE NUMBERING
        int PageSize = int.Parse(ViewState["PagesinList"].ToString());

        int FromPage = PageSize * ((grdTemp.PageIndex) / PageSize);
        int ToPage = PageSize + PageSize * ((grdTemp.PageIndex) / PageSize);
        if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (grdTemp.PageIndex > 0)
            ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>";
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "<<" + "</a>";
        if (grdTemp.PageIndex > 0)
        {
            if (grdTemp.PageIndex % PageSize == 0 && grdTemp.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdTemp.PageIndex - 1) + ");\">" + "קודם" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "קודם" + "</a>";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (grdTemp.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
        }

        if (grdTemp.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (grdTemp.PageIndex % PageSize == 0 && grdTemp.PageIndex > FromPage)
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + "הבא" + "</a>";

        if (grdTemp.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>";
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + " >> " + "</a>";



        //set text for paging 
        int CurrentPage = grdTemp.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }
    private void ClearFields()
    {
        lnkPrint.Visible = false;
        inpFromDate.Text = DateTime.Today.AddMonths(-6).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        inpViewed.Checked = false;
    }

    private void HideGrid()
    {
        grdResult.Visible = false;
        lblSearchResult.Visible = false;
        trNoRowsMesage.Visible = false;
        lblResultMsg.Visible = false;
        tblPaging.Visible = false;
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {

        ClearFields();
        HideGrid();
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


    protected void inpYesNo_SelectedIndexChanged(object sender, System.EventArgs e)
    {
        DropDownList tmpList = (DropDownList)sender;
        GridViewRow tmpRow = (GridViewRow)tmpList.Parent.Parent;
        blRequirements objReq = new blRequirements();
        objReq.UpdateUndoneRequirementsAutoStatView(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString()), int.Parse(tmpList.SelectedValue));
    }
}