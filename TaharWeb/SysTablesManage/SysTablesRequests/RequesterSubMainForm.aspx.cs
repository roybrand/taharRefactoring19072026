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

public partial class MainSite_RequesterSubMainForm : System.Web.UI.Page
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
        //if (Request["isClali"] != null)
        isClali = Request["isClali"].Equals("1");
        ViewState["GeneralMosad"] = isClali ? 0 : Session["UserMosad"];
        ViewState["RequesterRowID"] = Request["RequesterRowID"] == null ? "0" : Request["RequesterRowID"];
        ViewState["RequesterSubRowID"] = Request["RequesterSubRowID"] == null ? "0" : Request["RequesterSubRowID"];
        ViewState["SourceRequestID"] = Request["SourceRequestID"] == null ? "" : Request["SourceRequestID"];

        bool allowRequestersSubManage = true; // objblSecurity.IsObjectPermittedForUser(btnAddUpdate.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString(), "AllowRequestersSubManage");
            //Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowRequestersSubManage'", ',') > -1;
        bool allowRequestersSubManageClalMosdi = true;  //objblSecurity.IsObjectPermittedForUser(btnAddUpdate.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString(), "AllowRequestersSubManageWithClalMosdi");
            //Utils.StrTokenIdx(Session["UserRightsList"].ToString(), "'AllowRequestersSubManageClalMosdi'", ',') > -1;

        ViewState["IsVisibleBtnAddUpdate"] = true; // isClali && allowRequestersSubManageClalMosdi || !isClali && allowRequestersSubManage;            
        ViewState["IsVisibleBtnDelete"] = true; // isClali && allowRequestersSubManageClalMosdi || !isClali && allowRequestersSubManage;
            //objblSecurity.IsObjectPermittedForUser(btnDelete.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        ViewState["IsVisibleBtnRestore"] = true; // isClali && allowRequestersSubManageClalMosdi || !isClali && allowRequestersSubManage;
        //btnAddUpdate.Visible = bool.Parse(ViewState["IsVisibleBtnAddUpdate"].ToString());

        if (bool.Parse(ViewState["IsVisibleBtnAddUpdate"].ToString()))
        {
            btnAddUpdate.Visible = true;
            //RequesterSubProps.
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
        //if(ViewState["SourceRequestID"].ToString().Trim().Length>0)
        //    Response.Redirect("../../mainSite/RequestMainForm.aspx?&FromRequester=1&RequestID=" + ViewState["SourceRequestID"].ToString());
        //else
        Response.Redirect("ManageSubRequesters.aspx?Mosad=" + ViewState["GeneralMosad"].ToString() + "&RequesterRowID=" + ViewState["RequesterRowID"].ToString());        
    }
    protected void btnAddUpdate_Click(object sender, EventArgs e)
    {
        dsTbl_RequestersSub.Tbl_RequestersSubDataTable tbltmp = new dsTbl_RequestersSub.Tbl_RequestersSubDataTable();
        dsTbl_RequestersSub.Tbl_RequestersSubRow Tbl_RequestersSubRow = tbltmp.NewTbl_RequestersSubRow();
        string Message = RequesterSubProps.CheckFieldsOnPanel((DataRow)Tbl_RequestersSubRow);
        if (Message.Trim().Length > 0)  //error
        {
            divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
            lblMessage.Text = Message;
        }
        else
        {
            blSysTablesRequests objRequests = new blSysTablesRequests();
            Tbl_RequestersSubRow.UpdateUser = Session["UserName"].ToString();
            Tbl_RequestersSubRow.UpdateDate = DateTime.Now;
            Tbl_RequestersSubRow.RequesterRowID = int.Parse(ViewState["RequesterRowID"].ToString());
            Tbl_RequestersSubRow.Phone1Full = Tbl_RequestersSubRow.PhoneArea1 + "-" + Tbl_RequestersSubRow.Phone1;
            Tbl_RequestersSubRow.Phone2Full = Tbl_RequestersSubRow.PhoneArea2 + "-" + Tbl_RequestersSubRow.Phone2;
            Tbl_RequestersSubRow.FaxFull = Tbl_RequestersSubRow.FaxArea + "-" + Tbl_RequestersSubRow.Fax;
            Tbl_RequestersSubRow.IsDeleted = 0;
            //Tbl_RequestersSubRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());

            if (int.Parse(ViewState["RequesterSubRowID"].ToString()) > 0)
            {
                Tbl_RequestersSubRow.RequesterSubRowID = int.Parse(ViewState["RequesterSubRowID"].ToString());
                objRequests.UpdateRequesterSub(Tbl_RequestersSubRow);
                Response.Redirect("ManageSubRequesters.aspx?Mosad=" + ViewState["GeneralMosad"].ToString() + "&RequesterRowID=" + ViewState["RequesterRowID"].ToString());
            }
            /*else   
            {
                //Tbl_RequestersSubRow.AdditionalID = "";
                DataTable tblResult=objRequests.AddRequesterSub(Tbl_RequestersSubRow).Tables[0]; 
                /*if(tblResult.Rows.Count>0)
                {
                    ViewState["RequesterSubRowID"] = tblResult.Rows[0]["RequesterSubRowID"].ToString();
                    Tbl_RequestersSubRow.RequesterSubRowID = int.Parse(ViewState["RequesterSubRowID"].ToString());
                    Tbl_RequestersSubRow.RequesterSubCode = int.Parse(tblResult.Rows[0]["NewRequesterSubCode"].ToString());
                    
                    string AdditionalID = int.Parse(Session["UserMosad"].ToString()) == 860000
                        ? GetTafnitCode(Tbl_RequestersSubRow.RequesterSubCode.ToString(), Tbl_RequestersSubRow.RequesterGroup.ToString()) : "";

                    objRequests.UpdateRequesterSubAdditionalID(Tbl_RequestersSubRow.RequesterSubRowID, AdditionalID);
                    
                    Tbl_RequestersSubRow.AdditionalID = int.Parse(Session["UserMosad"].ToString()) == 860000
                                                        ? GetTafnitCode(Tbl_RequestersSubRow.RequesterSubCode.ToString(), Tbl_RequestersSubRow.RequesterGroup.ToString()): "";
                    objRequests.UpdateRequesterSub(Tbl_RequestersSubRow);
                }                
               if(ViewState["SourceRequestID"].ToString().Length==0) 
                Response.Redirect("RequesterSubMainForm.aspx?RequesterRowID=" + ViewState["RequesterRowID"].ToString());
            }*/
            
            //RequesterSubProps.RefreshData(int.Parse(ViewState["RequesterSubRowID"].ToString()));
            CacheManage objCache = new CacheManage();
            objCache.UpdateRequestersSub();
        }
    }
    protected void btnDelete_Click(object sender, EventArgs e)
    {
        blSysTablesRequests objRequest = new blSysTablesRequests();
        objRequest.DeleteRequesterSub(int.Parse(ViewState["RequesterSubRowID"].ToString()));
        RequesterSubProps.RefreshData(long.Parse(ViewState["RequesterSubRowID"].ToString()));
        CacheManage objCache = new CacheManage();
        objCache.UpdateRequestersSub();
    }
    protected void Page_PreRender(object sender, EventArgs e)
    {
        btnDelete.Visible = false;
        btnRestore.Visible = false;
        int  DeleteStatus=RequesterSubProps.CheckifCanDeleteStatus();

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
        objRequest.RestoreRequesterSub(int.Parse(ViewState["RequesterSubRowID"] .ToString()));
        RequesterSubProps.RefreshData(long.Parse(ViewState["RequesterSubRowID"].ToString()));
    }

    //private string GetTafnitCode(string Clnt_num, string Clnt_type)
    //{
    //    string sClnt_num = string.Empty;
    //    for (int i = 0; i < 5 - Clnt_num.Length; i++)
    //    {
    //        sClnt_num += "0";
    //    }
    //    sClnt_num += Clnt_num;
    //    string sClnt_type = string.Empty;
    //    for (int i = 0; i < 2 - Clnt_type.Length; i++)
    //    {
    //        sClnt_type += "0";
    //    }
    //    sClnt_type += Clnt_type;
    //    string TafnitCode = "1" + sClnt_type + sClnt_num;
    //    return TafnitCode;
    //}
}
