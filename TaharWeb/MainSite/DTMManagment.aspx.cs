using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Configuration;
using System.Data;


public partial class MainSite_DTMManagment : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 5, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        txtTotalSum.Text = "0";
        ViewState["SortOrder"] = "DTMCode desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["UserName"] = Session["UserName"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["DTMIDForPayment"] = 0;
        dsDTMs.DTMsDataTable tblTemp = new dsDTMs.DTMsDataTable();
        ViewState["tblDTM"] = tblTemp;
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        txtDatamNumber.Enabled = false;
        inpClinicBill.Enabled = false;
        GetRequesters();
        if (inpRequesters.Items.Count > 0)
            GetData();
        else
        {
            lblSearchResult.Text = "אין דת''מים להצגה";
            tblSearchFields.Visible = false;
            tblTotals.Visible = false;
            tblPaymentPanel.Visible = false;
            tblButtons.Visible = false;
        }
    }
    private void GetRequesters()
    {
        blRequirements objblRequirements = new blRequirements();
        int StatusCode = inpFilterType.SelectedIndex == 0 ? 0 : int.Parse(inpStatus.SelectedValue);
        inpRequesters.DataSource = objblRequirements.GetDTMRequesterByStatuses(int.Parse(ViewState["GeneralMosad"].ToString()), StatusCode);
        inpRequesters.DataBind();
        if (inpFilterType.SelectedIndex == 0 && inpRequesters.Items.Count>0)
            GetStatuses();
    }
    private void GetStatuses()
    {
        blRequirements objblRequirements = new blRequirements();
        int Requester = inpFilterType.SelectedIndex == 1 ? 0 : int.Parse(inpRequesters.SelectedValue);
        inpStatus.DataSource = objblRequirements.GetDTMStatusesByRequester(int.Parse(ViewState["GeneralMosad"].ToString()), Requester);
        inpStatus.DataBind();
        if (inpFilterType.SelectedIndex == 1 && inpStatus.Items.Count > 0)
            GetRequesters();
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
      //  //, RequesterCode, RequesterName, DTMDevelopeDate, , DTMPaymentDate, UserName, UpdateDate, IncomeSheetNumber, BillNumber, , , RequrementQty, Mosad
      //  int RequesterRowID = 0;
      //  int DTMNumber=0;
      //  int.TryParse(txtDatamNumber.Text, out DTMNumber);
      //  btnDTMReminder.Visible = true;
      ////  btnNonEqual.Visible = true;
      //  btnRepeatSend.Visible = true;
      //  divPayments.Attributes["style"] = "display:inline";
      //  divblank.Visible = false;
      //  if (inpRequesters.Items.Count > 0)
      //  {
      //      RequesterRowID = int.Parse(inpRequesters.SelectedValue);
      //      tblSearchFields.Visible = true;
      //  }
      //  else
      //  {
          
      //      lblResultMsg.Text = "";
      //      tblSearchFields.Visible = false;
      //      tblPaging.Visible = false;
      //  }
       
      //  if ((int.Parse(inpStatus.SelectedValue) == 3 || int.Parse(inpStatus.SelectedValue) == 5 ) && inpFilterType.SelectedIndex!=2 ) //payed or canceled 
      //  {
      //       divPayments.Attributes["style"] = "display:none";
      //        divblank.Visible = true;
      //  }
        

      //  if (int.Parse(inpStatus.SelectedValue) == 3 || int.Parse(inpStatus.SelectedValue) == 5 || int.Parse(inpStatus.SelectedValue) == 2 || int.Parse(inpStatus.SelectedValue) == 1) //payed or canceled or reminder was sended  or  Send pay requirement  
      //  {
      //      btnDTMReminder.Visible = false;
      //      //btnNonEqual.Visible = false;
      //      btnRepeatSend.Visible = false;
           
      //  }
      //  else if (int.Parse(inpStatus.SelectedValue) == 6) //wait for reminder
      //  {
      //      btnNonEqual.Visible = false;
      //      btnRepeatSend.Visible = false;
      //    //  divPayments.Attributes["style"] = "display:none";
      //      //divblank.Visible = true;
      //  }
      //  else if (int.Parse(inpStatus.SelectedValue) == 7) //debt
      //  {
      //      btnNonEqual.Visible = false;
      //      btnRepeatSend.Visible = false;
      //      btnDTMReminder.Visible = false;
      //  }
      
      
      //  blRequirements objblRequests = new blRequirements();
      //  DataTable tblResult = objblRequests.GetDTMForRequester(RequesterRowID, int.Parse(inpStatus.SelectedValue), DTMNumber,int.Parse(ViewState["GeneralMosad"].ToString()),inpClinicBill.Text).Tables[0];
      //  if (DTMNumber == 0 && inpClinicBill.Text.Trim().Length==0 && tblResult.Rows.Count > 0)
      //  {
      //      btnPrint.Visible = true;
      //      btnPrint.OnClientClick = "javascript:PrintDTMs(" + RequesterRowID + "," + inpStatus.SelectedValue + ")";
      //  }
      //  else
      //      btnPrint.Visible = false;

      //  ViewState["tblResult"] = tblResult;
      //  SetDataOnGrid();
       
      //  if (grdResult.Rows.Count > 0 && inpFilterType.SelectedIndex==2) 
      //  {
      //      // add chek for buttons when search by dtm number
      //      if (txtDatamNumber.Text.Trim().Length > 0 && grdResult.Rows.Count==1)
      //      {
      //          int DTMStatus = int.Parse(grdResult.DataKeys[0].Values[2].ToString());
      //          if (DTMStatus == 3 || DTMStatus == 5) //payed or canceled 
      //          {
      //              divPayments.Attributes["style"] = "display:none";
      //              divblank.Visible = true;
      //          }

      //          if (DTMStatus == 3 || DTMStatus == 5 || DTMStatus == 2 || DTMStatus == 1) //payed or canceled or reminder was sended  or  Send pay requirement
      //          {
      //              btnDTMReminder.Visible = false;
      //              //btnNonEqual.Visible = false;
      //              btnRepeatSend.Visible = false;

      //          }
      //          else if (DTMStatus == 6) //wait for reminder
      //          {
      //              btnNonEqual.Visible = false;
      //              btnRepeatSend.Visible = true;
      //              //  divPayments.Attributes["style"] = "display:none";
      //              //divblank.Visible = true;
      //          }
      //          else if (DTMStatus == 7) //debt
      //          {
      //              btnNonEqual.Visible = false;
      //              btnRepeatSend.Visible = false;
      //              btnDTMReminder.Visible = false;
      //          }
      //      }
          
      //  }
      //  if (grdResult.Rows.Count > 0)
      //  {
      //      CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
      //      chkAll.Checked = true;

      //      GridManipulationSetCheckForConfirm(chkAll.Checked);
      //  }
      //  btnRepeatSend.Enabled = grdResult.Rows.Count == 1;

      //  if (int.Parse(inpStatus.SelectedValue) == -1)
      //  {
      //      btnDTMReminder.Visible = false;
      //      btnNonEqual.Visible = false;
      //      btnRepeatSend.Visible = false;
      //  }
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)ViewState["tblResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();
        grdResult.DataSource = vResult;
        grdResult.DataBind();

        if (grdResult.Rows.Count > 0)
        {
           
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דתמ''ים ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            GridManipulationSetCheckForConfirm();
            tblTotals.Visible = true;

        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דתמ''ים בתחום המבוקש";
            tblTotals.Visible = false;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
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
        GridManipulationSetCheckForConfirm(chkAll.Checked);
    }
    private void GridManipulationSetCheckForConfirm(bool isAllChecked)
    {
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        decimal TotalSum = 0;
        tblTemp.Rows.Clear();
       
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            if (isAllChecked)
            {
                chkTemp.Checked = true;
                tblTemp.AddDTMsRow(int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()));
                TotalSum += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString());
                if (myRow.RowIndex == 0)
                {
                   // PaymentPanel.SetDTMID(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()));
                    ViewState["DTMIDForPayment"] = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                }
            }
            else
            {
                chkTemp.Checked = false;
            }
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        if (TotalSum <= 0)
        {
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }
        else
        {
            divPayments.Attributes["style"] = "display:inline";
            divblank.Visible = false;
        }
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblDTM"] = tblTemp;
        //PaymentPanel.SetDTMTable(tblTemp);
       
    }
    private void GridManipulationSetCheckForConfirm()
    {
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        bool isFirstDTM = true;
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            DataRow[] Row = tblTemp.Select("DTMCode=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            chkTemp.Checked = Row.Length > 0;
            if (chkTemp.Checked && isFirstDTM)
            {
              //  PaymentPanel.SetDTMID(long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString()));
                ViewState["DTMIDForPayment"] = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                isFirstDTM = false;
            }
        }
        CheckBox chkAll = (CheckBox)grdResult.HeaderRow.FindControl("chkisAllChecked");
        chkAll.Checked = tblTemp.Rows.Count == grdResult.Rows.Count;
    }

    protected void chkisChecked_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox tmpCheck = (CheckBox)sender;
        GridViewRow tmpRow = (GridViewRow)tmpCheck.Parent.Parent;
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        
        decimal TotalSum = decimal.Parse(txtTotalSum.Text);
        DataRow[] Row = tblTemp.Select("DTMCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
        if (tmpCheck.Checked)
        {
           
            if (Row.Length == 0)
            {
                tblTemp.AddDTMsRow(int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()));
                TotalSum += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString());
            }

        }
        else
        {
            if(Row.Length>0)
            {
                tblTemp.Select("DTMCode=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString())[0].Delete();
                TotalSum -= decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString());
            }
        }
       
        txtTotalSum.Text = TotalSum.ToString("N");
        if (TotalSum <= 0)
        {
            divPayments.Attributes["style"] = "display:none";
            divblank.Visible = true;
        }
        else
        {
            divPayments.Attributes["style"] = "display:inline";
            divblank.Visible = false;
        }
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblDTM"] = tblTemp;
        //PaymentPanel.SetDTMTable(tblTemp);
        btnRepeatSend.Enabled = tblTemp.Rows.Count == 1;
        GridManipulationSetCheckForConfirm();
    }
    protected void btnMakePayment_Click(object sender, EventArgs e)
    {

        //string DTMIncludedXML = "<DTMs>";
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        //foreach (dsDTMs.DTMsRow myRow in tblTemp.Rows)
        //{
        //    DTMIncludedXML += "<DTM DTMCode='" + myRow.DTMCode + "' />";
        //}
      
        //DTMIncludedXML += "</DTMs>";
      

       

     
        blRequirements objblRequirements = new blRequirements();
        //objblRequirements.CreatePaymentForDTMMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), DTMIncludedXML, long.Parse(ViewState["DTMIDForPayment"].ToString()));
        objblRequirements.CreatePaymentForDTMMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), tblTemp, long.Parse(ViewState["DTMIDForPayment"].ToString()));
        dsNipukMerukaz.NipukMerukazDataTable tblTempExclude = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        tblTemp.Rows.Clear();
        ViewState["tblDTM"] = tblTemp;
        //PaymentPanel.SetDTMTable(tblTemp);
        GetRequesters();
        GetStatuses();
        GetData();


    }

    protected void btnPayment_Click(object sender, EventArgs e)
    {

    }
    protected void btnDTMReminder_Click(object sender, EventArgs e)
    {
        blRequirements objblRequests = new blRequirements();
        DataTable tblResult = objblRequests.GetRequesterREquirementsForPaymentReminder(int.Parse(inpRequesters.SelectedValue), int.Parse(ViewState["GeneralMosad"].ToString()), 0, 1, 0,0).Tables[0];

        string RequirementsIncludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
        DataView vTemp = new DataView( (dsDTMs.DTMsDataTable)ViewState["tblDTM"]);
        blRequirements objblRequirements = new blRequirements();
        foreach (DataRow myRow in tblResult.Rows)
        {
            vTemp.RowFilter = "DTMCode=" + myRow["DTMNumber"].ToString();
           //  
            if (vTemp.Count > 0)
            {
                objblRequirements.ChangeDTMStatus(int.Parse(myRow["DTMNumber"].ToString()), 2, ViewState["UserName"].ToString());
                RequirementsIncludedXML += "<Requirement RequirementID='" + myRow["RequirementID"].ToString() + "' />";
            }
        }

        RequirementsIncludedXML += "</Requirements>";
       
        long MerukazID;
        MerukazID = objblRequirements.CreatePayReminderMerukaz(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML);
        
        GetRequesters();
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
    protected void btnRepeatSend_Click(object sender, EventArgs e)
    {
        dsDTMs.DTMsDataTable tblTemp = (dsDTMs.DTMsDataTable)ViewState["tblDTM"];
        ScriptManager.RegisterClientScriptBlock(this,this.GetType(),"opendtm","OpenLetterMerukazimFromHistory(" + tblTemp.Rows[0]["DTMCode"].ToString() + ",2)",true);
    }
    protected void inpFilterType_SelectedIndexChanged(object sender, EventArgs e)
    {
        ChangeCombos();
    }
    private void ChangeCombos()
    {
        txtDatamNumber.Enabled = false;
        inpRequesters.Enabled = true;
        inpStatus.Enabled = true;
        txtDatamNumber.Text = "";
        inpClinicBill.Text = "";
        inpClinicBill.Enabled = false;

        if (inpFilterType.SelectedIndex == 0)
        {
            inpRequesters.AutoPostBack = true;
            inpStatus.AutoPostBack = false;
            GetRequesters();
        }
        else if (inpFilterType.SelectedIndex == 1)
        {
            inpRequesters.AutoPostBack = false;
            inpStatus.AutoPostBack = true;
            GetStatuses();
        }
        else if (inpFilterType.SelectedIndex == 2)
        {
            txtDatamNumber.Enabled = true;
            inpRequesters.Enabled = false;
            inpStatus.Enabled = false;
            inpClinicBill.Enabled = false;
        }
        else
        {
            txtDatamNumber.Enabled = false;
            inpRequesters.Enabled = false;
            inpStatus.Enabled = false;
            inpClinicBill.Enabled = true;
        }
    }
    protected void inpRequesters_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(inpRequesters.AutoPostBack)
         GetStatuses();
    }
    protected void inpStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(inpStatus.AutoPostBack)
         GetRequesters();
    }
    protected void btnNonEqual_Click(object sender, EventArgs e)
    {

    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
       // GetStatuses();
        grdResult.PageIndex = 0;
        GetData();
    }

   
}