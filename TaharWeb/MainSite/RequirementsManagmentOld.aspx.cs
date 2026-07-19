using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Web.Security;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using BLLibrary;
using DALLibrary.DataSets;


public partial class MainSite_RequirementsManagmentOld : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 50, 0, blSecurity.objQueryParams);
    }
    
    private void FormInit()
    {
        WriteToLog();
        ViewState["SortOrder"] = "UnitDesc";
        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        grdMerukaz.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
        SetSearchParams();
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        GetData();
    }
    protected void grdResult_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdResult.PageIndex = e.NewPageIndex;
        SetDataOnGrid();
        
    }
    protected void grdResult_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdResult, e.SortExpression, ViewState["SortOrder"].ToString());
        DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
        tmpRow["OrderByText"] = ViewState["SortOrder"].ToString();
        Session["RequirementSearchParams"] = tmpRow;
        SetDataOnGrid();
    }
    private void SetSearchParams()
    {
        dsRequirementForSearchOld.RequirementForSearchParamsDataTable RequirementsTable = new dsRequirementForSearchOld.RequirementForSearchParamsDataTable();
        dsRequirementForSearchOld.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsTable.NewRequirementForSearchParamsRow();

        RequirementsForSearchRow.Mosad = int.Parse(ViewState["GeneralMosad"].ToString());
        RequirementsForSearchRow.RequesterGroup = short.Parse(inpRequesterGroup.SelectedValue);
        RequirementsForSearchRow.Requester = short.Parse(inpRequester.SelectedValue);

        RequirementsForSearchRow.RequesterType = short.Parse(inpRequesterType1.SelectedValue);
        RequirementsForSearchRow.RequesterTypeDesc = inpRequesterType1.SelectedItem.Text;

        RequirementsForSearchRow.Status = byte.Parse(inpStatus.SelectedValue);
        RequirementsForSearchRow.StatusInner = byte.Parse(inpStatusInner.SelectedValue);
        RequirementsForSearchRow.NohalType = byte.Parse(inpNohal.SelectedValue);
        RequirementsForSearchRow.NohalTypeDesc = inpNohal.SelectedItem.Text;

        RequirementsForSearchRow.RequesterGroupDesc = inpRequesterGroup.SelectedItem.Text;
        RequirementsForSearchRow.RequesterDesc = inpRequester.SelectedItem.Text;

        RequirementsForSearchRow.StatusDesc = inpStatus.SelectedItem.Text;
        RequirementsForSearchRow.StatusInnerDesc = inpStatusInner.SelectedItem.Text;


        switch (byte.Parse(inpSortType.SelectedValue))
        {
            case 1: RequirementsForSearchRow.OrderByText = ViewState["SortOrder"]+",CreateDate";
                RequirementsForSearchRow.OrderByTextDesc = inpSortType.SelectedItem.Text;
                     break;
            case 2: RequirementsForSearchRow.OrderByText = ViewState["SortOrder"] + ",FullPaceintname";
                     RequirementsForSearchRow.OrderByTextDesc = inpSortType.SelectedItem.Text;
                     break;
            case 3: RequirementsForSearchRow.OrderByText = ViewState["SortOrder"] + ",Status";
                     RequirementsForSearchRow.OrderByTextDesc = inpSortType.SelectedItem.Text;
                     break;
            default:break;
        }

      
        
        char[] delimiter = new char[] { ':' };
        string[] UnitProp = inpClinic.Text.Split(delimiter);
        RequirementsForSearchRow.Unit = 0;
        if (UnitProp.Length == 2)
        {
            int UnitCode = 0;
            int.TryParse(UnitProp[0].Trim(), out UnitCode);
            RequirementsForSearchRow.Unit = UnitCode;
        }
        RequirementsForSearchRow.UnitDesc = inpClinic.Text;
        RequirementsForSearchRow.FromDate = DateTime.Parse(inpFromDate.Text);
        RequirementsForSearchRow.ToDate = DateTime.Parse(inpToDate.Text);

        RequirementsForSearchRow.DateType = byte.Parse(inpDateType.SelectedValue);
        RequirementsForSearchRow.DateTypeDesc = inpDateType.SelectedItem.Text;

         RequirementsForSearchRow.ViewType=byte.Parse(inpViewType.SelectedValue);
         RequirementsForSearchRow.ViewTypeDesc = inpViewType.SelectedItem.Text;
         RequirementsForSearchRow.ViewComment = byte.Parse(inpViewComment.SelectedValue);
        Session["RequirementSearchParams"] = RequirementsForSearchRow;

    }
    private void GetData()
    {
       

        lblSearchResult.ForeColor = System.Drawing.Color.Black;
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            blRequirementsOld objReuirement = new blRequirementsOld();

            dsRequirementForSearchOld.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearchOld.RequirementForSearchParamsRow)Session["RequirementSearchParams"];
            DataTable tblResult = objReuirement.GetRequirementList(RequirementsForSearchRow).Tables[0];
            Session["RequirementSearchResult"] = tblResult;
            SetDataOnGrid();
        }
        else
        {
            trNoRowsMesage.Visible = true;
            lblSearchResult.ForeColor = System.Drawing.Color.Red;
            lblSearchResult.Text = "לקבלת תוצאות חדשות יש להמתין " + ConfigurationManager.AppSettings["MinRequestTimeSpanSec"] + " שניות";
        }
        Session["LastRequestTime"] = DateTime.Now;
       

    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
        DataView vResult = new DataView((DataTable)Session["RequirementSearchResult"]);
        string AdditionalSort="";
        if(tmpRow["OrderByText"].ToString().Length>0 && inpViewType.SelectedIndex==0)
            AdditionalSort=tmpRow["OrderByText"].ToString();
        if (inpRequesterType1.SelectedValue.Equals("1"))
        {
            if (ViewState["SortOrder"].ToString().Length == 0)
            {
                ViewState["SortOrder"] = "UnitDesc";
            }
            if (inpViewType.SelectedValue.Equals("1"))
            {
               
                ((BoundField)grdResult.Columns[7]).DataField = "RequesterName";
                ((BoundField)grdResult.Columns[8]).DataField = "UnitDesc";
                grdResult.Columns[7].HeaderText = "גורם מבקש";
                grdResult.Columns[8].HeaderText = "מרפאה/יחידה";
               // ViewState["SortOrder"] = ViewState["SortOrder"] +AdditionalSort;
                vResult.Sort = ViewState["SortOrder"].ToString();
            }
            else
            {
                ((BoundField)grdMerukaz.Columns[1]).DataField = "UnitDesc";
                grdMerukaz.Columns[1].HeaderText = "מרפאה/יחידה";
               //ViewState["SortOrder"] = ViewState["SortOrder"];
               
            }
        }
        else
        {
            if (ViewState["SortOrder"].ToString().Length == 0)
            {
                ViewState["SortOrder"] = "RequesterName";
            }
            if (inpViewType.SelectedValue.Equals("1"))
            {
                ((BoundField)grdResult.Columns[8]).DataField = "RequesterName";
                ((BoundField)grdResult.Columns[7]).DataField = "UnitDesc";
                grdResult.Columns[8].HeaderText = "גורם מבקש";
                grdResult.Columns[7].HeaderText = "מרפאה/יחידה";
              //  ViewState["SortOrder"] = ViewState["SortOrder"] + AdditionalSort;
                vResult.Sort = ViewState["SortOrder"].ToString();
            }
            else
            {
                ((BoundField)grdMerukaz.Columns[1]).DataField = "RequesterName";
                grdMerukaz.Columns[1].HeaderText = "גורם מבקש";
            //    ViewState["SortOrder"] = ViewState["SortOrder"];
               
            }
        }
        
        if (inpViewType.SelectedIndex == 0)
        {
            string [] DataKeys;
            switch (int.Parse(inpViewComment.SelectedValue))
            {
                case 1:DataKeys=new string[4]{"RequirementID","RequestID", "isFather","Comments"};
                    break;
                case 2: DataKeys = new string[4] {  "RequirementID", "RequestID", "isFather","CommentToUnit" };
                    break;
                case 3: DataKeys = new string[4] {  "RequirementID", "RequestID", "isFather","CommentToRequester" };
                    break;
                default: DataKeys = new string[3] { "RequirementID", "RequestID", "isFather" };
                    break;
            }
        
            grdResult.DataKeyNames=DataKeys; 

            grdResult.DataSource = vResult;
            grdResult.DataBind();
            grdMerukaz.Visible = false;
            grdMerukaz.DataSource = null;
            grdMerukaz.DataBind();
            grdResult.Visible = true;
        }
        else
        {
            grdMerukaz.DataSource = vResult;
            grdMerukaz.DataBind();
            grdMerukaz.Visible = true;
            grdResult.Visible = false;
            grdResult.DataSource = null;
            grdResult.DataBind();
        }

        lnkPrint.Visible = grdResult.Rows.Count > 0 || grdMerukaz.Rows.Count>0;

        if (grdResult.Rows.Count > 0 || grdMerukaz.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            if (inpViewType.SelectedValue.Equals("1"))
                lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
            else
            {
                int TotalRequirements = 0;
                //foreach (GridViewRow myRow in grdMerukaz.Rows)
                //{
                //    TotalRequirements += int.Parse(grdMerukaz.DataKeys[myRow.RowIndex].Values[0].ToString());
                //}
                for (int i = 0; i < vResult.Count; i++)                                                      
                {
                    TotalRequirements += int.Parse(vResult[i]["RowQty"].ToString());
                }
                lblResultMsg.Text = "נמצאו " + TotalRequirements + " רשומות ";
            }
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            //string FirstColumnValue = "";
            //foreach (GridViewRow myRow in grdResult.Rows)
            //{
            //    if (FirstColumnValue.Equals(myRow.Cells[8].Text))
            //        myRow.Cells[8].Text = "";
            //    else
            //        FirstColumnValue = myRow.Cells[8].Text;
            //}
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו דרישות בתחום המבוקש";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
        }
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            myRow.Attributes.Remove("onmouseover");
            myRow.Attributes.Remove("onmouseout");
            myRow.Attributes.Add("onmouseover","javascript:ViewComment(this)");
            myRow.Attributes.Add("onmouseout", "javascript:HideDiv(this)");
           if (grdResult.DataKeyNames.Length>3) // add tooltip 
               myRow.ToolTip = grdResult.DataKeys[myRow.RowIndex].Values[grdResult.DataKeyNames.Length-1].ToString();

           HyperLink lnkTmp = (HyperLink)myRow.FindControl("lnkRequirement");
            if (grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1"))
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementFatherMainForm.aspx?RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                lnkTmp.ToolTip = "דרישה מרוכזת";
                //lnkTmp.ForeColor = System.Drawing.Color.White;
                myRow.Cells[0].BackColor = System.Drawing.Color.LightSkyBlue;
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה מרוכזת', this.href,555,920)";
            }
            else
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה', this.href,555,920)";
            }
        }

        int PageNumber = vResult.Count / int.Parse(ViewState["PageSize"].ToString());
        if (vResult.Count % int.Parse(ViewState["PageSize"].ToString()) > 0)
            PageNumber++;
        ViewState["TotalPageQty"] = PageNumber;
        GridView grdTemp;
        if (inpViewType.SelectedIndex == 0)
            grdTemp = grdResult;
        else
            grdTemp = grdMerukaz;
        //PAGE NUMBERING
        int PageSize = int.Parse(ViewState["PagesinList"].ToString());

        int FromPage = PageSize * ((grdTemp.PageIndex) / PageSize);
        int ToPage = PageSize + PageSize * ((grdTemp.PageIndex) / PageSize); ;
        if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (grdTemp.PageIndex > 0)
            ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "<<" + "</a>&nbsp;&nbsp;";
        if (grdTemp.PageIndex > 0)
        {
            if (grdTemp.PageIndex % PageSize == 0 && grdTemp.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdTemp.PageIndex - 1) + ");\">" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a disabled=true class=page>" + "קודם" + "</a>&nbsp;&nbsp;&nbsp;";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (grdTemp.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>&nbsp;&nbsp;";
        }

        if (grdTemp.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (grdTemp.PageIndex % PageSize == 0 && grdTemp.PageIndex > FromPage)
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";
            else
                ltrPages.Text += "&nbsp;&nbsp;" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>&nbsp;&nbsp;";

        }
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + "הבא" + "</a>&nbsp;&nbsp;";

        if (grdTemp.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>&nbsp;&nbsp;";
        else
            ltrPages.Text += "&nbsp;&nbsp;" + "<a class=page disabled=true>" + " >> " + "</a>&nbsp;&nbsp;";



        //set text for paging 
        int CurrentPage = grdTemp.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }
    private void ClearFields()
    {

        blRequirementsOld objReuirement = new blRequirementsOld();
        DataSet dsDPTables = objReuirement.GetRequirementSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 0);
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        
        if (Session["RequirementSearchParams"] == null)
        {
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequirementManage", false, true, null);
            inpFromDate.Text = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
           
            inpStatus.SelectedIndex = -1;
            inpStatus.Items.FindByValue("1").Selected = true;
            inpStatusInner.SelectedIndex = 0;         
            inpRequester.SelectedIndex = 0;
            inpRequesterType1.SelectedIndex = 0;
            
            inpNohal.SelectedIndex = 0;
            inpDateType.SelectedIndex = 0;
            inpSortType.SelectedIndex = 0;
            inpViewType.SelectedIndex = 0;
            inpViewComment.SelectedIndex = 2;
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequirementManage", true, true, tmpRow);
            inpRequester.SelectedIndex = 0;
            if (inpRequesterGroup.SelectedIndex > 0)
            {
                SetRequestersByGroup(); // set requester if exists
                inpRequester.SelectedIndex = -1;
                try
                {
                    inpRequester.Items.FindByValue(tmpRow["Requester"].ToString()).Selected = true;
                }
                catch
                {
                    inpRequester.SelectedIndex = 0;
                }
            }

            inpViewComment.SelectedIndex = -1;
            try
            {
                inpViewComment.Items.FindByValue(tmpRow["ViewComment"].ToString()).Selected = true;
            }
            catch
            {
                inpViewComment.SelectedIndex = 2;
            }
          
        }
    //    SetRequesterTypeFields();

      

    }
      
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["RequirementSearchParams"] = null;
        ClearFields();
        SetSearchParams();
        GetData();


       
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            grdResult.PageIndex = 0;
            SetSearchParams();
            GetData();
        }
    }
    private bool ValidateField()
    {
        string Error = "";
       

        //inpFromDate.Text = Utils.BuildDate(inpFromDate.Text);
        //inpToDate.Text = Utils.BuildDate(inpToDate.Text);

       
        if ((inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0))
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה לבחור טווח תאריכים ";
        }

        try
        { 
            if(DateTime.Parse(inpFromDate.Text)>DateTime.Parse(inpToDate.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (DateTime.Parse(inpToDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }

        return true;
    }
    protected void inpRequesterGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetRequestersByGroup();
    }
    private void SetRequestersByGroup()
    {
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue));
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpRequesterGroup.SelectedIndex = -1;
        inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;
    }
   

    protected void btnPaging_Click(object sender, EventArgs e)
    {
        if (inpViewType.SelectedIndex == 0)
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
        }
        else
        {
            int CurrentPage = int.Parse(hidPageCode.Value);
            if (CurrentPage < 0)
                grdMerukaz.PageIndex = 0;
            else if (CurrentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
                grdMerukaz.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["PagesinList"].ToString());
            else
            {
                if (grdMerukaz.PageIndex - CurrentPage == int.Parse(ViewState["PagesinList"].ToString())) //change page 
                    grdMerukaz.PageIndex--;
                else
                    grdMerukaz.PageIndex = CurrentPage;
            }
        }
       SetDataOnGrid();
    }
   
    private bool CheckDates()
    {
        string Error = "";
      
        try
        {
            if (DateTime.Parse(inpFromDate.Text) > DateTime.Parse(inpToDate.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''מתאריך'' גדול משדה ''עד תאריך'' ";

            if (DateTime.Parse(inpToDate.Text) > DateTime.Today)
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''עד תאריך'' גדול מתאריך נוכחי";
        }
        catch
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "יש להזין תאריכים תקינים לשדות תאריכים";
        }

        if (Error.Trim().Length > 0)
        {
            ViewMessage();
            lblMessage.Text = Error;
            return false;
        }
        return true;
    }
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }

    //not in use
    //protected void inpRequesterType_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    SetRequesterTypeFields();
    //}
    //private void SetRequesterTypeFields()
    //{
    //    if (inpRequesterType.SelectedValue.Equals("1"))
    //    {
    //        inpRequester.Enabled = false;
    //        inpRequesterGroup.Enabled = false;
    //        inpClinic.Enabled = true;
    //    }
    //    else
    //    {
    //        inpRequester.Enabled = true;
    //        inpRequesterGroup.Enabled = true;
    //        inpClinic.Enabled = false;
    //    }
    //}
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void grdMerukaz_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdMerukaz.PageIndex = e.NewPageIndex;
        SetDataOnGrid();
    }
    protected void inpRequesterType1_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (inpRequesterType1.SelectedIndex == 0)
            inpViewComment.SelectedIndex = 2;
        else
            inpViewComment.SelectedIndex = 3;
    }
    protected void inpStatusInner_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (inpStatusInner.SelectedIndex > 0)
        {
            blRequirementsOld objStatus = new blRequirementsOld();
            int CurrentStatus = objStatus.GetStatusByInnerStatus(int.Parse(inpStatusInner.SelectedValue));
            inpStatus.SelectedIndex = -1;
            try
            {
                inpStatus.Items.FindByValue(CurrentStatus.ToString()).Selected = true;
            }
            catch 
            {
                inpStatus.SelectedIndex = 0;
               
            }
        }
    }
    protected void inpStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        inpStatusInner.SelectedIndex = 0;
    }

    protected void inpRequester_SelectedIndexChanged(object sender, EventArgs e)
    {
        int test = inpRequester.SelectedIndex;

    }
}

