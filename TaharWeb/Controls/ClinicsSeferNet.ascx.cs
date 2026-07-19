using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using AppControls;


public partial class Controls_ClinicsSeferNet : System.Web.UI.UserControl
{
    public delegate void SetUnit(string UnitName);
    protected void Page_Load(object sender, EventArgs e)
    {
        
    }
    public void GetClinicsForDoctor(int DoctorLicense)
    {
        lblMessage.Visible = false;
        ViewState["DoctorLicense"] = DoctorLicense;
        SeferNetServices objSeferNet = new SeferNetServices(Session["UserName"].ToString(), Session["UserDomain"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
        string ErrorMessage;
        DataSet dsResult = objSeferNet.ClinicAndDoctorInfo(DoctorLicense, 0, int.Parse(Session["UserMosadForDemo"].ToString()), out ErrorMessage);
        DataView vResult = new DataView(dsResult.Tables[0]);
        vResult.Sort = "UnitCode";
        grdResult.DataSource = vResult;
        grdResult.DataBind();
        if (ErrorMessage.Length > 0)
        {
            lblMessage.Text = ErrorMessage;
            lblMessage.Visible = true;
        }
    }
    protected void lnkChoose_Click(object sender, EventArgs e)
    {
        LinkButton btnTemp=(LinkButton)sender;
        GridViewRow myRow=(GridViewRow)btnTemp.Parent.Parent;
        ViewState["UnitProps"] = grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + " : " + grdResult.DataKeys[myRow.RowIndex].Values[1].ToString();
        
    }
    public string GetUnit()
    {
        if (ViewState["UnitProps"] != null)
            return ViewState["UnitProps"].ToString();
        else
            return "";
    }

    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        GetClinicsForDoctor(int.Parse(ViewState["DoctorLicense"].ToString()));
    }
}