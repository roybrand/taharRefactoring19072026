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



public partial class MainSite_PrintStatisticReports : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {       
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
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();     
        SetSearchParams();
        BindData(short.Parse(Request["ReportType"].ToString()));
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        HideGrid();              
    }       
    
    private void SetSearchParams()
    {
        inpReportType.Text = Request["ReportTypeDesc"];
        //dsRequirementForSearch.RequirementForSearchParamsDataTable RequirementsTable = new dsRequirementForSearch.RequirementForSearchParamsDataTable();
        //dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsTable.NewRequirementForSearchParamsRow();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];                
        inpFromDate.Text = RequirementsForSearchRow.FromDate.ToShortDateString();         
        inpToDate.Text = RequirementsForSearchRow.ToDate.ToShortDateString();         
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
            grdReport.BorderStyle = BorderStyle.Solid;
            grdReport.BorderColor = Color.Black;
            grdReport.GridLines = GridLines.Both;            
           
            //grdReport.AlternatingRowStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#d1dbf3");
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
                    grdReport.Width = int.Parse(ViewState["GeneralMosad"].ToString()) == 860000 ? 800 : 600; //  for mor 
                else
                    grdReport.Width = 400;
                
                grdReport.HeaderStyle.CssClass = "headergridgray";
                grdReport.RowStyle.CssClass = "MapFather";
                grdReport.Style.Add("margin", "20px");

                GridViewRow totalsRow = grdReport.Rows[0];
                totalsRow.BackColor = Color.LightGray;

                for (int j = 0; j < totalsRow.Cells.Count; j++)
                    totalsRow.Cells[j].CssClass = "lastRowStyle";       

                pnlReport.Controls.Add(grdReport);                
            }                        
        }        
    }   
}

