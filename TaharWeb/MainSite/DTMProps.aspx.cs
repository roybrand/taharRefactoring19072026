using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_DTMProps : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 7, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        if (Request["DTMCode"] != null)
        {
            ViewState["SortOrder"] = "RequirementID desc";
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            ViewState["UserName"] = Session["UserName"].ToString();
            ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
            ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
            ViewState["DTMCode"] = Request["DTMCode"];
            ViewState["StatusCode"] = 0;
            dsNipukMerukaz.NipukMerukazDataTable tblTemp = new dsNipukMerukaz.NipukMerukazDataTable();
            ViewState["tblRequirements"] = tblTemp;
            dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = new dsNipukMerukaz.NipukMerukazDataTable();
            ViewState["tblRequirementsExclude"] = tblTempExclude;
            trNoRowsMesage.Visible = false;
            GetDTMData();
            PaymentPanel.SetDTMID(long.Parse(ViewState["DTMCode"].ToString()));
        }
        else
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "closewin", "RefreshParent();", true);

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
    private void GetDTMData()
    {
        int DTMCode = int.Parse(ViewState["DTMCode"].ToString());
        
        blRequirements objblRequests = new blRequirements();
        DataSet dsResult = objblRequests.GetRequirementsListForDTM(DTMCode);
        inpRequester.Text = dsResult.Tables[0].Rows[0]["RequesterName"].ToString();
        inpDtm.Text = dsResult.Tables[0].Rows[0]["DTMNumberMosad"].ToString();
        inpStatus.Text = dsResult.Tables[0].Rows[0]["DTMStatusDesc"].ToString();
        ViewState["StatusCode"] = dsResult.Tables[0].Rows[0]["DTMStatus"].ToString();
        ViewState["RequesterRowID"] = dsResult.Tables[0].Rows[0]["RequesterRowID"].ToString();
        ViewState["RequirementsResult"] = dsResult.Tables[1];
        SetDataOnGrid();
        divPayments.Attributes["style"] = "display:inline";
        divblank.Visible = false;
        if (int.Parse(ViewState["StatusCode"].ToString()) == 3) //payed
        {
            btnDTMReminder.Visible = false;
            btnNonEqual.Visible = false;
            btnRepeatSend.Visible = false;
            btnSendDTmUpdated.Visible = false;
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }
        else if (int.Parse(ViewState["StatusCode"].ToString()) == 6) //wait for reminder
        {
            btnNonEqual.Visible = false;
            btnRepeatSend.Visible = false;
            btnSendDTmUpdated.Visible = false;
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
            btnDTMReminder.Visible = true;
        }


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
            tblPaging.Visible = false;
            GridManipulationSetCheckForConfirm();
            btnPrint.Visible = false;
            btnDTMReminder.Visible = false;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות לדת''ם";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            btnPrint.Visible = false;
            btnDTMReminder.Visible = false;
        }

        //int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
        //if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
        //    PageNumber++;
        //ViewState["TotalPageQty"] = PageNumber;

        ////PAGE NUMBERING
        //int PageSize = int.Parse(ViewState["PagesinList"].ToString());

        //int FromPage = PageSize * ((grdResult.PageIndex) / PageSize);
        //int ToPage = PageSize + PageSize * ((grdResult.PageIndex) / PageSize); ;
        //if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
        //    ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        //if (grdResult.PageIndex > 0)
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        //if (grdResult.PageIndex > 0)
        //{
        //    if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex == FromPage) //first page in set 
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
        //    else
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        //}
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        //for (int i = FromPage; i < ToPage; i++)
        //{
        //    int RealPage = i + 1;
        //    if (grdResult.PageIndex == i)
        //        ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        //    else
        //        ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        //}

        //if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        //{
        //    if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex > FromPage)
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
        //    else
        //        ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        //}
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        //if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        //    ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        //else
        //    ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



        ////set text for paging 
        //int CurrentPage = grdResult.PageIndex + 1;
        //lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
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
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirementsExclude"];
        decimal TotalSum = 0;
        tblTemp.Rows.Clear();
        tblTempExclude.Clear();
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            int DTMNumber = 0;
            int.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[5].ToString(), out DTMNumber);
            if (isAllChecked && grdResult.DataKeys[myRow.RowIndex].Values[1].ToString().Trim().Length == 0)
            {
                chkTemp.Checked = true;
                tblTemp.AddNipukMerukazRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[4].ToString()), DTMNumber);
                TotalSum += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString());
            }
            else
            {
                tblTempExclude.AddNipukMerukazRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[4].ToString()), DTMNumber);
            }
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblRequirements"] = tblTemp;
        ViewState["tblRequirementsExclude"] = tblTempExclude;
       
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
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirementsExclude"];
        decimal TotalSum =  decimal.Parse(txtTotalSum.Text);
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[5].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString()), DTMNumber);                
                TotalSum += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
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
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    TotalSum -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString());
                    int DTMNumber = 0;
                    int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[5].ToString(), out DTMNumber);
                    tblTempExclude.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[4].ToString()), DTMNumber);
                    break;
                }
            }
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblRequirements"] = tblTemp;
        ViewState["tblRequirementsExclude"] = tblTempExclude;
        GridManipulationSetCheckForConfirm();
    }
    protected void btnCreateDTM_Click(object sender, EventArgs e)
    {
        

    }
    protected void btnRepeatSend_Click(object sender, EventArgs e)
    {
        
       ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "opendtm", "OpenLetterMerukazimFromHistory(" + ViewState["DTMCode"].ToString() + ",2)", true);
    }
    protected void btnDTMReminder_Click(object sender, EventArgs e)
    {
        DataTable tblResult = (DataTable)ViewState["RequirementsResult"];

        string RequirementsIncludedXML = "<Requirements>";
      
        blRequirements objblRequirements = new blRequirements();
        objblRequirements.ChangeDTMStatus(int.Parse(ViewState["DTMCode"].ToString()), 2, ViewState["UserName"].ToString());
        foreach (DataRow myRow in tblResult.Rows)
        {   
                RequirementsIncludedXML += "<Requirement RequirementID='" + myRow["RequirementID"].ToString() + "' />";
        }

        RequirementsIncludedXML += "</Requirements>";

        long MerukazID;
        MerukazID = objblRequirements.CreatePayReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML);


        if (MerukazID > 0)
        {
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters;
            tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderSingle").Tables[0];

            if (tblLetters.Rows.Count > 0)
            {
                string ParamList = "PayReminderMerukazID=" + MerukazID;
                ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
            }
        }
    }
    protected void btnPayment_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = "<Requirements>", RequirementsExcludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirementsExclude"];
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

        
        blRequirements objblRequirements = new blRequirements();
      
        if (tblTempExclude.Rows.Count > 0)
        {
            btnExit.OnClientClick = "RefreshParent()";
            blRequirements objRequirements = new blRequirements();
            long MerukazID;
            MerukazID = objRequirements.CreateDTM(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsExcludedXML, int.Parse(ViewState["RequesterRowID"].ToString()),2);
            if (MerukazID > 0)
            {
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTM").Tables[0];
                if (tblLetters.Rows.Count > 0)
                {
                    string ParamList = "DTMCode=" + MerukazID;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
                }
            }
        }
        objblRequirements.CreatePaymentForSingleDTM(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML, long.Parse(ViewState["DTMCode"].ToString()));
        tblTemp.Rows.Clear();
        tblTempExclude.Rows.Clear();
        ViewState["tblRequirements"] = tblTemp;
        ViewState["tblRequirementsExclude"] = tblTempExclude;
        GetDTMData();
        
        
    }
    protected void btnNonEqual_Click(object sender, EventArgs e)
    {

    }

    protected void btnSendDTmUpdated_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTM").Tables[0];
        if (tblLetters.Rows.Count > 0)
        {
            string ParamList = "DTMCode=" + ViewState["DTMCode"].ToString();
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
        }
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetDTMData();
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        ModalPopupExtender.Show();
    }
}
