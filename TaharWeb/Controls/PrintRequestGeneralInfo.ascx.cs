using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;

public partial class Controls_PrintRequestGeneralInfo : System.Web.UI.UserControl
{
    public long RequestID;
   
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            FormInit();
    }
    private void FormInit()
    {
        if (RequestID > 0)
        {
            SetDataOnPage();
            GetTransferToTypes();
        }
    }
   

    private void SetDataOnPage()
    {
        blRequests objRequest = new blRequests();
        blSysTablesRequests objSysTablesRequests = new blSysTablesRequests();
        DataTable tblResult = new DataTable();
        tblResult = objRequest.GetRequestGeneralInfo(RequestID).Tables[0];
        PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "PrintRequestGeneralInfo", true, true, tblResult.Rows[0]);
        inpPathientAge.Text = inpPathientAge.Text.Replace(".00", "");

    }
    private void GetTransferToTypes()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataView vResult=new DataView(objblSysTablesRequests.GetTrasferToForRequest(RequestID).Tables[0]);
        
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        
    }

   
}
