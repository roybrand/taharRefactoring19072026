using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;
using System.Configuration;

public partial class BugSystem_Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        ViewState["SortOrder"] = "TaskID desc";
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());

        if (User.Identity.IsAuthenticated)
        {    
            char[] delimeter = new char[1] { '\\' };
            string[] UserProps = User.Identity.Name.Split(delimeter);
            ViewState["CurrentUser"] =UserProps[1].ToLower();
            Session["UserNameBugs"] = ViewState["CurrentUser"];
            BuildCombos();
            GetProgrammers();
            ClearSearch();
            GetData();
        }

       
    }
    private void BuildCombos()
    { 
        blBugSystem objblBugSystem=new blBugSystem();
        DataView vResult = new DataView(objblBugSystem.GetSmallTables(ViewState["CurrentUser"].ToString()).Tables[0]);
        vResult.Sort = "ValueCode";
        // Task Type
        vResult.RowFilter = "TableCode=1";
        SetTaskTypes(vResult);
        // Priority Type
        vResult.RowFilter = "TableCode=2";
        SetPriorityTypes(vResult);
        // Statuses
        vResult.RowFilter = "TableCode=3";
        SetStatusTypes(vResult);
        // Systems
        vResult.RowFilter = "TableCode=4";
        SetSystemTypes(vResult);
    }
    private void SetTaskTypes(DataView vResult)
    {
        sltTypes.DataSource = vResult;
        sltTypes.DataBind();
        sltTypes.Items.Insert(0, "הכל");
        sltTypes.Items[0].Value = "0";
        sltTypes.Items[0].Text = "הכל";
    }
    private void SetPriorityTypes(DataView vResult)
    {
        sltPriority.DataSource = vResult;
        sltPriority.DataBind();
        sltPriority.Items.Insert(0, "הכל");
        sltPriority.Items[0].Value = "0";
        sltPriority.Items[0].Text = "הכל";
    }
    private void SetStatusTypes(DataView vResult)
    {
        sltStatus.DataSource = vResult;
        sltStatus.DataBind();
        sltStatus.Items.Insert(0, "הכל");
        sltStatus.Items[0].Value = "0";
        sltStatus.Items[0].Text = "הכל";
    }
    private void SetSystemTypes(DataView vResult)
    {
        sltSystemType.DataSource = vResult;
        sltSystemType.DataBind();
        sltSystemType.SelectedIndex = 0;
    }
    private void GetProgrammers()
    {
        blBugSystem objblBugSystem = new blBugSystem();
        DataView vResult = new DataView(objblBugSystem.GetProgrammers().Tables[0]);
        sltProgrammers.DataSource = vResult;
        sltProgrammers.DataBind();
        vResult.RowFilter = "UserLogin='" + ViewState["CurrentUser"].ToString().Trim().Replace("'", "''") + "'";
        
        if (vResult.Count > 0)
        {
            Session["UserFullNameBugs"] = vResult[0]["UserName"].ToString();
            if (vResult[0]["isManager"].ToString().Equals("1"))
            {
                sltProgrammers.SelectedIndex = 0;
                sltProgrammers.Enabled = true;
            }
            else
            {
                sltProgrammers.SelectedIndex = -1;
                sltProgrammers.Items.FindByValue(ViewState["CurrentUser"].ToString().ToLower()).Selected = true;
                sltProgrammers.Enabled = false;
            }
            SetDEfaultSystem();
        }
    }
    private void SetDEfaultSystem()
    {
       /* sltSystemType.SelectedIndex = -1;
        switch (sltProgrammers.SelectedValue.ToLower())
        {
            case "igormo": sltSystemType.Items.FindByValue("1").Selected = true;
                break;
            case "yaronkr": sltSystemType.Items.FindByValue("2").Selected = true;
                break;
            case "yarongi": sltSystemType.Items.FindByValue("3").Selected = true;
                break;
            default: sltSystemType.SelectedIndex = 0;
                break;
        }*/
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearSearch();
        GetData();
    }
    private void ClearSearch()
    {
        inpFromDate.Text = DateTime.Today.AddYears(-1).ToString("dd/MM/yyyy");
        inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
        txtWordSearch.Text = "";
        sltPriority.SelectedIndex = 0;
        sltStatus.SelectedIndex = 0;
        sltTypes.SelectedIndex = 0;
       
    }
    private void GetData()
    {
        lblMessage.Text = "";
        if (!Utils.isInteger(txtTaskNumber.Text) && txtTaskNumber.Text.Trim().Length > 0)
        {
            lblMessage.Text = "יש להזין ערך נומרי שלם לשדה משימה ";
        }
        else
        {
            int TaskNUmber;
            int.TryParse(txtTaskNumber.Text, out TaskNUmber);
            blBugSystem objblBugSystem = new blBugSystem();
            string FromDate = inpFromDate.Text.Length == 0 ? DateTime.Today.AddYears(-2).ToString("MM/dd/yyyy") : DateTime.Parse(inpFromDate.Text).ToString("MM/dd/yyyy");
            string ToDate = inpToDate.Text.Length == 0 ? DateTime.Today.AddYears(-2).ToString("MM/dd/yyyy") : DateTime.Parse(inpToDate.Text).ToString("MM/dd/yyyy");
            int ViewDeleted = chkIsdeleted.Checked ? 1 : 0;
            DataTable tblResult = objblBugSystem.GetTasksBySearch(int.Parse(sltTypes.SelectedValue), int.Parse(sltPriority.SelectedValue), int.Parse(sltStatus.SelectedValue), FromDate, ToDate, txtWordSearch.Text, ViewDeleted, int.Parse(sltSystemType.SelectedValue), sltProgrammers.SelectedValue, TaskNUmber, ViewState["CurrentUser"].ToString()).Tables[0];
            Session["Result"] = tblResult;
            SetDataOnGrid();
            lnkCreateRequest.NavigateUrl = "TaskProps.aspx?TaskID=0&SystemCode=" + sltSystemType.SelectedValue + "&To=" + sltProgrammers.SelectedValue;
            Session["SystemName"] = sltSystemType.SelectedItem.Text;
            Session["ProgrammerName"] = sltProgrammers.SelectedItem.Text;
        }

    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["Result"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        foreach (GridViewRow myrow in grdResult.Rows)
        {
            if (grdResult.DataKeys[myrow.RowIndex].Values[8].ToString().Equals("1"))
            {
                myrow.Cells[0].Text = "&nbsp;";
                myrow.Cells[1].ForeColor = System.Drawing.Color.DarkRed;
            }
        }

        if (grdResult.Rows.Count > 0)
        {
           
            lblResultMsg.Text = "נמצאו " + vResult.Count + " משימות ";
            lblMessage.Text = "";
            tblPaging.Visible = true;
        }
        else
        {
            lblMessage.Text = "לא נמצאו משימות בתחום המבוקש";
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

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void lnkDelete_Click(object sender, EventArgs e)
    {
        LinkButton lnkTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)lnkTemp.Parent.Parent;
        int TaskID = int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
        blBugSystem objblBugSystem = new blBugSystem();
        objblBugSystem.DeleteTask(TaskID);
        GetData();
    }
    protected void btnUpdateVersion_Click(object sender, EventArgs e)
    {
        blBugSystem objblBugSystem = new blBugSystem();
        objblBugSystem.UpdateMultipleStatus(3, 6, ViewState["CurrentUser"].ToString().Trim());
        GetData();
    }
    protected void sltSystemType_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetData();
    }
    protected void sltProgrammers_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetDEfaultSystem();
        GetData();
    }
}