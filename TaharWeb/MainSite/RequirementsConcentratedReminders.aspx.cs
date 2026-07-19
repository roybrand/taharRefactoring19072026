using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using BLLibrary;

public partial class MainSite_RequirementsConcentratedReminders : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 28, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        ViewState["MerukazOrder"] = 0;
        grdResult.Columns[10].Visible = false;
        
        //ViewState["MerukazOrder"] = 0;
        //grdResult.Columns[9].Visible = true;
        lblRequestsListHeader.Text = "ממתין לתזכורת ליחידה";
         
        //if(ViewState["MerukazOrder"].ToString().Equals("1"))
        ViewState["SortOrder"] = "RequirementMerukazNumberPerMosad desc,RequirementID desc";
       // else
       //    ViewState["SortOrder"] = "RequirementID desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
       
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = new dsNipukMerukaz.NipukMerukazDataTable();
        ViewState["tblReminders"] = tblTemp;
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = new dsNipukMerukaz.NipukMerukazDataTable();
        ViewState["tblRemindersExcluded"] = tblTempExclude;
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        SetPageFields();
        if( CheckIfDataExists())
            GetData();
    }
    private bool CheckIfDataExists()
    {
        if (inpClinic.Items.Count == 0)
        {
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            trFilter.Visible = false;
            tblPaging.Visible = false;
            lblComment.Visible = false;
            lblDeliveryType.Visible = false;
            inpComment.Visible = false;
            inpDeliveryType.Visible = false;
            btnSendCentralReminder.Visible = false;
            return false;
        }
        else
            return true;
    }
    private void SetPageFields()
    {
        blRequirements objblRequirements = new blRequirements();
        DataSet dsDPTables = objblRequirements.GetRequirementsRemindersDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()),byte.Parse(ViewState["MerukazOrder"].ToString()));
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        lblDeliveryType.Visible = false;
        inpDeliveryType.Visible = false;
        inpDeliveryType.SelectedValue = "99";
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
        int ClinicCode = 0;
        if (inpClinic.Items.Count > 0)
        {
            ClinicCode = int.Parse(inpClinic.SelectedValue);
            CacheManage objCasheManage = new CacheManage();
            if (HttpContext.Current.Cache["units"] == null)
                objCasheManage.GetUnits();

            DataRow[] UnitInfo = ((DataTable)HttpContext.Current.Cache["units"]).Select("UnitCode=" + inpClinic.SelectedValue);
            if (UnitInfo.Length > 0)
            {
                lblMosadNumber.Text = UnitInfo[0]["Mosad"].ToString();
                lblMosadName.Text = UnitInfo[0]["MosadName"].ToString();
            }
            else
            {
                lblMosadNumber.Text = "";
                lblMosadName.Text = "";
            }

        }
        else
        {
            lblMosadNumber.Text = "";
            lblMosadName.Text = "";
        }
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequirementsForReminderMerukaz(ClinicCode, ViewState["MerukazOrder"].ToString().Equals("1")).Tables[0];
        Session["RequestManageResult"] = tblResult;
        SetDataOnGrid();

        if (grdResult.Rows.Count > 0)
        {

            CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
            chkAll.Checked = true;
            GridManipulationSetCheckForNipuk(chkAll.Checked);

        }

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
            GridManipulationSetCheckForNipuk();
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


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        grdResult.PageIndex = 0;
        GetData();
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
        GridManipulationSetCheckForNipuk(chkAll.Checked);
    }
    private void GridManipulationSetCheckForNipuk(bool isAllChecked)
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblReminders"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRemindersExcluded"];
        tblTemp.Rows.Clear();
        tblTempExclude.Rows.Clear();
        string MerukazID = "";
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (ViewState["MerukazOrder"].ToString().Equals("1"))
            {
                if (MerukazID == grdResult.DataKeys[myRow.RowIndex].Values[1].ToString())
                    myRow.Cells[10].Text = "";
                else
                    MerukazID = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
            }
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            int DTMNumber = 0;
            int.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString(), out DTMNumber);
            if (isAllChecked)
            {
                chkTemp.Checked = true;
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString()), DTMNumber);                
            }
            else
            {
                chkTemp.Checked = false;
                tblTempExclude.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString()), DTMNumber);
            }
        }
        ViewState["tblReminders"] = tblTemp;
        ViewState["tblRemindersExcluded"] = tblTempExclude;
    }
    private void GridManipulationSetCheckForNipuk()
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblReminders"];
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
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
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblReminders"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRemindersExcluded"];
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString()), DTMNumber);
            }

            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTempExclude.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    break;
                }
            }
        }
        else
        {
            DataRow[] Row = tblTempExclude.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString(), out DTMNumber);
                tblTempExclude.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()), DTMNumber);
            }
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    break;
                }
            }
        }
        ViewState["tblReminders"] = tblTemp;
        ViewState["tblRemindersExcluded"] = tblTempExclude;
        GridManipulationSetCheckForNipuk();
    }
  
    protected void inpUnits_SelectedIndexChanged(object sender, EventArgs e)
    {
        grdResult.PageIndex = 0;
        ClearFields();
        GetData();
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        Response.Redirect("RequestsManage.aspx");
    }

    protected void btnSend_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = "<Requirements>", RequirementsExcludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblReminders"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRemindersExcluded"];
        foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
        {
            RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
        }
        foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTempExclude.Rows)
        {
            RequirementsExcludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
        }


        RequirementsIncludedXML += "</Requirements>";
        RequirementsExcludedXML += "</Requirements>";

        tblTemp.Rows.Clear();
        ViewState["tblReminders"] = tblTemp;
        tblTempExclude.Rows.Clear();
        ViewState["tblRemindersExcluded"] = tblTempExclude;

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();

        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
        vClinics.RowFilter = "UnitCode=" + inpClinic.SelectedValue;

        blRequirements objblRequirements = new blRequirements();
        long MerukazID;
        MerukazID = objblRequirements.CreateRequirementsReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML,int.Parse(inpClinic.SelectedValue), int.Parse(inpDeliveryType.SelectedValue),inpComment.Text);
        SetPageFields();
        GetData();
        ClearFields();
        if (MerukazID > 0)
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction(btnSendCentralReminder.ID.Replace("btn", "").Trim()).Tables[0];
            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "ReminderID=" + MerukazID;
                if (vClinics.Count > 0)
                {
                    ParamList += "&Unitmail=" + vClinics[0]["Email"].ToString() + "&UnitFaxmail=" + vClinics[0]["InterFax"].ToString();
                }
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }

    }
    private void ClearFields()
    {
        inpDeliveryType.SelectedIndex = 0;
        inpComment.Text = "";
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetData();
    }
}