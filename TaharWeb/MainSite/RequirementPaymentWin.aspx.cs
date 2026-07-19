using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_RequirementPaymentWin : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 27, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();
        if (Request["RequestID"] != null)
        {
            ViewState["SortOrder"] = "RequirementID desc";
            ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
            ViewState["UserName"] = Session["UserName"].ToString();
            ViewState["PageSize"] = 1000;// ConfigurationManager.AppSettings["PageSize"];
            ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
            ViewState["RequestID"] = Request["RequestID"];
            dsNipukMerukaz.NipukMerukazDataTable tblTemp = new dsNipukMerukaz.NipukMerukazDataTable();
            ViewState["tblRequirements"] = tblTemp;
            GetDTMData();
            PaymentPanel.SetRequestID(long.Parse(ViewState["RequestID"].ToString()));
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
        int RequestID = int.Parse(ViewState["RequestID"].ToString());

        blRequirements objblRequests = new blRequirements();
        DataSet dsResult = objblRequests.GetRequirementsListForPaymentByRequestID(RequestID);
      
        ViewState["RequesterRowID"] = dsResult.Tables[0].Rows[0]["RequesterRowID"].ToString();
        ViewState["RequirementsResult"] = dsResult.Tables[1];
        SetDataOnGrid();
        divPayments.Attributes["style"] = "display:inline";
        divblank.Visible = false;
        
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
           
            lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            divPayments.Attributes["style"] = "display:inline";
            divblank.Attributes["style"] = "display:none";
            btnPayment.Visible = true;
            tblPaging.Visible = true;
            GridManipulationSetCheckForConfirm();
          
        }
        else
        {
            divPayments.Attributes["style"] = "display:none";
            divblank.Attributes["style"] = "display:inline";
            btnPayment.Visible = false;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
            txtTotalSum.Text = "0.00";
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "exit", "RefreshParent();", true);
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
        
        decimal TotalSum = 0;
        tblTemp.Rows.Clear();
        
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            CheckBox chkTemp = (CheckBox)myRow.FindControl("chkisChecked");
            if (isAllChecked)
            {
                chkTemp.Checked = true;
                long RequirementID=long.Parse(grdResult.DataKeys[myRow.RowIndex].Values[0].ToString());
                int InnerStatus=int.Parse(grdResult.DataKeys[myRow.RowIndex].Values[2].ToString());
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[myRow.RowIndex].Values[3].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazRow(RequirementID,InnerStatus,DTMNumber);
                TotalSum += decimal.Parse(grdResult.DataKeys[myRow.RowIndex].Values[1].ToString());
            }
           
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblRequirements"] = tblTemp;
    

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
      
        decimal TotalSum = decimal.Parse(txtTotalSum.Text);
        if (tmpCheck.Checked)
        {
            DataRow[] Row = tblTemp.Select("RequirementID=" + grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
            if (Row.Length == 0)
            {
                int DTMNumber = 0;
                int.TryParse(grdResult.DataKeys[tmpRow.RowIndex].Values[3].ToString(), out DTMNumber);
                tblTemp.AddNipukMerukazRow(long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString()), int.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[2].ToString()), DTMNumber);
                TotalSum += decimal.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString());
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
        }
        txtTotalSum.Text = TotalSum.ToString("N");
        PaymentPanel.UpdateTotalSum(TotalSum);
        ViewState["tblRequirements"] = tblTemp;

        GridManipulationSetCheckForConfirm();
    }
   
   
    protected void btnPayment_Click(object sender, EventArgs e)
    {
        string RequirementsIncludedXML = "<Requirements>";
        dsNipukMerukaz.NipukMerukazDataTable tblTemp = (dsNipukMerukaz.NipukMerukazDataTable)ViewState["tblRequirements"];
      
        foreach (dsNipukMerukaz.NipukMerukazRow myRow in tblTemp.Rows)
        {
            RequirementsIncludedXML += "<Requirement RequirementID='" + myRow.RequirementID + "' />";
        }
       

        RequirementsIncludedXML += "</Requirements>";
     
        tblTemp.Rows.Clear();
        
        ViewState["tblRequirements"] = tblTemp;
       
        blRequirements objblRequirements = new blRequirements();
        objblRequirements.CreatePaymentForRequest(int.Parse(ViewState["GeneralMosad"].ToString()), ViewState["UserName"].ToString(), RequirementsIncludedXML, long.Parse(ViewState["RequestID"].ToString()));
        GetDTMData();
        


    }
    protected void btnNonEqual_Click(object sender, EventArgs e)
    {

    }
   
}