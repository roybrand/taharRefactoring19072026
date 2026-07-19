using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_PaymentRemindersLoopManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none;";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 66, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

       
        grdResult.Columns[8].Visible = false;
        ViewState["SortOrder"] = "RequesterName ,FullPaceintName";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["RequirementsResult"] = new DataTable();
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = new dsNipukMerukaz.NipukMerukazWithRequesterDataTable();
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ViewState["tblRequirements"] = tblTemp;
        trNoRowsMesage.Visible = false;
        GetGroups();
    }
    private void GetGroups()
    { 
       
        blSysTablesRequests objSys=new blSysTablesRequests();
        inpRequesterGroup.DataSource = objSys.GetAllRequesterGroups().Tables[0];
        inpRequesterGroup.DataBind();
        ListItem tmp = new ListItem(" בחר קבוצת גורם", "0");
        inpRequesterGroup.Items.Insert(0, tmp);
        ClearData(true);
    }
    private void GetRequesters()
    {
        blRequirements objblRequirements = new blRequirements();
        DataTable tblRequesters = objblRequirements.GetRequestersForPaymentReminder(int.Parse(ViewState["GeneralMosad"].ToString()),3,int.Parse(inpRequesterGroup.SelectedValue)).Tables[0]; //isPrivateRequesterGroup
        ViewState["requesters"] = tblRequesters;
        inpRequesters.DataSource = tblRequesters;
        inpRequesters.DataBind();
        ListItem tmp=new ListItem(" הכל","0");
        inpRequesters.Items.Insert(0, tmp);
        GetRequirementsForRequester();
      
    }
    private void ClearData(bool isFirstTime)
    {
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = (dsNipukMerukaz.NipukMerukazWithRequesterDataTable)ViewState["tblRequirements"];
        tblTemp.Rows.Clear();
        inpRequesters.Items.Clear();
        ListItem tmp = new ListItem(" לא נבחר", "-1");
        inpRequesters.Items.Insert(0, tmp);
        DataTable Result = (DataTable)ViewState["RequirementsResult"];
        Result.Rows.Clear();
        ViewState["RequirementsResult"] = Result;
        ViewState["tblRequirements"] = tblTemp;
        btnSendRemindersInLoop.Enabled = tblTemp.Rows.Count > 0;
        if(!isFirstTime)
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
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdResult, e.SortExpression, ViewState["SortOrder"].ToString());
        SetDataOnGrid();
    }
    private void GetRequirementsForRequester()
    {
        int RequesterRowID = 0;
        long TZNumber = 0;
        int PayRequesterID = 0;
        if(inpRequesters.Items.Count>0)
             RequesterRowID = int.Parse(inpRequesters.SelectedValue);
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequesterREquirementsForPaymentReminder(RequesterRowID, int.Parse(ViewState["GeneralMosad"].ToString()), TZNumber,(byte)3, PayRequesterID,int.Parse(inpRequesterGroup.SelectedValue)).Tables[0];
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
            btnSendRemindersInLoop.Enabled = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            btnSendRemindersInLoop.Enabled = false;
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
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = (dsNipukMerukaz.NipukMerukazWithRequesterDataTable)ViewState["tblRequirements"];

        tblTemp.Rows.Clear();
        string DTMID = "";
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            if (DTMID == grdResult.DataKeys[myRow.RowIndex].Values[1].ToString())
                myRow.Cells[8].Text = "";
            else
                DTMID = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = isAllChecked;
            
        }
        if (isAllChecked)
        {
            DataTable tblAllRows = (DataTable)ViewState["RequirementsResult"];
            int DTMNumber = 0;
            foreach (DataRow ItemRow in tblAllRows.Rows)
            {
                int.TryParse(ItemRow["DTMNumber"].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazWithRequesterRow(int.Parse(ItemRow["RequirementID"].ToString()), int.Parse(ItemRow["InnerStatus"].ToString()), DTMNumber, long.Parse(ItemRow["RequesterIDReal"].ToString()));

            }
        }
        ViewState["tblRequirements"] = tblTemp;
        btnSendRemindersInLoop.Enabled = tblTemp.Rows.Count > 0;
        GridManipulationSetCheckForConfirm();
    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = (dsNipukMerukaz.NipukMerukazWithRequesterDataTable)ViewState["tblRequirements"];
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = Row.Length > 0;
        }
        CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        chkAll.Checked = tblTemp.Rows.Count >= grdResult.Rows.Count;
    }
    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = (dsNipukMerukaz.NipukMerukazWithRequesterDataTable)ViewState["tblRequirements"];

        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazWithRequesterRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()), DTMNumber, long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString()));
            }

        }
        else
        {
            foreach (dsNipukMerukaz.NipukMerukazWithRequesterRow myRow in tblTemp.Rows)
            {
                if (myRow.RequirementID == long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()))
                {
                    myRow.Delete();
                    break;
                }
            }
        }
        ViewState["tblRequirements"] = tblTemp;
        btnSendRemindersInLoop.Enabled = tblTemp.Rows.Count > 0;
        GridManipulationSetCheckForConfirm();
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
    protected void btnSendRemindersInLoop_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";
        divYesNo.Attributes["style"] = "display:none";
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = (dsNipukMerukaz.NipukMerukazWithRequesterDataTable)ViewState["tblRequirements"];
        if (tblTemp.Rows.Count > 0)
        {
            divYesNo.Attributes["style"] = "position:absolute;top:300px;left:500px;display:inline;height:110px;width:400px;";
        }
        else
        {
            lblMessage.Text = "ליצירת מכתבים  יש לסמן לפחות שורה אחת ";
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
        }
    }
    protected void btnYesSave_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = ""; 
        dsNipukMerukaz.NipukMerukazWithRequesterDataTable tblTemp = (dsNipukMerukaz.NipukMerukazWithRequesterDataTable)ViewState["tblRequirements"];
        long CurrentRequesterID = 0;
        DataView vTemp = new DataView(tblTemp);
        vTemp.Sort = "RequesterID";
        dsMuLtipleLettersItemsList.ItemsListDataTable tblItemsTemp = new dsMuLtipleLettersItemsList.ItemsListDataTable();
        blRequirements objblRequirements = new blRequirements();

        for (int RowI=0;RowI<vTemp.Count;RowI++)
        {
            if (long.Parse(vTemp[RowI]["RequesterID"].ToString()) != CurrentRequesterID)
            {
                if (CurrentRequesterID > 0)   // SET ANY Requester
                {
                    RequirementsIncludedXML += "</Requirements>";

                    long MerukazID;
                    MerukazID = objblRequirements.CreatePayReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML);


                    if (MerukazID > 0)
                    {
                        tblItemsTemp.AddItemsListRow(MerukazID);
                    }
                }
                CurrentRequesterID=long.Parse(vTemp[RowI]["RequesterID"].ToString());
                RequirementsIncludedXML = "<Requirements>"; 
            }
            RequirementsIncludedXML += "<Requirement RequirementID='" + vTemp[RowI]["RequirementID"].ToString() + "' />";
        }
        //  last time create MerukazID

        if (CurrentRequesterID > 0)   //last id
        {
            RequirementsIncludedXML += "</Requirements>";

            long MerukazID;
            MerukazID = objblRequirements.CreatePayReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML);


            if (MerukazID > 0)
            {
                tblItemsTemp.AddItemsListRow(MerukazID);
            }
        }
        
        if (tblItemsTemp.Rows.Count > 0)
        {
            Session["LetterItemIDs"] = tblItemsTemp;
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            DataTable tblLetters;
            if (Session["MosadType"].ToString().Equals("1"))
                tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderSingle").Tables[0];
            else
                tblLetters = objblSysTablesGeneral.GetLettersForAction("SendReminderDTMHosp").Tables[0];
            
            tblTemp.Rows.Clear();
            ViewState["tblRequirements"] = tblTemp;
            
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "open", "OpenLetterMultiple(" + tblLetters.Rows[0]["LetterCode"].ToString() + ",5)", true);
            GetRequesters();
        }
        
  
    }


    protected void inpRequesterGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (inpRequesterGroup.SelectedIndex == 0)   //  no group choosen 
            ClearData(false);
        else
             GetRequesters();
    }
    protected void inpRequesters_SelectedIndexChanged(object sender, EventArgs e)
    {
        GetRequirementsForRequester();
    }
}