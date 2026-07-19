using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class MainSite_FDStartForTestim : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        Session["UserFullName"] = "שלמה בן ארי";
        Session["ChameleonHospID"] = "26";//"23";
        Session["HospBLCode"] = "0450";//"0452";

        Session["UserDomain"] = "KAPLAN";//"EMEK";
        Session["UserName"] = "shlomoba2";
        Session["UserPass"] = "MTIzNDU2YWJj";
        Session["UserMosad"] = "230000";
        Session["UserMosadForDemo"] = "123";
        Session["MosadType"] = "2";
        Session["isLogicalMosad"] = "0";
        Session["PrintPaymentForDTM"] = "0";
        Session["UserMosadAD"] = "Kaplan";
        Session["UserMosadLogin"] = "Kaplan";
        Session["DefaultPage"] = "../FirstDepartment/FDUnitsPatientsList.aspx";
        Session["UserLetterName"] = Session["UserFullName"].ToString() + "<br/>12345";
        Session["DiagnosisForClaim"] = null;
        Session["ClientIP"] = Request.UserHostAddress;

        BLLibrary.blSecurity objSec = new BLLibrary.blSecurity();
        string ClientInfo = "Shlomoba Testim";
        objSec.OpenNewSession(Session.SessionID, Request.UserHostAddress, Session["UserName"].ToString(), ClientInfo);
        Session["ClientIP"] = Request.UserHostAddress;

        //Response.Redirect("~/FirstDepartment/FDClaimsList.aspx");
        Response.Redirect("~/FirstDepartment/FDUnitsPatientsList.aspx");
    }
}