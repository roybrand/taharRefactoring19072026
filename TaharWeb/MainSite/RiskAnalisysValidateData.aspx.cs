using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using BLLibrary;

public partial class MainSite_RiskAnalisysValidateData : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
            ViewState["Mosad"] = Session["UserMosadForDemo"].ToString();
    }


    protected void btnSearch_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "";
        blRiskAnalisys objRisk=new blRiskAnalisys();
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCasheManage.GetMosdot();

        
       
        DataTable tblResult = objRisk.GetRiskAnalisysWrongData().Tables[0];
        DemographyInfo objDemographyInfo = new DemographyInfo(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        DataTable Mosdot = (DataTable)HttpContext.Current.Cache["mosdot"];
        DataTable Clinics = (DataTable)HttpContext.Current.Cache["units"];
        string ErrorMessage = "";
        foreach (DataRow myRow in tblResult.Rows)
        {
            string TZNumber = myRow["ToveaTZ"].ToString().Substring(0, myRow["ToveaTZ"].ToString().Length - 1);
            DataRow tmpRow = objDemographyInfo.GetPacientInformation(long.Parse(TZNumber), int.Parse(ViewState["Mosad"].ToString()), Session["UserName"].ToString(),out ErrorMessage);
            if (tmpRow != null)
            {
                string MosadName = tmpRow["MahozCode"].ToString();
                DataRow[] RowMosdot = Mosdot.Select("MosadDemogCode=" + tmpRow["MahozCode"].ToString());
                if (RowMosdot.Length > 0)
                    MosadName = RowMosdot[0]["MosadName"].ToString();
                string ClinicName = tmpRow["MainClinicCode"].ToString();
                DataRow[] RowClinics = Clinics.Select("UnitCodeDemography=" + tmpRow["MainClinicCode"].ToString());
                if (RowClinics.Length > 0)
                    ClinicName = RowClinics[0]["UnitDesc"].ToString();
                myRow["DemoMotherUnitName"] = ClinicName;
                myRow["DemoMahozName"] = MosadName;
                myRow["DemoToveaName"] = tmpRow["FirstName"].ToString();
                myRow["DemoToveaLastName"] = tmpRow["LastName"].ToString();
                myRow["DemoMinhalaName"] = "";// tmpRow[""].ToString();
            }
        }
        objRisk.UpdateData(tblResult);

        lblMessage.Text = "תהליך הסתיים בהצלחה";
    }
}