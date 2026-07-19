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
using DALLibrary.DataSets;

public partial class ManageSubRequesters : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();
        divMessage.Visible = false;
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 43, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        blSecurity objblSecurity = new blSecurity();
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        
        WriteToLog();
        ViewState["SortOrder"] = "RequesterSubName";
        ViewState["GeneralMosad"] = Request["Mosad"]; //Session["UserMosad"].ToString(); 
        ViewState["RequesterRowID"] = Request["RequesterRowID"];
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());// big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        DataTable dtRequesterProps = objblSysTablesRequests.GetRequesterProps(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(ViewState["RequesterRowID"].ToString())).Tables[0];
        inpMosad.Text = ViewState["GeneralMosad"].ToString();        
        inpRequesterCode.Text = dtRequesterProps.Rows[0]["RequesterCode"].ToString();
        lblRequesterName.Text = dtRequesterProps.Rows[0]["RequesterName"].ToString();

        ClearFields();
        GetData();
        //grdResult.DataSource = null;
        //grdResult.DataBind();                        
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        /*DataRow tmpRow = (DataRow)Session["RequestersSearchParams"];
        tmpRow["OrderByText"] = ViewState["SortOrder"].ToString();
        Session["RequestersSearchParams"] = tmpRow;*/
        SetDataOnGrid();
       
    }
    private void SetSearchParams()
    {        
    }
    private void GetData()
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();        
        DataTable tblResult = objblSysTablesRequests.GetAllRequestersSub(int.Parse(ViewState["RequesterRowID"].ToString())).Tables[0];
        //DataView dvResult = new DataView(tblResult);       
        //dvResult.RowFilter = "RequesterSubName LIKE '%" + inpRequesterSubNameSearch.Text.Trim() + "%'";        
        Session["RequestersSubManageResult"] = tblResult;        
        SetDataOnGrid();        
    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["RequestersSubManageResult"]);
        vResult.RowFilter = "RequesterSubName LIKE '%" + inpRequesterSubNameSearch.Text.Trim() + "%'";        
        vResult.Sort = ViewState["SortOrder"].ToString();        
        grdResult.DataSource = vResult;
        grdResult.DataBind();        
        ltrPages.Text = "";
        lblPagesText.Text = "";
        lblResultMsg.Text = "";

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            tblPaging.Visible = true;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " תתי גורמים מבקשים ";
            int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
            if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
                PageNumber++;
            ViewState["TotalPageQty"] = PageNumber;

            //PAGE NUMBERING
            int PageSize = int.Parse(ViewState["PagesinList"].ToString());

            int FromPage = PageSize * ((grdResult.PageIndex) / PageSize);
            int ToPage = PageSize + PageSize * ((grdResult.PageIndex) / PageSize); ;
            if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
                ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

            if (grdResult.PageIndex > 0)
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
            if (grdResult.PageIndex > 0)
            {
                if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex == FromPage) //first page in set 
                    ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
                else
                    ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

            }
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


            for (int i = FromPage; i < ToPage; i++)
            {
                int RealPage = i + 1;
                if (grdResult.PageIndex == i)
                    ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
                else
                    ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
            }

            if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            {
                if (grdResult.PageIndex % PageSize == 0 && grdResult.PageIndex > FromPage)
                    ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
                else
                    ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

            }
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

            if (grdResult.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



            //set text for paging 
            int CurrentPage = grdResult.PageIndex + 1;
            lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";

        }
        else
        {
             lblSearchResult.Text = "לא נמצאו תתי גורמים מבקשים בתחום הנבחר";
            trNoRowsMesage.Visible = true;
        }

       
    }
    private void ClearFields()
    {

        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        DataSet dsDPTables = objblSysTablesRequests.GetRequesterSubDPTTables(true);
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);

        inpRequesterSubName.Text = "";
        inpContactPersonName.Text = "";
        inpCity.Text = "";
        inpCityCode.Text = "";
        inpStreet.Text = "";
        inpHouse.Text = "";
        inpZIP.Text = "";
        inpTaDoar.Text = "";
        inpArea1.SelectedValue = "0";
        inpPhone1.Text ="";
        inpArea2.SelectedValue= "0";
        inpPhone2.Text="";
        inpFaxArea.SelectedValue = "0";
        inpFax.Text = "";
        inpMail.Text = "";
        inpRequesterSubNameSearch.Text = "";
        GetData();

        //if (Session["RequestersSubNewRequesterParams"] == null)
        //{
        //    PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestersSubManage", false, true, null);            
        //    //SetSearchParams();            
        //}
        //else
        //{
        //    DataRow tmpRow = (DataRow)Session["RequestersSubNewRequesterParams"];
        //    PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestersSubManage", true, true, tmpRow);          
        //}       
        //grdResult.DataSource = null;
        //grdResult.DataBind();
        //tblPaging.Visible = false;            
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        //Session["RequestersSubNewRequesterParams"] = null;
        ClearFields();               
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            //grdResult.PageIndex = 0;
            //SetSearchParams();
            GetData();
        }
    }
    private bool ValidateField()
    {
        string Error = "";
        divMessage.Visible = false;

       // checking fields
        if (Error.Trim().Length > 0)
        {
            divMessage.Visible = true;
            lblMessage.Text = Error;
            return false;
        }

        return true;
    }
  
   
    protected void btnRequestNumber_Click(object sender, EventArgs e)
    {
        LinkButton btnTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        string RequesterRowID = grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString();
        string isClali = grdResult.DataKeys[tmpRow.RowIndex].Values[1].ToString().Equals("0") ? "1" : "0";
        Response.Redirect("RequesterMainForm.aspx?RequesterRowID=" + RequesterRowID + "&isClali=" + isClali);
    }
    protected void btnPaging_Click(object sender, EventArgs e)
    {
        int CurrentPage = int.Parse(hidPageCode.Value);
        if (CurrentPage < 0)
            grdResult.PageIndex = 0;
        else if (CurrentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            grdResult.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["PagesinList"].ToString());
        else
        {
            if (grdResult.PageIndex - CurrentPage == int.Parse(ViewState["PagesinList"].ToString())) //change page 
                grdResult.PageIndex--;
            else
                grdResult.PageIndex = CurrentPage;
        }

        SetDataOnGrid();
    }

    protected void btnAdd_Click(object sender, EventArgs e)
    {
        blSysTablesRequests objblSysTablesRequests = new blSysTablesRequests();
        dsTbl_RequestersSub.Tbl_RequestersSubDataTable tbltmp = new dsTbl_RequestersSub.Tbl_RequestersSubDataTable();
        dsTbl_RequestersSub.Tbl_RequestersSubRow Tbl_RequestersSubRow = tbltmp.NewTbl_RequestersSubRow();
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        string Message = "";

        inpCityCode.Text = objblSysTablesGeneral.GetCityCodeByName(inpCity.Text).ToString();

        Tbl_RequestersSubRow.RequesterSubName = inpRequesterSubName.Text;
        Tbl_RequestersSubRow.ContactPersonName = inpContactPersonName.Text;
        Tbl_RequestersSubRow.City = inpCityCode.Text.Trim().Equals("") ? 0 : int.Parse(inpCityCode.Text);
        Tbl_RequestersSubRow.Street = inpStreet.Text;
        Tbl_RequestersSubRow.House = inpHouse.Text;
        Tbl_RequestersSubRow.ZipCode = inpZIP.Text.Trim().Equals("") ? 0 : int.Parse(inpZIP.Text);
        Tbl_RequestersSubRow.TaDoar = inpTaDoar.Text;
        Tbl_RequestersSubRow.PhoneArea1 = inpArea1.Text;
        Tbl_RequestersSubRow.Phone1 = inpPhone1.Text;
        Tbl_RequestersSubRow.Phone1Full = inpArea1.Text + '-' + inpPhone1.Text;
        Tbl_RequestersSubRow.PhoneArea2 = inpArea2.Text;
        Tbl_RequestersSubRow.Phone2 = inpPhone2.Text;
        Tbl_RequestersSubRow.Phone2Full = inpArea2.Text + '-' + inpPhone2.Text;
        Tbl_RequestersSubRow.FaxArea = inpFaxArea.Text;
        Tbl_RequestersSubRow.Fax = inpFax.Text;
        Tbl_RequestersSubRow.FaxFull = inpFaxArea.Text + '-' + inpFax.Text;
        Tbl_RequestersSubRow.Email = inpMail.Text;


        //Message = PageBuilding.CheckFieldsForPage(pnlMainUpdate, "RequesterProps", (DataRow)Tbl_RequestersSubRow);

        //string Message = CheckFieldsOnPanel((DataRow)Tbl_RequestersSubRow);
        if (Message.Trim().Length > 0)  //error
        {
            divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
            lblMessage.Text = Message;
        }
        else
        {
            blSysTablesRequests objRequests = new blSysTablesRequests();
            Tbl_RequestersSubRow.RequesterRowID = int.Parse(ViewState["RequesterRowID"].ToString());
            Tbl_RequestersSubRow.UpdateUser = Session["UserName"].ToString();
            Tbl_RequestersSubRow.UpdateDate = DateTime.Today;
            Tbl_RequestersSubRow.IsDeleted = 0;

            /*Tbl_RequestersSubRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());

            if (long.Parse(ViewState["RequesterSubRowID"].ToString()) > 0)
            {
               Tbl_RequestersSubRow.RequesterSubRowID = int.Parse(ViewState["RequesterSubRowID"].ToString());
               objRequests.UpdateRequester(Tbl_RequestersSubRow);                
            }
            else   
            {*/               
                DataTable tblResult=objRequests.AddRequesterSub(Tbl_RequestersSubRow).Tables[0]; 
                if(tblResult.Rows.Count>0)
                {
                    ViewState["RequesterSubRowID"] = tblResult.Rows[0]["RequesterSubRowID"].ToString();
                    Tbl_RequestersSubRow.RequesterSubRowID = int.Parse(ViewState["RequesterSubRowID"].ToString());
                    //Tbl_RequestersSubRow.RequesterSubCode = int.Parse(tblResult.Rows[0]["NewRequesterSubCode"].ToString());
                    
                    //string AdditionalID = int.Parse(Session["UserMosad"].ToString()) == 860000
                    //    ? GetTafnitCode(Tbl_RequestersSubRow.RequesterSubCode.ToString(), Tbl_RequestersSubRow.RequesterGroup.ToString()) : "";

                    //objRequests.UpdateRequesterAdditionalID(Tbl_RequestersSubRow.RequesterSubRowID, AdditionalID);
                    
                    //Tbl_RequestersRow.AdditionalID = int.Parse(Session["UserMosad"].ToString()) == 860000
                    //                                    ? GetTafnitCode(Tbl_RequestersRow.RequesterCode.ToString(), Tbl_RequestersRow.RequesterGroup.ToString()): "";
                    //objRequests.UpdateRequester(Tbl_RequestersRow);
                }
                
               //if(ViewState["SourceRequestID"].ToString().Length==0) Response.Redirect("RequesterSubMainForm.aspx?RequesterRowID=" + ViewState["RequesterRowID"].ToString());
            //}
            
            RefreshData(long.Parse(ViewState["RequesterRowID"].ToString()));
            CacheManage objCache = new CacheManage();
            objCache.UpdateRequestersSub();
            ClearFields();
        }        
    }

    public void RefreshData(long RequesterRowID)
    {        
        GetData();        
    }

    protected void btnRequestSubName_Click(object sender, EventArgs e)
    {
        LinkButton tmpLinkButton = (LinkButton)sender;        
        
        GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;        
        int RequesterSubRowID = int.Parse(grdResult.DataKeys[gvr.RowIndex].Values[0].ToString());

        string isClali = int.Parse(ViewState["GeneralMosad"].ToString()) > 0 ? "0" : "1";

        Response.Redirect("RequesterSubMainForm.aspx?isClali=" + isClali + "&RequesterSubRowID=" + RequesterSubRowID + "&RequesterRowID=" + int.Parse(ViewState["RequesterRowID"].ToString()));
    }
    protected void btnExit_Click(object sender, EventArgs e)
    {
        string isClali = int.Parse(ViewState["GeneralMosad"].ToString()) > 0 ? "0" : "1";

        Response.Redirect("RequesterMainForm.aspx?isClali=" + isClali + "&RequesterRowID=" + int.Parse(ViewState["RequesterRowID"].ToString()));
    }
}
