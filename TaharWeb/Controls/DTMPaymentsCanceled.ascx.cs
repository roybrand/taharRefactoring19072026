using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_DTMPaymentsCanceled : System.Web.UI.UserControl
{
    public event EventHandler OnPaymentsCanceledPageIndexChanging;

    protected void Page_Load(object sender, EventArgs e)
    {

    }
    public void GetPayments(int DTMCode)
    {
        ViewState["DTMCode"] = DTMCode;
        GetData();

    }
    private void GetData()
    {
        blRequirements objReq = new blRequirements();
        DataTable tblResult = objReq.GetRequirementsListLogForDTM(int.Parse(ViewState["DTMCode"].ToString())).Tables[0];
        grdResult.DataSource = tblResult;
        grdResult.DataBind();
        foreach (GridViewRow myRow in grdResult.Rows)
        {
             myRow.Cells[7].ToolTip = grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
        }
        if (grdResult.Rows.Count == 0)
            lblSearchResult.Text = "לא נמצאו נתונים";
        else
            lblSearchResult.Text = "רשימת דרישות מבוטלות/מועברות";
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetData();

        if (OnPaymentsCanceledPageIndexChanging != null)
            OnPaymentsCanceledPageIndexChanging(this, e);
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {

    }
   
}