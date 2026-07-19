using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;

public partial class Controls_HospitalMizurData : System.Web.UI.UserControl
{
    
    protected void Page_Load(object sender, EventArgs e)
    {
    }
    public void  GetMizurData(long TZNumber,string VisitNumber,int MosadDemographCode)
    {
        blRequirements objATD = new blRequirements();

      
        DataTable tblResult = objATD.GetPatientMizurData(MosadDemographCode, TZNumber,VisitNumber).Tables[0];
        if (tblResult.Rows.Count > 0)
        {
            //lastName, firstName, fatherName, admissionDate, cassetteNumber, MoneNumber, MizurMoneNumber
            inpName.Text = tblResult.Rows[0]["firstName"].ToString();
            inpLastName.Text = tblResult.Rows[0]["lastName"].ToString();
            DateTime AdmissDate;
            DateTime.TryParse(tblResult.Rows[0]["admissionDate"].ToString(), out AdmissDate);
            inpVisitDate.Text = AdmissDate.ToString("dd/MM/yyyy");
            inpFatherName.Text = tblResult.Rows[0]["fatherName"].ToString();
            inpcassetteNumber.Text = tblResult.Rows[0]["cassetteNumber"].ToString();
            inpMoneNumber.Text = tblResult.Rows[0]["MoneNumber"].ToString();
            inpMizurMoneNumber.Text = tblResult.Rows[0]["MizurMoneNumber"].ToString();
            inpVisitNumber.Text = VisitNumber;
            inpTZNUmber.Text = TZNumber.ToString();
            tdMizurData.Visible = true;
            tdNoDdata.Visible = false;
        }
        else
        {
            lblHeader.Text = "לא אותר מיקום תיק מזעור בארכיון תל בר";
            tdMizurData.Visible = false;
            tdNoDdata.Visible = true;
        }


    }
   
    protected void btnExit_Click(object sender, EventArgs e)
    {
       
    }
   

}