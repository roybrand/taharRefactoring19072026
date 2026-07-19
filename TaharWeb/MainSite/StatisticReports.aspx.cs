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
using System.Drawing;
using System.IO;



public partial class MainSite_StatisticReports : System.Web.UI.Page
{
    //<!--<asp:ListItem Value="4">דרישות</asp:ListItem>   --> 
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 50, 0, blSecurity.objQueryParams);
    }
    
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "";
        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"]; 
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        ViewState["GridHTML"] = "";
        ClearFields();
        SetSearchParams();
        
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        HideGrid();              
    }       
    
    private void SetSearchParams()
    {        
        dsRequirementForSearch.RequirementForSearchParamsDataTable RequirementsTable = new dsRequirementForSearch.RequirementForSearchParamsDataTable();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsTable.NewRequirementForSearchParamsRow();
        RequirementsForSearchRow.FromDate = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue.AddYears(1900);
        RequirementsForSearchRow.ToDate = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
        RequirementsForSearchRow.ViewType = short.Parse(inpReportType.SelectedValue);
        RequirementsForSearchRow.ViewTypeDesc = inpReportType.Text;
        RequirementsForSearchRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
        Session["RequirementSearchParams"] = RequirementsForSearchRow;
    }    
    
    private void ClearFields()
    {
        if (Session["RequirementSearchParams"] == null)
        {
            inpFromDate.Text = "";
            inpToDate.Text = "";
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
            tmpRow["FromDate"] = inpFromDate.Text.Trim().Length > 0 ? DateTime.Parse(inpFromDate.Text) : DateTime.MinValue.AddYears(1900);
            tmpRow["ToDate"] = inpToDate.Text.Trim().Length > 0 ? DateTime.Parse(inpToDate.Text) : DateTime.Today;
            inpFromDate.Text = "";
            inpToDate.Text = "";            
        }

        ViewState["SortOrder"] = "";
    }
      
    protected void btnClear_Click(object sender, EventArgs e)
    {        
        ClearFields();
        HideGrid();               
    } 

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        SetSearchParams();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];

        if (CheckDates())
        {
            blStatisticReports obj = new blStatisticReports();
            DataSet dsReports = new DataSet();
            dsReports = obj.GetReport(int.Parse(ViewState["GeneralMosad"].ToString()), short.Parse(inpReportType.SelectedValue), RequirementsForSearchRow.FromDate, RequirementsForSearchRow.ToDate);
            lnkPrint.NavigateUrl = "javascript:OpenStatisticReportsPrint(" + inpReportType.SelectedValue + ",'" + inpReportType.SelectedItem.Text +"')";
            Session["StatisticReports"] = dsReports;
            lnkPrint.Visible = true;                        
            BindData(short.Parse(inpReportType.SelectedValue));            
        }        
    }
    private bool ValidateField()
    {
        string Error = "";
              
        if (!(inpFromDate.Text.Trim().Length == 0 && inpToDate.Text.Trim().Length == 0))
        {            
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
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }

        return true;
    }           
   
    private bool CheckDates()
    {
        string Error = "";
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];
        
        try
        {
            if (RequirementsForSearchRow.FromDate > RequirementsForSearchRow.ToDate)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (RequirementsForSearchRow.ToDate > DateTime.Today)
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

    private void HideGrid()
    {       
        lnkPrint.Visible = false;       
        trNoRowsMesage.Visible = false;        
    }

    protected void BindData(short ReportType)
    {        
        DataSet ds = (DataSet)Session["StatisticReports"];
        
        int counter = 0;       
       
        foreach (DataTable dt in ds.Tables)
        {            
            GridView grdReport = new GridView();
            grdReport.ID = "grdResult" + ++counter;
            grdReport.AutoGenerateColumns = false;
            grdReport.AlternatingRowStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#d1dbf3");
            //grdReport.AllowSorting = true;            
           
            if (ds != null)
            {                              
                for (int i = 0; i < dt.Columns.Count; i++)
                {
                    BoundField boundfield = new BoundField();
                    boundfield.DataField = dt.Columns[i].ColumnName.ToString();
                    boundfield.HeaderText = dt.Columns[i].ColumnName.ToString();                  

                    if (i == 0)
                    {
                        if (ReportType == 3)
                            boundfield.ItemStyle.Width = Unit.Percentage(30);
                        else
                            boundfield.ItemStyle.Width = Unit.Percentage(50);
                        boundfield.ItemStyle.HorizontalAlign = HorizontalAlign.Right;
                    }

                    grdReport.Columns.Add(boundfield);                    
                }

                grdReport.DataSource = dt;
                grdReport.DataBind();

                if (ReportType == 3)
                    grdReport.Width = int.Parse(ViewState["GeneralMosad"].ToString())==860000 ?800: 600; //  for mor 
                else
                    grdReport.Width = 400;

                grdReport.HeaderStyle.CssClass = "headergrid";
                grdReport.RowStyle.CssClass = "MapFather";
                grdReport.Style.Add("margin", "20px");

                GridViewRow totalsRow = grdReport.Rows[0];
                totalsRow.BackColor = Color.LightBlue;

                for (int j = 0; j < totalsRow.Cells.Count; j++)
                    totalsRow.Cells[j].CssClass = "lastRowStyle";       

                pnlReport.Controls.Add(grdReport);                            
            }                        
        }        
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {

    }

    protected void btnListToExcel_Click(object sender, EventArgs e)
    {
        if (CheckDates())
        {
            SetSearchParams();
           // dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel("+inpReportType.SelectedValue+");", true);
        }
    }
}

