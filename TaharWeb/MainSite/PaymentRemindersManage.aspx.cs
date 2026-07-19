using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_PaymentRemindersManage : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 17, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["isDTMs"] = 0;
        grdResult.Columns[8].Visible = false;
        if (Request["isDTMs"] != null)
            if (Request["isDTMs"].Equals("1"))
            {
                ViewState["isDTMs"] = 1;
                grdResult.Columns[8].Visible = true;
                lblRequestsListHeader.Text = "יצירת תזכורת לדרישות תשלום מרוכזות";
            }
        if (ViewState["isDTMs"].ToString().Equals("1"))
            ViewState["SortOrder"] = "DTMNumberMosad desc,RequirementID desc";
        else
            ViewState["SortOrder"] = "RequirementID desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = new dsNipukMerukaz.NipukMerukazDataTable();
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ViewState["tblRequirements"] = tblTemp;
        trNoRowsMesage.Visible = false;
        GetRequesters();
    }
    private void GetRequesters()
    {
        blRequirements objblRequirements = new blRequirements();
        DataTable tblRequesters = objblRequirements.GetRequestersForPaymentReminder(int.Parse(ViewState["GeneralMosad"].ToString()), byte.Parse(ViewState["isDTMs"].ToString()),0).Tables[0]; //isPrivateRequesterGroup
        ViewState["requesters"] = tblRequesters;
        inpRequesters.DataSource = tblRequesters;
        inpRequesters.DataBind();
        if (inpRequesters.Items.Count > 0)
        {
            
            tblSearchFields.Visible = true;
            if (tblRequesters.Rows[0]["isPrivateRequesterGroup"].ToString().Equals("0"))
            {
                lblPacientName.Visible = false;
                inpPacients.Visible = false;
                if(tblRequesters.Rows[0]["RequesterGroup"].ToString().Equals("5"))
                {
                    inpPayRequesters.Visible = true;
                    lblPayRequester.Visible = true;
                    GetPayRequestersForMainRequester();
                }
                else
                {
                    inpPayRequesters.Visible = false;
                    lblPayRequester.Visible = false;
                    GetRequirementsForRequester();
                }
                
                
            }
            else
            {
                lblPacientName.Visible = true;
                inpPacients.Visible = true;
                inpPayRequesters.Visible=false;
                lblPayRequester.Visible=false;
                GetPacientsForPrivetGroups();
            }
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblSearchFields.Visible = false;
            tblPaging.Visible = false;
        }
       
    }
    private void GetPacientsForPrivetGroups()
    {
        int RequesterID = int.Parse(inpRequesters.SelectedValue);
        blRequirements objblRequirements = new blRequirements();
        inpPacients.DataSource= objblRequirements.GetPacientsForPrivetRequesterPaymentReminder(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterID).Tables[0];
        inpPacients.DataBind();
        GetRequirementsForRequester();
    }
    private void GetPayRequestersForMainRequester()
    {
        int RequesterID = int.Parse(inpRequesters.SelectedValue);
        blRequirements objblRequirements = new blRequirements();
        inpPayRequesters.DataSource = objblRequirements.GetPayRequestersForMainRequesterPaymentReminder(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterID).Tables[0];
        inpPayRequesters.DataBind();
        GetRequirementsForRequester();
    }
    protected void inpRequesters_SelectedIndexChanged(object sender, EventArgs e)
    {
        inpPacients.Items.Clear();
        inpPayRequesters.Items.Clear();
        DataView vResult = new DataView((DataTable)ViewState["requesters"]);
        vResult.RowFilter = "RequesterRowID=" + inpRequesters.SelectedValue;
        if (vResult[0]["isPrivateRequesterGroup"].ToString().Equals("0"))
        {
            lblPacientName.Visible = false;
            inpPacients.Visible = false;
            if (vResult[0]["RequesterGroup"].ToString().Equals("5"))
            {
                inpPayRequesters.Visible = true;
                lblPayRequester.Visible = true;
                GetPayRequestersForMainRequester();
            }
            else
            {
                inpPayRequesters.Visible = false;
                lblPayRequester.Visible = false;
                GetRequirementsForRequester();
            }
                
        }
        else
        {
            lblPacientName.Visible = true;
            inpPacients.Visible = true;
           // tblSearchFields.Visible = false;
            tblPaging.Visible = false;
            GetPacientsForPrivetGroups();
        }
      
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
    private void GetRequirementsForRequester()
    {
        int RequesterRowID = 0;
        long TZNumber = 0;
        int PayRequesterID = 0;
        if (inpPacients.Items.Count>0)
            TZNumber = long.Parse(inpPacients.SelectedValue);
        if (inpPayRequesters.Items.Count > 0)
            PayRequesterID = int.Parse(inpPayRequesters.SelectedValue);
        RequesterRowID = int.Parse(inpRequesters.SelectedValue);
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequesterREquirementsForPaymentReminder(RequesterRowID, int.Parse(ViewState["GeneralMosad"].ToString()), TZNumber,byte.Parse(ViewState["isDTMs"].ToString()),PayRequesterID,0).Tables[0];
        ViewState["RequirementsResult"] = tblResult;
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
        DataView vResult = new DataView((DataTable)ViewState["RequirementsResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            GridManipulationSetCheckForConfirm();
            btnSendReminderSingle.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            btnSendReminderSingle.Visible = false;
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
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];

        tblTemp.Rows.Clear();
        string DTMID = "";
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (ViewState["isDTMs"].ToString().Equals("1"))
            {
                if (DTMID == grdResult.DataKeys[myRow.RowIndex].Values[1].ToString())
                    myRow.Cells[8].Text = "";
                else
                    DTMID = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
            }
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            if (isAllChecked)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[1].ToString(), out DTMNumber);
                chkTemp.Checked = true;
                tblTemp.AddNipukMerukazRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString()), DTMNumber);
            }
        }
        ViewState["tblRequirements"] = tblTemp;
        btnSendReminderSingle.Enabled = tblTemp.Rows.Count > 0;
        GridManipulationSetCheckForConfirm();
    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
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
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];

        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()), DTMNumber);
            }

        }
        else
        {
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    break;
                }
            }
        }
        ViewState["tblRequirements"] = tblTemp;
        btnSendReminderSingle.Enabled = tblTemp.Rows.Count > 0;
        GridManipulationSetCheckForConfirm();
    }
    protected void btnSend_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];

        if (tblTemp.Rows.Count > 0)
            ViewState["DTMNumber"] = tblTemp.Rows[0]["DTMNumber"];

        foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
        {
            RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
        }

        RequirementsIncludedXML += "</Requirements>";

        tblTemp.Rows.Clear();
        ViewState["tblRequirements"] = tblTemp;

        blRequirements objblRequirements = new blRequirements();
        long MerukazID;
        MerukazID = objblRequirements.CreatePayReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML);
        GetRequesters();
        if (MerukazID > 0)
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters;
            if(inpPayRequesters.Items.Count==0)
            {
                if (Session["MosadType"].ToString().Equals("1"))
                {
                    tblLetters = objblSysTablesGeneral.GetLettersForAction(btnSendReminderSingle.ID.Replace("btn", "").Trim()).Tables[0];
                }
                else
                {
                    if (ViewState["isDTMs"].ToString().Equals("1"))
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderDTMHosp").Tables[0];
                    else
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderSingleHosp").Tables[0];
                        
                    
                }
            }
            else if (int.Parse(inpPayRequesters.SelectedValue) > 0)
            {
                tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderSingleCourt").Tables[0];
            }
            else
            {
                if (Session["MosadType"].ToString().Equals("1"))
                {
                    tblLetters = objblSysTablesGeneral.GetLettersForAction(btnSendReminderSingle.ID.Replace("btn", "").Trim()).Tables[0];
                }
                else
                {
                    if (ViewState["isDTMs"].ToString().Equals("1"))
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderDTMHosp").Tables[0];
                    else
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderSingleHosp").Tables[0];
                        
                    
                }
            }
         
            if (tblLetters.Rows.Count > 0)
            {
                Session["CurrentDTMCode"] = long.Parse(ViewState["DTMNumber"].ToString());
                string ParamList = "PayReminderMerukazID=" + MerukazID;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }
    }
    protected void inpPacients_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetRequirementsForRequester();
    }

    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetRequirementsForRequester();
    }
    protected void inpPayRequesters_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetRequirementsForRequester();
    }
}