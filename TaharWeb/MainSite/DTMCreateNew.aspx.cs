using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using BLLibrary;
using System.Data;
using System.Web.UI.HtmlControls;

public partial class MainSite_DTMCreateNew : System.Web.UI.Page
{
    public static string ScrollPos = String.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        divAutoCloseDTM.Attributes["style"] = "position:absolute;top:200px;left:450px;width:400px;height:160px;display:none";
        ScrollPos = ((HtmlInputHidden)scrollPos).ClientID.ToString();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 4, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        Session["LastDTMTime"] = DateTime.Now.AddSeconds(-4);
        ViewState["SortOrder"] = "RequirementID desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = 1000;// ConfigurationManager.AppSettings["PageSize"];  
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = new dsNipukMerukaz.NipukMerukazDataTable();
        ViewState["tblRequirements"] = tblTemp;
        trNoRowsMesage.Visible = false;
        sltCreator.Enabled = false;
        btnChoose.Enabled = false;
        GetRequesters();
    }
    private void GetRequesters()
    {
        blRequirements objblRequirements = new blRequirements();
        inpRequesters.DataSource = objblRequirements.GetRequestersForNewDTM(int.Parse(ViewState["GeneralMosad"].ToString())).Tables[0];
        inpRequesters.DataBind();
       
         SetStatusForRequester();
    }
    private void SetStatusForRequester()
    {
        int RequesterRowID = 0;
        if (inpRequesters.Items.Count > 0)
        {
            RequesterRowID = int.Parse(inpRequesters.SelectedValue);
            tblSearchFields.Visible = true;
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblSearchFields.Visible = false;
            tblPaging.Visible = false;
        }
        if (Session["isLogicalMosad"].ToString().Equals("1") &&  inpRequesters.Items.Count>0) 
        {
            GetCreatorsForRequester();
        }
        else
        {
            sltCreator.Visible = false;
            lblCreator.Visible = false;
        }
        //GetRequirementsForRequester();
    }
    protected void inpRequesters_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetStatusForRequester();
        grdResult.DataSource = null;
        grdResult.DataBind();
        trNoRowsMesage.Visible = false;
        if (inpRequesters.SelectedValue == "0")
        {
            sltCreator.Enabled = false;
            btnChoose.Enabled = false;
            GetRequirementsForRequester();
        }
        else
        {
            SetStatusForRequester();
            sltCreator.Enabled = true;
            if(Session["isLogicalMosad"].ToString() == "1")
                btnChoose.Enabled = false;
            else
                btnChoose.Enabled = true;                        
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
         
        
        if (inpRequesters.Items.Count > 0)
        {
            tblSearchFields.Visible = true;
            RequesterRowID=int.Parse(inpRequesters.SelectedValue);
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblSearchFields.Visible = false;
            tblPaging.Visible = false;
        }
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequesterREquirementsForNewDTM(RequesterRowID, int.Parse(ViewState["GeneralMosad"].ToString()),93).Tables[0];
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
        if (Session["isLogicalMosad"].ToString().Equals("1"))
        {
            if (sltCreator.SelectedIndex > 1)
                vResult.RowFilter = "CreatorUser='" + sltCreator.SelectedValue.Replace("'", "''") + "'";
            else
                vResult.RowFilter = "";
        }
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            GridManipulationSetCheckForConfirm();
            btnCreateDTM.Visible = true;
            btnChangeStatus.Visible = true;
            tblTotal.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות";
            trNoRowsMesage.Visible = inpRequesters.SelectedValue != "0";
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            btnCreateDTM.Visible = false;
            btnChangeStatus.Visible = false;
            tblTotal.Visible = false;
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
         dsNipukMerukaz.NipukMerukazDataTable tblTemp = ( dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
         decimal TotalSum = 0;
        tblTemp.Rows.Clear();
        bool isAllWaitForDatam = true;
    
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            if (isAllChecked)
            {
                chkTemp.Checked = true;                
                tblTemp.AddNipukMerukazRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()),int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString()), 0);
                TotalSum += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[1].ToString());
                if (isAllWaitForDatam)
                    isAllWaitForDatam = grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("93");   // check if wait for datam status
            }
        }
        
        txtTotalSum.Text = TotalSum.ToString("N");
        ViewState["tblRequirements"] = tblTemp;
       
        btnChangeStatus.Enabled = tblTemp.Rows.Count > 0 && isAllWaitForDatam;
        btnCreateDTM.Enabled = tblTemp.Rows.Count > 0;
        GridManipulationSetCheckForConfirm();
    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = ( dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
       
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
        decimal TotalSum = decimal.Parse(txtTotalSum.Text);
        bool isAllWaitForDatam = true;
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()),int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()),0);
                TotalSum += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString());
                if (isAllWaitForDatam)
                    isAllWaitForDatam = grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString().Equals("93");   // check if wait for datam status
            }
          
        }
        else
        {
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    TotalSum -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString());
                    break;
                }
                
            }
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                if (isAllWaitForDatam)
                    isAllWaitForDatam = myRow.InnerStatus == 93; // check if wait for datam status
                else
                    break;
            }
        }
        
        txtTotalSum.Text = TotalSum.ToString("N");
        ViewState["tblRequirements"] = tblTemp;
      
        btnChangeStatus.Enabled = tblTemp.Rows.Count > 0 && isAllWaitForDatam;
        btnCreateDTM.Enabled = tblTemp.Rows.Count > 0;
        GridManipulationSetCheckForConfirm();
    }
    protected void btnCreateDTM_Click(object sender, EventArgs e)
    {
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinDTMCreateTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastDTMTime"]);
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];

        blRequirements objblRequirements = new blRequirements();
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            string RequirementsIncludedXML = "<Requirements>";
            

            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                // Add to XML
                RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";

                
            }

            RequirementsIncludedXML += "</Requirements>";
            
            ViewState["tblRequirements"] = tblTemp;

            int MerukazID = objblRequirements.CreateDTM(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML, int.Parse(inpRequesters.SelectedValue), 2);
            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                
                objblRequirements.ChangeRequirmentInnerstatusByRequirmentId(myRow.RequirementID);
            }
            tblTemp.Rows.Clear();
            GetRequesters();

            if (MerukazID > 0)
            {
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();

                DataTable tblLetters;

                if (int.Parse(Session["MosadType"].ToString()) == 1)
                {
                    if (Session["isLogicalMosad"].ToString().Equals("0"))
                        tblLetters = objblSysTablesGeneral.GetLettersForAction(btnCreateDTM.ID.Replace("btn", "").Trim()).Tables[0];
                    else
                        tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTMMor").Tables[0];
                }
                else
                    tblLetters = objblSysTablesGeneral.GetLettersForAction("CreateDTMHosp").Tables[0];

                if (tblLetters.Rows.Count > 0)
                {
                    string ParamList = "DTMCode=" + MerukazID;
                    ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetter(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",'" + ParamList + "')", true);
                }

                ctrRequirementAutoChangeStatus.SetDTMCode(MerukazID);
                divAutoCloseDTM.Attributes["style"] = "position:absolute;top:200px;left:450px;width:400px;height:160px;display:inline";
            }
        }

        Session["LastDTMTime"] = DateTime.Now;
        GetRequirementsForRequester();



        

    }

    protected void inpStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetRequirementsForRequester();
    }
    protected void btnChangeStatus_Click(object sender, EventArgs e)
    {
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        if (tblTemp.Rows.Count > 0)
        {
            string RequirementsIncludedXML = "<Requirements>";

            foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
            {
                RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
            }

            RequirementsIncludedXML += "</Requirements>";

            tblTemp.Rows.Clear();
            ViewState["tblRequirements"] = tblTemp;

            int InnerStatus = 4;

            blRequirements objblRequirements = new blRequirements();
            objblRequirements.ChangeStatusRequirementsForDTM(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML, int.Parse(inpRequesters.SelectedValue), InnerStatus);
            GetRequesters();
            SetStatusForRequester();
            GetRequirementsForRequester();
        }
    }
    protected void sltCreator_SelectedIndexChanged(object sender, EventArgs e)
    {
        btnChoose.Enabled = sltCreator.SelectedValue != " ";
        //GetRequirementsForRequester();
    }
    private void GetCreatorsForRequester()
    {
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetCreatorsDTMForRequester(int.Parse(inpRequesters.SelectedValue), int.Parse(ViewState["GeneralMosad"].ToString()), 93).Tables[0];
        sltCreator.DataSource = tblResult;
        sltCreator.DataBind();        
        sltCreator.SelectedIndex = 0;

        //sltCreator.SelectedIndex = -1;
        //try
        //{
        //    sltCreator.Items.FindByValue(ViewState["UserName"].ToString()).Selected = true;
        //}
        //catch
        //{
        //    sltCreator.SelectedIndex = 1;
        //}        
    }
    protected void btnChoose_Click(object sender, EventArgs e)
    {
        //SetStatusForRequester();
        GetRequirementsForRequester();
    }
}