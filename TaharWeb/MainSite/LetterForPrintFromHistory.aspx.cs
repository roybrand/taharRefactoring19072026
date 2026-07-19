using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;

public partial class MainSite_LetterForPrintFromHistory : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();

        if (!IsPostBack)
            PrintLetter();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 10, 0, blSecurity.objQueryParams);
    }
    private void PrintLetter()
    {
        WriteToLog();
        ViewState["LetterName"] = "";
        ViewState["LetterID"] = "0";
        ViewState["UnitMail"] = "";
        ViewState["UnitFaxMail"] = "";
        if (Utils.isInteger(Request["LetterRowID"]))
        {
            long LetterRowID = long.Parse(Request["LetterRowID"]);            

            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.GetLetterPropsFromHistory(LetterRowID).Tables[0];
            if (tblResult.Rows.Count > 0)
            { 
                ltrLetterBody.Text=tblResult.Rows[0]["HTMLBody"].ToString();
                ViewState["LetterName"] = tblResult.Rows[0]["LetterName"].ToString();
                ViewState["LetterID"] = tblResult.Rows[0]["LetterCode"].ToString();
                ViewState["RequirementID"] = tblResult.Rows[0]["RequirementID"].ToString();
                ViewState["UnitMail"] = tblResult.Rows[0]["AllowSendMail"].ToString().Equals("1") ? tblResult.Rows[0]["UnitMail"].ToString() : "";
                ViewState["UnitFaxMail"] = tblResult.Rows[0]["AllowSendFax"].ToString().Equals("1") ? tblResult.Rows[0]["InterFax"].ToString() : "";
            }           
        }
        else if (Utils.isInteger(Request["LetterMerukazRowID"]))
        {
            long LetterMerukazRowID = long.Parse(Request["LetterMerukazRowID"]);

            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.GetMerukazLetterPropsFromHistory(LetterMerukazRowID).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                ltrLetterBody.Text = tblResult.Rows[0]["HTMLBody"].ToString();
                ViewState["LetterName"] = tblResult.Rows[0]["LetterName"].ToString();
                ViewState["LetterID"] = tblResult.Rows[0]["LetterCode"].ToString();
                ViewState["UnitMail"] = tblResult.Rows[0]["AllowSendMail"].ToString().Equals("1") ? tblResult.Rows[0]["UnitMail"].ToString() : "";
                ViewState["UnitFaxMail"] = tblResult.Rows[0]["AllowSendFax"].ToString().Equals("1") ? tblResult.Rows[0]["InterFax"].ToString() : "";
            }
        }
        else if(Utils.isInteger(Request["ItemID"]))
        {
            long ItemID = long.Parse(Request["ItemID"]);
            blRequests objblRequests = new blRequests();
            DataTable tblResult = objblRequests.GetMerukazLettersHistoryForItem(ItemID,int.Parse(Request["ItemType"])).Tables[0];
            if (tblResult.Rows.Count > 0)
            { 
                ltrLetterBody.Text=tblResult.Rows[0]["HTMLBody"].ToString();
                ViewState["UnitMail"] = tblResult.Rows[0]["AllowSendMail"].ToString().Equals("1") ? tblResult.Rows[0]["UnitMail"].ToString() : "";
                ViewState["UnitFaxMail"] = tblResult.Rows[0]["AllowSendFax"].ToString().Equals("1") ? tblResult.Rows[0]["InterFax"].ToString() : "";
            }
        }

        btnSend.Visible = ViewState["UnitMail"].ToString().Length > 0;
        btnFaxSend.Visible = ViewState["UnitFaxMail"].ToString().Length > 10;
    }
    protected void btnSave_Click(object sender, EventArgs e)
    {
        //blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        //DataView vGlobal = new DataView(objblSysTablesGeneral.GetAllParams().Tables[0]);
        //vGlobal.RowFilter = "ParamCode='NotReplayMail'";
        //string NotReplay = "";
        //if (vGlobal.Count > 0)
        //{
        //    NotReplay = vGlobal[0]["ParamValue"].ToString();
        //}
        string MailFrom = ConfigurationManager.AppSettings["FromMail"];
       // if ((int.Parse(ViewState["LetterID"].ToString()) == 6 || int.Parse(ViewState["LetterID"].ToString()) == 7 || int.Parse(ViewState["LetterID"].ToString()) == 8) && Session["UserMail"] != null)
        if (Session["UserMail"] != null)
          MailFrom = Session["UserMail"].ToString();
        SendMail objSendMail = new SendMail(ViewState["UnitMail"].ToString(), MailFrom);
        string BodyTemp = objSendMail.AddHTMLHeader() + ltrLetterBody.Text + objSendMail.AddHTMLFooter();// "<div style=\"width:660px;text-align:center;margin-top:10px;color:red\">*****************************************************<br><strong>  "
                           //  + NotReplay + "     </strong><br>*****************************************************</div>" + ltrLetterBody.Text + objSendMail.AddHTMLFooter();
        objSendMail.Sending(BodyTemp, ViewState["LetterName"].ToString());
      
    }
    protected void btnFaxSend_Click(object sender, EventArgs e)
    {
        long RequirementID = 0;
        if (ViewState["UnitFaxMail"].ToString().IndexOf("+") < 0)
            ViewState["UnitFaxMail"] = "+" + ViewState["UnitFaxMail"].ToString().Trim();
        if (ViewState["RequirementID"] != null)
            RequirementID = long.Parse(ViewState["RequirementID"].ToString());
        SendMSMQ objMSMQ = new SendMSMQ();
        objMSMQ.SendMessage(ltrLetterBody.Text, int.Parse(Session["UserMosad"].ToString()), RequirementID, ViewState["UnitFaxMail"].ToString(), ViewState["LetterName"].ToString(), Session["UserName"].ToString(), int.Parse(ViewState["LetterID"].ToString()));
    }
}
