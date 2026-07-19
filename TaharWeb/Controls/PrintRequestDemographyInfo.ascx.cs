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

public partial class Controls_PrintRequestDemographyInfo : System.Web.UI.UserControl
{
    private long _TZNUmber;
    public long TZNumber
    {
        get { return _TZNUmber; }

        set { _TZNUmber = value; }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            if (_TZNUmber > 0)
                GetInfo();
    }
    private void GetInfo()
    {
        blRequests objblRequests = new blRequests();
        DataSet dsResult = objblRequests.GetPersonDemographyData(_TZNUmber);
        PageBuilding.SetFieldsDataOnPage(pnlDemography, "PrintRequestDemographyInfo", true, false, dsResult.Tables[0].Rows[0]);
        SetDates();
    }
    private void SetDates()
    {
        if (inpBirthDateDemo.Text.Trim().Length > 0)
            inpBirthDateDemo.Text = DateTime.Parse(inpBirthDateDemo.Text).ToString("dd/MM/yyyy");
        if (inpDeathDateDemo.Text.Trim().Length > 0)
            inpDeathDateDemo.Text = DateTime.Parse(inpDeathDateDemo.Text).ToString("dd/MM/yyyy");
        if (inpLastAccidentDate.Text.Trim().Length > 0)
            inpLastAccidentDate.Text = DateTime.Parse(inpLastAccidentDate.Text).ToString("dd/MM/yyyy");
    }
    
}
