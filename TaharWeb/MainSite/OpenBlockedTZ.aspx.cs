using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_OpenBlockedTZ : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        if (!IsPostBack)
            FormInit();
    }
    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString());
        if (SessionResult > 0)
        {
            Session.Abandon(); Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        }
    }
    private void WriteToLog()
    {
        blSecurity Log = new blSecurity();
        blSecurity.CreateStructObject(0);     // for test only 
        //blSecurity.objQueryParams[0].ParamCode = 2;
        //blSecurity.objQueryParams[0].ParamValue = Session["Makat"].ToString();
        //blSecurity.objQueryParams[1].ParamCode = 1;
        //blSecurity.objQueryParams[1].ParamValue = Session["Teur"].ToString();
        //blSecurity.objQueryParams[1].SearchType = Session["SearchType"].ToString() == "1" ? "מכיל" : "מתחיל ב";
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 24, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        ClearFields();
    }
    private void ClearFields()
    {
        lblErrorMessage.Visible = false;
        btnOpenTZ.Enabled = false;
        lblMessage.Visible = false;
    }
    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        ClearFields();
        if (Utils.isInteger(inpTZNumber.Text))
        {
            blSysTablesGeneral objGeneral = new blSysTablesGeneral();
            DataTable tblResult = objGeneral.GetTZInBlackListProps(long.Parse(inpTZNumber.Text)).Tables[0];
            if (tblResult.Rows.Count > 0)
            {

                inpCheckNumber.Text = tblResult.Rows[0]["SifratBikoret"].ToString();
                inpClinicDemo.Text = tblResult.Rows[0]["ClinicName"].ToString();
                inpMahozClinic.Text = tblResult.Rows[0]["MosadName"].ToString();
                inpPathientName.Text = tblResult.Rows[0]["FullName"].ToString();
                lblMessage.Visible = true;
                lblMessage.Text = "האם ברצונך לפתוח את הת.ז. החסומה";
                btnOpenTZ.Enabled = true;
            }
            else
            {
                lblErrorMessage.Text = "ת.ז זו לא חסומה";
                lblErrorMessage.Visible = true;
            }
        }
        else
        {
            lblErrorMessage.Text = "יש להזין ערך נומרי לשדהה ת.ז";
            lblErrorMessage.Visible = true;
        }


    }

    protected void btnOpenTZ_Click(object sender, EventArgs e)
    {
        blSysTablesGeneral objGeneral = new blSysTablesGeneral();
        objGeneral.OpenTZInBlackList(long.Parse(inpTZNumber.Text), Session["UserName"].ToString());
        lblMessage.Text = "ת.ז. נפתחה לשימוש במערכת";
        lblMessage.Visible = true;
    }
}