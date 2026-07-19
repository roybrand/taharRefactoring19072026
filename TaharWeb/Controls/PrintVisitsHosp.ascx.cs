using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintVisitsHosp : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        bool isPreview = Request["isTest"] != null ? true : false;
        if (isPreview)
        {
            tblTest.Visible = true;
            divGrid.Visible = false;
        }
        else
        {
            divGrid.Visible = true;
            tblTest.Visible = false;
            BuildData();
        }

    }
    private void BuildData()
    {
        DataView vVisits = new DataView((DataTable)Session["VisitsForLetter"]);
        vVisits.RowFilter = "isChoosen=1";
        vVisits.Sort = " SystemCode ASC, EntranceDate desc ";
        grdResult.DataSource = vVisits;
        grdResult.DataBind();
        Session["VisitsForLetter"] = null;
        
    }
}