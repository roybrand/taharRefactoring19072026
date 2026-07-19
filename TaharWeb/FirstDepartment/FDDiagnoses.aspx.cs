using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;

public partial class Diagnoses : System.Web.UI.Page
{
    //bool bShow = true;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["ChameleonHospID"] == null)
            Response.Redirect("LoginPage.aspx");
        if (!IsPostBack)
        {
            //string sShow = System.Configuration.ConfigurationManager.AppSettings.Get("ShowNames").ToString();
            //bShow = sShow == "1";
            if (Request.QueryString["AdmNo"] != null)
                hdnAdmissionNo.Value = Request.QueryString["AdmNo"].ToString();
            else
                hdnAdmissionNo.Value = "0";

            //FDClaimPatient bl = new FDClaimPatient();
            //DataTable table2 = bl.getAdmDiagnoses(Session["ChameleonHospID"].ToString(), hdnAdmissionNo.Value);  // new DataTable();

            DataTable t0 = (DataTable)Session["FDPatientsDiag"];  // new DataTable();
            DataView vPatientsDiag = new DataView(t0);
            if(vPatientsDiag.Count>0)
            {
                vPatientsDiag.RowFilter = "Admission_No = " + (hdnAdmissionNo.Value.Trim().Equals("") ? "0" : hdnAdmissionNo.Value);
                vPatientsDiag.Sort = "type desc";
                gvAllDiag.DataSource = vPatientsDiag.ToTable(true, new string[] { "Id_Num", "First_Name", "Last_Name", "Admission_No", "ICD9", "DESCRIPTION", "type" });
                gvAllDiag.DataBind();
            }

            Label1.Text = (vPatientsDiag.Count > 0) ? "אבחנות למטופל - " + vPatientsDiag[0]["First_Name"] + " " + vPatientsDiag[0]["Last_Name"] : "אין אבחנות מתאימות למטופל";
        }
    }

}
