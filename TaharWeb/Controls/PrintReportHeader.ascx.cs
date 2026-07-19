using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_PrintReportHeader : System.Web.UI.UserControl
{
   
    protected void Page_Load(object sender, EventArgs e)
    {
        lnkExcel.Visible = false;
        lnkPDF.Visible = false;
        inpPrintDate.Text = DateTime.Now.ToString("dd/MM/yyyy hh:mm");
        inpPrintUser.Text = Session["UserFullName"].ToString();
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblResult = objblSysTablesGeneral.GetUnitProps(int.Parse(Session["UserMosad"].ToString())).Tables[0];        
        
        if (tblResult.Rows.Count > 0)
        {
            inpMosadName.Text = tblResult.Rows[0]["UnitDesc"].ToString();
            if (tblResult.Rows[0]["MosadLogo"].ToString().Trim().Length > 0)
            {
                imgLogo.ImageUrl = "~/SitePics/" + tblResult.Rows[0]["MosadLogo"].ToString().Trim();
            }
        }
        else
            inpMosadName.Text = "";
    }
    public void SetIsExcel(bool isExcel)
    {
        lnkExcel.Visible = isExcel;
    }
    public void SetIsPDF(bool isPDF)
    {
        lnkPDF.Visible = isPDF;
    }
}