using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Data;
using System.Configuration;
using DALLibrary.DataSets;

public partial class MainSite_RequesterMainForm : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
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
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 45, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        blSecurity objblSecurity = new blSecurity();
        WriteToLog();
        bool isClali=false;
        if (Request["isClali"] != null)
            isClali = Request["isClali"].Equals("1");
        ViewState["GeneralMosad"] = isClali ? 0 : Session["UserMosad"];
        ViewState["RequesterRowID"] = Request["RequesterRowID"] == null ? "0" : Request["RequesterRowID"];
        ViewState["SourceRequestID"] = Request["SourceRequestID"] == null ? "" : Request["SourceRequestID"];

        bool allowRequestersManage = objblSecurity.IsObjectPermittedForUser(btnAddUpdate.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString(),"AllowRequestersManage");
            //Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowRequestersManage'", ',') > -1;
        bool allowRequestersManageClalMosdi = objblSecurity.IsObjectPermittedForUser(btnAddUpdate.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString(),"AllowRequestersManageWithClalMosdi");
            //Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowRequestersManageClalMosdi'", ',') > -1;

        ViewState["IsVisibleBtnAddUpdate"] = isClali && allowRequestersManageClalMosdi || !isClali && allowRequestersManage;            
        ViewState["IsVisibleBtnDelete"] = isClali && allowRequestersManageClalMosdi || !isClali && allowRequestersManage;
            //objblSecurity.IsObjectPermittedForUser(btnDelete.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        ViewState["IsVisibleBtnRestore"] = isClali && allowRequestersManageClalMosdi || !isClali && allowRequestersManage;
        //btnAddUpdate.Visible = bool.Parse(ViewState["IsVisibleBtnAddUpdate"].ToString());

        if (bool.Parse(ViewState["IsVisibleBtnAddUpdate"].ToString()))
        {
            btnAddUpdate.Visible = true;
            //RequesterProps.
        }
        else
        {
            btnAddUpdate.Visible = false;
        }

            //objblSecurity.IsObjectPermittedForUser(btnAddUpdate.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        btnDelete.Visible = bool.Parse(ViewState["IsVisibleBtnDelete"].ToString());
        btnRestore.Visible = bool.Parse(ViewState["IsVisibleBtnRestore"].ToString());
            //objblSecurity.IsObjectPermittedForUser(btnRestore.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
    }

    protected void btnExit_Click(object sender, EventArgs e)
    {
        if(ViewState["SourceRequestID"].ToString().Trim().Length>0)
            Response.Redirect("../../mainSite/RequestMainForm.aspx?&FromRequester=1&RequestID=" + ViewState["SourceRequestID"].ToString());
        else
           Response.Redirect("ManageRequesters.aspx");
    }
    protected void btnAddUpdate_Click(object sender, EventArgs e)
    {
        dsTbl_Requesters.Tbl_RequestersDataTable tbltmp = new dsTbl_Requesters.Tbl_RequestersDataTable();
        dsTbl_Requesters.Tbl_RequestersRow Tbl_RequestersRow = tbltmp.NewTbl_RequestersRow();
        string Message = RequesterProps.CheckFieldsOnPanel((DataRow)Tbl_RequestersRow);
        if (Message.Trim().Length > 0)  //error
        {
            divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
            lblMessage.Text = Message;
        }
        else
        {
            blSysTablesRequests objRequests = new blSysTablesRequests();
            Tbl_RequestersRow.UpdateUser = Session["UserName"].ToString();
            Tbl_RequestersRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());

            if (long.Parse(ViewState["RequesterRowID"].ToString()) > 0)
            {
                Tbl_RequestersRow.RequesterRowID = int.Parse(ViewState["RequesterRowID"].ToString());
                objRequests.UpdateRequester(Tbl_RequestersRow);
                RequesterProps.UpdatePaymentTypes(long.Parse(ViewState["RequesterRowID"].ToString()));
            }
            else   
            {
                Tbl_RequestersRow.AdditionalID = "";
                DataTable tblResult=objRequests.AddRequester(Tbl_RequestersRow).Tables[0]; 
                if(tblResult.Rows.Count>0)
                {
                    ViewState["RequesterRowID"] = tblResult.Rows[0]["RequesterRowID"].ToString();
                    Tbl_RequestersRow.RequesterRowID = int.Parse(ViewState["RequesterRowID"].ToString());
                    Tbl_RequestersRow.RequesterCode = int.Parse(tblResult.Rows[0]["NewRequesterCode"].ToString());
                    
                    string AdditionalID = int.Parse(Session["UserMosad"].ToString()) == 860000
                        ? GetTafnitCode(Tbl_RequestersRow.RequesterCode.ToString(), Tbl_RequestersRow.RequesterGroup.ToString()) : "";

                    objRequests.UpdateRequesterAdditionalID(Tbl_RequestersRow.RequesterRowID, AdditionalID);
                    
                    //Tbl_RequestersRow.AdditionalID = int.Parse(Session["UserMosad"].ToString()) == 860000
                    //                                    ? GetTafnitCode(Tbl_RequestersRow.RequesterCode.ToString(), Tbl_RequestersRow.RequesterGroup.ToString()): "";
                    //objRequests.UpdateRequester(Tbl_RequestersRow);
                }
                RequesterProps.UpdatePaymentTypes(long.Parse(ViewState["RequesterRowID"].ToString()));
               if(ViewState["SourceRequestID"].ToString().Length==0) Response.Redirect("RequesterMainForm.aspx?RequesterRowID=" + ViewState["RequesterRowID"].ToString());
            }
            
            RequesterProps.RefreshData(long.Parse(ViewState["RequesterRowID"].ToString()));
            CacheManage objCache = new CacheManage();
            objCache.UpdateRequesters();
        }
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        objRequest.DeleteRequester(int.Parse(ViewState["RequesterRowID"].ToString()));
        RequesterProps.RefreshData(long.Parse(ViewState["RequesterRowID"].ToString()));
        CacheManage objCache = new CacheManage();
        objCache.UpdateRequesters();
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        btnDelete.Visible = false;
        btnRestore.Visible = false;
        int  DeleteStatus=RequesterProps.CheckifCanDeleteStatus();

        if (bool.Parse(ViewState["IsVisibleBtnDelete"].ToString()))
        {
            if (DeleteStatus == 1)
                btnDelete.Visible = true;
            else if (DeleteStatus == 2)
                btnRestore.Visible = true;
        }
    }
   
    protected void btnRestore_Click(object sender, EventArgs e)
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        objRequest.RestoreRequester(int.Parse(ViewState["RequesterRowID"] .ToString()));
        RequesterProps.RefreshData(long.Parse(ViewState["RequesterRowID"].ToString()));
    }

    private string GetTafnitCode(string Clnt_num, string Clnt_type)
    {
        string sClnt_num = string.Empty;
        for (int i = 0; i < 5 - Clnt_num.Length; i++)
        {
            sClnt_num += "0";
        }
        sClnt_num += Clnt_num;
        string sClnt_type = string.Empty;
        for (int i = 0; i < 2 - Clnt_type.Length; i++)
        {
            sClnt_type += "0";
        }
        sClnt_type += Clnt_type;
        string TafnitCode = "1" + sClnt_type + sClnt_num;
        return TafnitCode;
    }

    protected void btnRequeterSub_Click(object sender, EventArgs e)
    {
        Response.Redirect("ManageSubRequesters.aspx?Mosad=" + ViewState["GeneralMosad"].ToString() + "&RequesterRowID=" + ViewState["RequesterRowID"].ToString());
    }
}
