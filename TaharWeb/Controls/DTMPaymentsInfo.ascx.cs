using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_DTMPaymentsInfo : System.Web.UI.UserControl
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }

    private void FormInit()
    {
        if (int.Parse(Session["MosadType"].ToString()) == 1 && long.Parse(Session["UserMosad"].ToString()) == 90000 ||
           int.Parse(Session["MosadType"].ToString()) == 2)
        {
            grdPayments.Columns[1].Visible = true;
            grdPayments.Columns[2].Visible = false;
            grdPayments.Columns[3].Visible = false;
        }
        else
        {
            grdPayments.Columns[1].Visible = false;
            grdPayments.Columns[2].Visible = true;
            grdPayments.Columns[3].Visible = true;
        }
    }

    public void GetPayments(int DTMCode)
    {
        blRequirements objReq = new blRequirements();
        DataTable tblResult = objReq.GetDTMPayments(DTMCode).Tables[0];
        grdPayments.DataSource = tblResult;
        grdPayments.DataBind();

        if (grdPayments.Rows.Count == 0)
            lblSearchResult.Text = "לא נמצאו נתונים";
        else
            lblSearchResult.Text = "פירוט חשבוניות/קבלות לדרישת תשלום";
    }
}