using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Configuration;
using System.Data;

public partial class MainSite_RequirementsNipukMerukazManage : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 30, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "RequirementID desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        SetUnitsCombo();
    }
    private void SetUnitsCombo()
    {
        blRequirements objblRequirements = new blRequirements();
        DataTable tblDPTables = objblRequirements.GetUnitsNipukMerukaz(int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0];
        inpClinic.DataSource = tblDPTables;
        inpClinic.DataBind();
        if (inpClinic.Items.Count > 0)
        {
            inpClinic.SelectedIndex = 0;
            SetMerukazimCombo();
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblSearchFields.Visible = false;
            tblPaging.Visible = false;
        }
    }
    private void SetMerukazimCombo()
    {
        blRequirements objblRequirements = new blRequirements();
        DataTable tblDPTables = objblRequirements.GetNipukMerukazOrdersForUnit(int.Parse(inpClinic.SelectedValue)).Tables[0];
        inpMerikazimList.DataSource = tblDPTables;
        inpMerikazimList.DataBind();
        GetData();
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

    private void GetData()
    {
        int RequirementMerukazID = 0;
        RequirementMerukazID = int.Parse(inpMerikazimList.SelectedValue);
        tblSearchFields.Visible = true;
       
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequirementsFromNipukMerukaz(RequirementMerukazID).Tables[0];
        Session["RequestManageResult"] = tblResult;
        SetDataOnGrid();

       
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["RequestManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
           
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות בתחום המבוקש";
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


    protected void inpClinic_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetMerukazimCombo();
    }
    protected void inpMerikazimList_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetData();
    }

    protected void btnMakeOrder_Click(object sender, EventArgs e)
    {
        long ItemID = long.Parse(inpMerikazimList.SelectedValue);
        blRequests objblRequests = new blRequests();
        DataTable tblResult = objblRequests.GetMerukazLettersHistoryForItem(ItemID, 1).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            long OT_GUID = 0;
            long.TryParse(tblResult.Rows[0]["OT_GUID"].ToString(), out OT_GUID);
            if (OT_GUID == 0)
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterMerukazimFromHistory("+inpMerikazimList.SelectedValue+",1)", true);
            }
            else
            {
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterFromOTService('" + tblResult.Rows[0]["LetterFileName"].ToString() + "'," + OT_GUID + ",2)", true);
            }
        }


        //string Script = "OpenLetterMerukazimFromHistory("+inpMerikazimList.SelectedValue+",1)";
        //ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "printwin", Script, true);

    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        Response.Redirect("RequestsManage.aspx");
    }
}