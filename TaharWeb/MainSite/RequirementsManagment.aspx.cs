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
using System.Text;
using System.Text.RegularExpressions;
using DALLibrary;



public partial class MainSite_RequirementsManagment : System.Web.UI.Page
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
        ViewState["DateType"] = "1";
        inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();        
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        grdMerukaz.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
        SetSearchParams();

        if (inpMinhelet.SelectedValue != "")   //  mahozot
        {
        if (int.Parse(inpMinhelet.SelectedValue) != 999)
            SetUnitsServiceContext(4);
        else
            SetUnitsServiceContext(5);
        }
        else
            SetUnitsServiceContext(5);

        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        HideGrid();
        //GetData();
        inpRequesterSearch.Attributes.Add("style", "display:none");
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
        dsRequirementForSearch.RequirementForSearchParamsDataTable RequirementsTable = new dsRequirementForSearch.RequirementForSearchParamsDataTable();
        dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsTable.NewRequirementForSearchParamsRow();

        RequirementsForSearchRow.Mosad = int.Parse(inpMosad.SelectedValue);
        RequirementsForSearchRow.Minhelet = inpMinhelet.SelectedValue == "" ? 0 : int.Parse(inpMinhelet.SelectedValue);
        RequirementsForSearchRow.RequesterGroup = short.Parse(inpRequesterGroup.SelectedValue);
        RequirementsForSearchRow.Requester = int.Parse(inpRequester.SelectedValue);

        RequirementsForSearchRow.RequesterType = 1; //short.Parse(inpRequesterType1.SelectedValue);
        RequirementsForSearchRow.RequesterTypeDesc = ""; //inpRequesterType1.SelectedItem.Text;

        RequirementsForSearchRow.TZNumber = inpTZNumber.Text == "" ? 0 : long.Parse(inpTZNumber.Text);
        RequirementsForSearchRow.FirstName = inpFirstName.Text;
        RequirementsForSearchRow.LastName = inpLastName.Text;
        
        RequirementsForSearchRow.Urgency = short.Parse(inpUrgency.SelectedValue);
        RequirementsForSearchRow.FileType = 0;        
        RequirementsForSearchRow.Status = byte.Parse(inpStatus.SelectedValue);
        RequirementsForSearchRow.StatusInner = 0;
        RequirementsForSearchRow.StatusInnerCodes = inpInnerStatus.Text;

        RequirementsForSearchRow.MosadDesc = inpMosad.SelectedItem.Text;
        RequirementsForSearchRow.MinheletDesc = inpMinhelet.SelectedValue == "" ? "" : inpMinhelet.SelectedItem.Text;
        RequirementsForSearchRow.RequesterGroupDesc = inpRequesterGroup.SelectedItem.Text;
        RequirementsForSearchRow.RequesterDesc = inpRequester.SelectedItem.Text;
        RequirementsForSearchRow.UrgencyDesc = inpUrgency.SelectedItem.Text;        
        RequirementsForSearchRow.FileTypeCodes = inpFileType.Text;
        RequirementsForSearchRow.FileTypeDesc = inpFileTypeDesc.Text;
        RequirementsForSearchRow.StatusDesc = inpStatus.SelectedItem.Text;        
        RequirementsForSearchRow.StatusInnerDesc = inpInnerStatusDesc.Text;
        RequirementsForSearchRow.SugDeliveryRecieve = int.Parse(inpSugDeliveryRecieve.SelectedValue);

        if (ViewState["FileTypes"] == null)
            GetFileTypes();
        if(ViewState["InnerStatuses"] == null)
            GetInnerStatuses();


        //switch (byte.Parse(inpSortType.SelectedValue))
        //{
        //    case 1: RequirementsForSearchRow.OrderByText = ViewState["SortOrder"]+",CreateDate";
        //        RequirementsForSearchRow.OrderByTextDesc = inpSortType.SelectedItem.Text;
        //             break;
        //    case 2: RequirementsForSearchRow.OrderByText = ViewState["SortOrder"] + ",FullPaceintname";
        //             RequirementsForSearchRow.OrderByTextDesc = inpSortType.SelectedItem.Text;
        //             break;
        //    case 3: RequirementsForSearchRow.OrderByText = ViewState["SortOrder"] + ",Status";
        //             RequirementsForSearchRow.OrderByTextDesc = inpSortType.SelectedItem.Text;
        //             break;
        //    default:break;
        //}

      
        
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
        RequirementsForSearchRow.RequirementNo = inpRequirementNo.Text;
        RequirementsForSearchRow.SugMirpaaMikumFileGroup = int.Parse(inpSugMirpaaMikumFileGroup.SelectedValue);
        RequirementsForSearchRow.SugMirpaaMikumFileGroupDesc = inpSugMirpaaMikumFileGroup.SelectedItem.Text;
        RequirementsForSearchRow.UpdateUserName = inpUpdateUserName.SelectedValue;
        RequirementsForSearchRow.UpdateUserNameDesc = inpUpdateUserName.SelectedItem == null ? "" : inpUpdateUserName.SelectedItem.Text;
        RequirementsForSearchRow.ReceiptNo = inpReceiptNo.Text;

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
            blRequirements objReuirement = new blRequirements();

            dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = (dsRequirementForSearch.RequirementForSearchParamsRow)Session["RequirementSearchParams"];
            DataTable tblResult = objReuirement.GetRequirementList(RequirementsForSearchRow, int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(Session["isLogicalMosad"].ToString())).Tables[0];
            Session["RequirementSearchResult"] = tblResult;
            //if(!(toExcel))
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

        if (inpViewType.SelectedValue == "1")
        {
            vResult.Sort = ViewState["SortOrder"].ToString();
        }
        else
            if (inpViewType.SelectedValue == "2")
            {
                ((BoundField)grdMerukaz.Columns[0]).DataField = "UnitDesc";
                grdMerukaz.Columns[0].HeaderText = "מרפאה/יחידה";
                ViewState["SortOrder"] = "UnitDesc";
            }
            else
                if (inpViewType.SelectedValue == "3")
                {
                    ((BoundField)grdMerukaz.Columns[0]).DataField = "RequesterName";
                    grdMerukaz.Columns[0].HeaderText = "גורם מבקש";
                    ViewState["SortOrder"] = "RequesterName";
                }
                else
                {
                    ViewState["SortOrder"] = "UnitDesc";
                }



        //if (inpRequesterType1.SelectedValue.Equals("1"))
        //{
        //    if (ViewState["SortOrder"].ToString().Length == 0)
        //    {
        //        ViewState["SortOrder"] = "UnitDesc";
        //    }
        //    if (inpViewType.SelectedValue.Equals("1"))
        //    {
               
        //        ((BoundField)grdResult.Columns[7]).DataField = "RequesterName";
        //        ((BoundField)grdResult.Columns[8]).DataField = "UnitDesc";
        //        grdResult.Columns[7].HeaderText = "גורם מבקש";
        //        grdResult.Columns[8].HeaderText = "מרפאה/יחידה";
        //       // ViewState["SortOrder"] = ViewState["SortOrder"] +AdditionalSort;
        //        vResult.Sort = ViewState["SortOrder"].ToString();
        //    }
        //    else
        //    {
        //        ((BoundField)grdMerukaz.Columns[1]).DataField = "UnitDesc";
        //        grdMerukaz.Columns[1].HeaderText = "מרפאה/יחידה";
        //       //ViewState["SortOrder"] = ViewState["SortOrder"];
               
        //    }
        //}
        //else
        //{
            //if (ViewState["SortOrder"].ToString().Length == 0)
            //{
            //    ViewState["SortOrder"] = "RequesterName";
            //}
        //    if (inpViewType.SelectedValue.Equals("1"))
        //    {
        //        ((BoundField)grdResult.Columns[8]).DataField = "RequesterName";
        //        ((BoundField)grdResult.Columns[7]).DataField = "UnitDesc";
        //        grdResult.Columns[8].HeaderText = "גורם מבקש";
        //        grdResult.Columns[7].HeaderText = "מרפאה/יחידה";
        //      //  ViewState["SortOrder"] = ViewState["SortOrder"] + AdditionalSort;
        //        vResult.Sort = ViewState["SortOrder"].ToString();
        //    }
        //    else
        //    {
        //        ((BoundField)grdMerukaz.Columns[1]).DataField = "RequesterName";
        //        grdMerukaz.Columns[1].HeaderText = "גורם מבקש";
        //    //    ViewState["SortOrder"] = ViewState["SortOrder"];
               
        //    }
        ////}
        
        if (inpViewType.SelectedValue == "1")
        {
            string [] DataKeys;
            switch (int.Parse(inpViewComment.SelectedValue))
            {
                case 1: DataKeys = new string[17] { "RequirementID", "RequestID", "isFather", "RequirementMosad", "Mosad", "KodMinhelet", "ShemMinhelet", "UnitDesc", "UnitCodeClicks", "RequesterName", "GroupDesc", "InnerStatusDesc", "StatusDatetime", "UpdateUserName", "CreateDate", "RequesterCode", "Comments" };
                    break;
                case 2: DataKeys = new string[17] { "RequirementID", "RequestID", "isFather", "RequirementMosad", "Mosad", "KodMinhelet", "ShemMinhelet", "UnitDesc", "UnitCodeClicks", "RequesterName", "GroupDesc", "InnerStatusDesc", "StatusDatetime", "UpdateUserName", "CreateDate", "RequesterCode", "CommentToUnit" };
                    break;
                case 3: DataKeys = new string[17] { "RequirementID", "RequestID", "isFather", "RequirementMosad", "Mosad", "KodMinhelet", "ShemMinhelet", "UnitDesc", "UnitCodeClicks", "RequesterName", "GroupDesc", "InnerStatusDesc", "StatusDatetime", "UpdateUserName", "CreateDate", "RequesterCode", "CommentToRequester" };
                    break;
                default: DataKeys = new string[3] { "RequirementID", "RequestID", "isFather" };
                    break;
            }
        
            grdResult.DataKeyNames=DataKeys;
            ((BoundField)grdResult.Columns[2]).DataField = Session["isLogicalMosad"].Equals("0") ? "MosadName" : "RequirementMosadName";
            ((BoundField)grdResult.Columns[2]).SortExpression = Session["isLogicalMosad"].Equals("0") ? "MosadName" : "RequirementMosadName";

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
        lnkExcel.Visible = grdResult.Rows.Count > 0 || grdMerukaz.Rows.Count > 0;

        if (grdResult.Rows.Count > 0 || grdMerukaz.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            if (inpViewType.SelectedValue.Equals("1"))
            {   
                lblResultMsg.Text = "נמצאו " + vResult.Count + " דרישות ";
                lblResultMsg.Visible = true;
            }
            else
            {
                //int TotalRequirements = 0;
                DataTable dtResult = vResult.ToTable();
                var TotalRequirements = dtResult.AsEnumerable().Sum(x => x.Field<int>("RowQty"));
                                    
                //for (int i = 0; i < vResult.Count; i++)
                //{
                //    TotalRequirements += int.Parse(vResult[i]["RowQty"].ToString());
                //}

                //if (inpViewType.SelectedValue == "2")
                    lblResultMsg.Text = "נמצאו " + vResult.Count + " רשומות (" + TotalRequirements + " דרישות)";
                //else if (inpViewType.SelectedValue == "3")
                //    lblResultMsg.Text = "נמצאו " + vResult.Count + " רשומות (" + TotalRequirements + " גורמים מבקשים)";

                lblResultMsg.Visible = true;
                //lblSearchResult.Text = "נמצאו " + TotalRequirements + " רשומות ";                
                //lblSearchResult.Visible = true;
            }
            //lblSearchResult.Text = "";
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
            lblSearchResult.Visible = true;
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
        }
        foreach (GridViewRow myRow in grdResult.Rows)
        {
            myRow.Attributes.Remove("onmouseover");
            myRow.Attributes.Remove("onmouseout");
            //myRow.Attributes.Add("onmouseover","javascript:ViewComment(this)");
            //myRow.Attributes.Add("onmouseout", "javascript:HideDiv(this)");
            if (grdResult.DataKeyNames.Length > 3) // add tooltip \
            {
                myRow.ToolTip = grdResult.DataKeys[myRow.RowIndex].Values[grdResult.DataKeyNames.Length - 1].ToString();

                switch (int.Parse(inpViewComment.SelectedValue))
                {
                    case 1: myRow.Cells[0].ToolTip = grdResult.DataKeys[myRow.RowIndex].Values["CommentToUnit"].ToString();
                        break;
                    case 2: myRow.Cells[0].ToolTip = grdResult.DataKeys[myRow.RowIndex].Values["CommentToUnit"].ToString();
                        break;
                    case 3: myRow.Cells[0].ToolTip = grdResult.DataKeys[myRow.RowIndex].Values["CommentToRequester"].ToString();
                        break;
                }
                
                myRow.Cells[1].ToolTip = "מינהלת: " + grdResult.DataKeys[myRow.RowIndex].Values["KodMinhelet"].ToString() + " - " +
                                     grdResult.DataKeys[myRow.RowIndex].Values["ShemMinhelet"].ToString();
                myRow.Cells[2].ToolTip = "קוד יחידה קליקס: " + grdResult.DataKeys[myRow.RowIndex].Values["UnitCodeClicks"].ToString();
                myRow.Cells[3].ToolTip = "קבוצת גורם מבקש: " + grdResult.DataKeys[myRow.RowIndex].Values["GroupDesc"].ToString() + Environment.NewLine +
                                         "קוד גורם מבקש: " + grdResult.DataKeys[myRow.RowIndex].Values["RequesterCode"].ToString();
                myRow.Cells[11].ToolTip = "תאריך סטטוס פנימי: " + grdResult.DataKeys[myRow.RowIndex].Values["StatusDatetime"].ToString();
                myRow.Cells[12].ToolTip = "תאריך הקלדה: " + grdResult.DataKeys[myRow.RowIndex].Values["CreateDate"].ToString();                
            }

           HyperLink lnkTmp = (HyperLink)myRow.FindControl("lnkRequirement");
            if (grdResult.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1"))
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementFatherMainForm.aspx?RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                lnkTmp.ToolTip = "דרישה מרוכזת";
                //lnkTmp.ForeColor = System.Drawing.Color.White;
                myRow.Cells[0].BackColor = System.Drawing.Color.LightSkyBlue;
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה מרוכזת', this.href,600,990)";
            }
            else
            {
                lnkTmp.NavigateUrl = "../MainSite/RequirementMainForm.aspx?RequirementID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString();
                lnkTmp.Attributes["onclick"] = "return GB_showCenter('פרטי דרישה', this.href,600,990)";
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
        int ToPage = PageSize + PageSize * ((grdTemp.PageIndex) / PageSize);
        if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (grdTemp.PageIndex > 0)
            ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>";
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "<<" + "</a>";
        if (grdTemp.PageIndex > 0)
        {
            if (grdTemp.PageIndex % PageSize == 0 && grdTemp.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdTemp.PageIndex - 1) + ");\">" + "קודם" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "קודם" + "</a>";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (grdTemp.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
        }

        if (grdTemp.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (grdTemp.PageIndex % PageSize == 0 && grdTemp.PageIndex > FromPage)
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdResult.PageIndex + 1) + ");\">" + "הבא" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + "הבא" + "</a>";

        if (grdTemp.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>";
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + " >> " + "</a>";



        //set text for paging 
        int CurrentPage = grdTemp.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }
    private void ClearFields()
    {
        blRequirements objRequirement = new blRequirements();
        DataSet dsDPTables = objRequirement.GetRequirementSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 0);
        ViewState["UpdateUsers"] = dsDPTables.Tables[9];
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);


        int MonthQty = Session["SearchbyMonthPeriod"] != null ? int.Parse(Session["SearchbyMonthPeriod"].ToString()) : 6;


        if (Session["RequirementSearchParams"] == null)
        {
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequirementManage", false, true, null);
            inpFromDate.Text = DateTime.Today.AddMonths(-MonthQty).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
            
            inpStatus.SelectedIndex = -1;
            //inpStatus.Items.FindByValue("1").Selected = true;
            //inpStatusInner.SelectedIndex = 0;         
            inpRequester.SelectedIndex = 0;
            //inpRequesterType1.SelectedIndex = 0;

          //  inpUrgency.SelectedIndex = 0;
            inpDateType.SelectedIndex = 0;
            //inpSortType.SelectedIndex = 0;
            inpViewType.SelectedIndex = 0;
            inpViewComment.SelectedIndex = 2;
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["RequirementSearchParams"];
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequirementManage", true, true, tmpRow);

            inpMosad.SelectedValue = ViewState["GeneralMosad"].ToString();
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

        inpInnerStatusSelected.Text = "";
        ViewState["FileTypes"] = null;
        ViewState["InnerStatuses"] = null;
        if (inpMinhelet.SelectedValue != "")
        {
        if (int.Parse(inpMinhelet.SelectedValue) != 999)
            SetUnitsServiceContext(4);
        else
            SetUnitsServiceContext(5);        
        }
        else
            SetUnitsServiceContext(5);
    //    SetRequesterTypeFields();

        
    }

    private void HideGrid()
    {
        grdResult.Visible = false;
        lnkPrint.Visible = false;
        lnkExcel.Visible = false;
        lblSearchResult.Visible = false;
        trNoRowsMesage.Visible = false;
        lblResultMsg.Visible = false;
        tblPaging.Visible = false;
    }
      
    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["RequirementSearchParams"] = null;
        ClearFields();
        SetSearchParams();
        HideGrid();
        //GetData();        
        //BuildRequestedFilesList();
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        if (ValidateField())
        {
            grdResult.PageIndex = 0;
            SetSearchParams();
            GetData();            
            //UpdateRequestedFileTypes();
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

            if (int.Parse(inpDateType.SelectedValue) !=2 && DateTime.Parse(inpToDate.Text) > DateTime.Today)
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
        inpRequesterSearch.Text = "";
        string CurrentMosad = inpMosad.SelectedValue;
        string CurrentMinhelet = inpMinhelet.SelectedValue;
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        //blRequests objRequest = new blRequests();
        //DataSet dsDPTables = objRequest.GetRequestSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue));
        blRequirements objRequirement = new blRequirements();
        DataSet dsDPTables = objRequirement.GetRequirementSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue));        
        
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpMosad.SelectedIndex = -1;
        if (CurrentMosad.Trim().Length > 0)
            inpMosad.Items.FindByValue(CurrentMosad).Selected = true;
        inpMinhelet.SelectedIndex = -1;
        if(CurrentMinhelet.Trim().Length > 0)
            inpMinhelet.Items.FindByValue(CurrentMinhelet).Selected = true;
        inpRequesterGroup.SelectedIndex = -1;
        if (CurrentGroup.Trim().Length > 0)
            inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;

        if ((CurrentGroup == "2" || CurrentGroup == "5" || CurrentGroup == "9") && Session["isLogicalMosad"].ToString().Equals("1"))
        {
            inpRequester.ClearSelection();
            inpRequester.Visible = false;
            inpRequesterSearch.Attributes["style"] = "display:inline";            
            inpRequesterSearchAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString() + ":" + Session["isLogicalMosad"] + ":" + CurrentGroup;
        }
        else
        {
            inpRequester.Visible = true;
            inpRequesterSearch.Attributes["style"] = "display:none";
        }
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

            if (int.Parse(inpDateType.SelectedValue) != 2 && DateTime.Parse(inpToDate.Text) > DateTime.Today)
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
    //protected void inpRequesterType1_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (inpRequesterType1.SelectedIndex == 0)
    //        inpViewComment.SelectedIndex = 2;
    //    else
    //        inpViewComment.SelectedIndex = 3;
    //}
    //protected void inpStatusInner_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (inpStatusInner.SelectedIndex > 0)
    //    {
    //        blRequirements objStatus = new blRequirements();
    //        int CurrentStatus = objStatus.GetStatusByInnerStatus(int.Parse(inpStatusInner.SelectedValue));
    //        inpStatus.SelectedIndex = -1;
    //        try
    //        {
    //            inpStatus.Items.FindByValue(CurrentStatus.ToString()).Selected = true;
    //        }
    //        catch 
    //        {
    //            inpStatus.SelectedIndex = 0;
               
    //        }
    //    }
    //}
    protected void inpStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        //inpStatusInner.SelectedIndex = 0;
    }

    protected void inpRequester_SelectedIndexChanged(object sender, EventArgs e)
    {
        int test = inpRequester.SelectedIndex;

    }
    protected void inpFileType_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void inpSugMirpaaMikumFileGroup_SelectedIndexChanged(object sender, EventArgs e)
    {
        string value = inpSugMirpaaMikumFileGroup.SelectedValue;
    }
    protected void inpUpdateUserName_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void inpClinic_TextChanged(object sender, EventArgs e)
    {
        TextBox txtUnitCode = (TextBox)sender;                
        string unitCode = txtUnitCode.Text.Split(':')[0].ToString();
        if (Utils.IsNumeric(unitCode.Trim()))
            inpSugMirpaaMikumFileGroup.SelectedValue = "-1";
        //SetSugMirpaaMikumFileGroup(unitCode.Trim());
        else
            if (!(unitCode.Trim().Equals("")))
            {
                lblMessage.Text = lblMessage.Text.Trim().Length > 0 ? "<br/>" : "";
                lblMessage.Text += "קוד יחידה לא תקין";
                ViewMessage();
            }
    }

    private void SetSugMirpaaMikumFileGroup(string unitCode)
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["units"] == null)
            objCasheManage.GetUnits();
        DataView vClinics = new DataView((DataTable)HttpContext.Current.Cache["units"]);
        if (unitCode != null && unitCode != "")
            vClinics.RowFilter = "UnitCode=" + unitCode;

        if (vClinics.Count > 0)
        {
            if (int.Parse(Session["MosadType"].ToString()) == 1)
            {
                inpSugMirpaaMikumFileGroup.SelectedValue = vClinics[0]["SugMirpaaMikumFileGroup"].ToString();
                ViewState["SugMirpaaMikumFileGroup"] = short.Parse(inpSugMirpaaMikumFileGroup.SelectedValue);                
            }
            else
            {
                inpSugMirpaaMikumFileGroup.SelectedValue = "-1";
            }
        }
    }
    protected void inpMosad_SelectedIndexChanged(object sender, EventArgs e)
    {
        blSysTablesRequirements obj = new blSysTablesRequirements();
        DataTable tblMinhalot = new DataTable();
        tblMinhalot = obj.GetMinhalotPerMosad(int.Parse(inpMosad.SelectedValue)).Tables[0];
        inpMinhelet.DataValueField = "KodMinhelet";
        inpMinhelet.DataTextField = "ShemMinhelet";
        inpMinhelet.DataSource = tblMinhalot;        
        inpMinhelet.DataBind();

        if (int.Parse(inpMinhelet.SelectedValue) != 999)
            SetUnitsServiceContext(4);
        else
            SetUnitsServiceContext(5);
        
        DataTable tblUpdateUsers = new DataTable();
        tblUpdateUsers = obj.GetUpdateUsersPerMosad(Session["isLogicalMosad"].Equals("0") ? 0 : int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpMosad.SelectedValue)).Tables[0];
        inpUpdateUserName.DataValueField = "UpdateUser";
        inpUpdateUserName.DataTextField = "UpdateUserName";
        inpUpdateUserName.DataSource = tblUpdateUsers;
        inpUpdateUserName.DataBind();
    }

    private void GetFileTypes()
    {
        blSysTablesRequirements obj = new blSysTablesRequirements();

        ViewState["FileTypes"] = obj.GetFileTypes().Tables[0];

        grdFileTypes.DataSource = (DataTable)ViewState["FileTypes"];
        grdFileTypes.DataBind();
        foreach (GridViewRow myRow in grdFileTypes.Rows)
        {
            //CheckBox chkTemp = (CheckBox)myRow.FindControl("chkExist");
            //chkTemp.Checked = int.Parse(grdFileTypes.DataKeys[myRow.RowIndex].Values[2].ToString()) == 1;
            //if (int.Parse(grdFileTypes.DataKeys[myRow.RowIndex].Values[2].ToString()) == 0)
            // myRow.Cells[0].Text = "<span class=mapgrandfather>V</span>";
        }
    }    

    //private void GetFileTypes()
    //{
    //    blSysTablesRequirements obj = new blSysTablesRequirements();
    //    //dsRequirementInnerStatuses.InnerStatusesDataTable tblInnerStatuses = new dsRequirementInnerStatuses.InnerStatusesDataTable();        
    //    //tblInnerStatuses = (dsRequirementInnerStatuses.InnerStatusesDataTable)obj.GetInnerStatuses().Tables[0];
    //    DataTable tblFileTypes = new DataTable();
    //    tblFileTypes = obj.GetFileTypes().Tables[0];
    //    ViewState["FileTypes"] = tblFileTypes;
    //    BuildRequestedFilesList();
    //    //BindFileTypeGrid();
    //}

    private void BindFileTypeGrid()
    {
        DataView vFileTypes = new DataView((DataTable)ViewState["FileTypes"]);
        vFileTypes.Sort = "IsChecked desc,FileTypeDesc asc";

        grdFileTypes.DataSource = vFileTypes;
        grdFileTypes.DataBind();
        foreach (GridViewRow myRow in grdFileTypes.Rows)
        {
            CheckBox tmpCheckBoxExist = (CheckBox)myRow.FindControl("chkFileTypeExist");            
            tmpCheckBoxExist.Checked = grdFileTypes.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");                                   
        }
    }

    //private void BuildRequestedFilesList()
    //{
    //    blRequirements objblRequirements = new blRequirements();
    //    DataTable tblFileTypes = (DataTable)ViewState["FileTypes"];

    //    //DataView vFileTypes = new DataView((DataTable)ViewState["FileTypes"]);
    //    //vFileTypes.Sort = "IsChecked desc,FileTypeDesc asc";

    //    chkRequestedFileType.Items.Clear();
    //    int CheckedFiles = 0;
    //    string FileName = "";

    //    foreach (DataRow myRow in tblFileTypes.Rows)
    //    {
    //        ListItem tmpItem = new ListItem(myRow["FileTypeDesc"].ToString(), myRow["FileType"].ToString());
    //        if (myRow["isChecked"].ToString().Equals("1"))
    //        {
    //            tmpItem.Selected = true;
    //            FileName = myRow["FileTypeDesc"].ToString();
    //            CheckedFiles++;
    //        }
    //        chkRequestedFileType.Items.Add(tmpItem);
    //    }
    //    if (CheckedFiles > 0)
    //    {
    //        inpRequestedFileTypeText.Text = CheckedFiles == 1 ? FileName : "נבחרו " + CheckedFiles + " מסמכים";
    //    }
    //    else
    //        inpRequestedFileTypeText.Text = "לא נבחרו מסמכים";
    //}
    //public void UpdateRequestedFileTypes()
    //{
    //    string FileList = "";
    //    string FileDescList = "";
    //    DataTable tblFileTypes = (DataTable)ViewState["FileTypes"];

    //    for (int i = 0; i < chkRequestedFileType.Items.Count; i++)
    //    {
    //        DataRow myRow = tblFileTypes.Rows[i];

    //        if (myRow != null)
    //        {
    //            if (chkRequestedFileType.Items[i].Selected)
    //            {
    //                FileList += FileList.Length > 0 ? "," + chkRequestedFileType.Items[i].Value : chkRequestedFileType.Items[i].Value;
    //                FileDescList += FileDescList.Length > 0 ? ",'" + chkRequestedFileType.Items[i].Text + "'" : "'" + chkRequestedFileType.Items[i].Text + "'";
    //                tblFileTypes.Rows[i]["IsChecked"] = "1";
    //            }
    //            else
    //            {
    //                tblFileTypes.Rows[i]["IsChecked"] = "0";
    //            }
    //        }
    //    }
    //    //foreach (ListItem item in chkRequestedFileType.Items)
    //    //{
           
    //    //}

    //    ViewState["FileTypes"] = tblFileTypes;

    //    //if (FileList.Length > 0)
    //    //{            
    //    //    blRequirements objRequirements = new blRequirements();
    //    //    objRequirements.UpdateRequestedFileTypes(long.Parse(ViewState["RequirementSonID"].ToString()), FileList);
    //    //}
    //    BuildRequestedFilesList();
    //}

    private void GetInnerStatuses()
    {        
        blSysTablesRequirements obj = new blSysTablesRequirements();
        //dsRequirementInnerStatuses.InnerStatusesDataTable tblInnerStatuses = new dsRequirementInnerStatuses.InnerStatusesDataTable();        
        //tblInnerStatuses = (dsRequirementInnerStatuses.InnerStatusesDataTable)obj.GetInnerStatuses().Tables[0];
        DataTable tblInnerStatuses = new DataTable();
        tblInnerStatuses = obj.GetInnerStatuses().Tables[0];
        ViewState["InnerStatuses"] = tblInnerStatuses;
        BindInnerStatusGrid();
    }

    private void BindInnerStatusGrid()
    {
        DataView vInnerStatuses = new DataView((DataTable)ViewState["InnerStatuses"]);
        vInnerStatuses.Sort = "IsChecked desc,InnerStatusDesc asc";

        grdInnerStatuses.DataSource = vInnerStatuses;
        grdInnerStatuses.DataBind();
        foreach (GridViewRow myRow in grdInnerStatuses.Rows)
        {
            CheckBox tmpCheckBoxExist = (CheckBox)myRow.FindControl("chkInnerStatusExist");
            //CheckBox tmpCheckBoxYes = (CheckBox)myRow.FindControl("chkInnerStatusYes");
            //CheckBox tmpCheckBoxNo = (CheckBox)myRow.FindControl("chkInnerStatusNo");

            tmpCheckBoxExist.Checked = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");
            //tmpCheckBoxYes.Enabled = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");
            //tmpCheckBoxNo.Enabled = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[2].ToString().Equals("1");
            //tmpCheckBoxYes.Checked = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[3].ToString().Equals("1");
            //tmpCheckBoxNo.Checked = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[4].ToString().Equals("1");                        
        }
    }
    //protected void chkInnerStatusExist_CheckedChanged(object sender, EventArgs e)
    //{
    //    dsRequirementInnerStatuses.InnerStatusesDataTable tblInnerStatuses = new dsRequirementInnerStatuses.InnerStatusesDataTable();
    //    tblInnerStatuses = (dsRequirementInnerStatuses.InnerStatusesDataTable)ViewState["InnerStatuses"] ;               
    //    DataTable tblInnerStatuses = new DataTable();
    //    tblInnerStatuses = (DataTable)ViewState["InnerStatuses"];

    //    CheckBox tmpCheckBox = (CheckBox)sender;
    //    GridViewRow gvr = (GridViewRow)tmpCheckBox.Parent.Parent;
        
    //    int rowIndex = gvr.RowIndex;
    //    ViewState["gvRowIndex"] = rowIndex;

    //    short InnerStatusCode = short.Parse(grdInnerStatuses.DataKeys[gvr.RowIndex].Values[0].ToString());
    //    DataRow[] InnerStatusRow = tblInnerStatuses.Select("InnerStatusCode=" + InnerStatusCode);
    //    CheckBox tmpCheckBoxYes = (CheckBox)gvr.FindControl("chkInnerStatusYes");
    //    CheckBox tmpCheckBoxNo = (CheckBox)gvr.FindControl("chkInnerStatusNo");

    //    if (tmpCheckBox.Checked)
    //    {
    //        InnerStatusRow[0]["IsChecked"] = 1;
    //        //tmpCheckBoxYes.Enabled = true;
    //        //tmpCheckBoxNo.Enabled = true;
    //    }
    //    else
    //    {
    //        InnerStatusRow[0]["IsYes"] = 0;
    //        InnerStatusRow[0]["IsNo"] = 0;

    //        //tmpCheckBoxYes.Checked = false;
    //        //tmpCheckBoxNo.Checked = false;
    //        //tmpCheckBoxYes.Enabled = false;
    //        //tmpCheckBoxNo.Enabled = false;
    //    }

    //    ViewState["InnerStatuses"] = tblInnerStatuses;
    //    BindInnerStatusGrid();
                
    //    mpeRequirementInnerStatuses.Show();
    //}

    //protected void chkInnerStatusYes_CheckedChanged(object sender, EventArgs e)
    //{
    //    dsRequirementInnerStatuses.InnerStatusesDataTable tblInnerStatuses = new dsRequirementInnerStatuses.InnerStatusesDataTable();
    //    tblInnerStatuses = (dsRequirementInnerStatuses.InnerStatusesDataTable)ViewState["InnerStatuses"];               

    //    CheckBox tmpCheckBox = (CheckBox)sender;
    //    GridViewRow gvr = (GridViewRow)tmpCheckBox.Parent.Parent;
    //    int rowIndex = gvr.RowIndex;
    //    ViewState["gvRowIndex"] = rowIndex;

    //    short InnerStatusCode = short.Parse(grdInnerStatuses.DataKeys[gvr.RowIndex].Values[0].ToString());
    //    DataRow[] InnerStatusRow = tblInnerStatuses.Select("InnerStatusCode=" + InnerStatusCode);
        
    //    CheckBox tmpCheckBoxNo = (CheckBox)gvr.FindControl("chkInnerStatusNo");

    //    if (tmpCheckBox.Checked)
    //    {
    //        InnerStatusRow[0]["IsNo"] = 0;
    //        //tmpCheckBoxNo.Checked = false;
    //    }

    //    ViewState["InnerStatuses"] = tblInnerStatuses;
    //    BindInnerStatusGrid();
    //    mpeRequirementInnerStatuses.Show();
    //}

    
    //protected void chkInnerStatusNo_CheckedChanged(object sender, EventArgs e)
    //{
    //    dsRequirementInnerStatuses.InnerStatusesDataTable tblInnerStatuses = new dsRequirementInnerStatuses.InnerStatusesDataTable();
    //    tblInnerStatuses = (dsRequirementInnerStatuses.InnerStatusesDataTable)ViewState["InnerStatuses"];               

    //    CheckBox tmpCheckBox = (CheckBox)sender;
    //    GridViewRow gvr = (GridViewRow)tmpCheckBox.Parent.Parent;
    //    int rowIndex = gvr.RowIndex;
    //    ViewState["gvRowIndex"] = rowIndex;

    //    short InnerStatusCode = short.Parse(grdInnerStatuses.DataKeys[gvr.RowIndex].Values[0].ToString());
    //    DataRow[] InnerStatusRow = tblInnerStatuses.Select("InnerStatusCode=" + InnerStatusCode);

    //    CheckBox tmpCheckBoxYes = (CheckBox)gvr.FindControl("chkInnerStatusYes");

    //    if (tmpCheckBox.Checked)
    //    {
    //        InnerStatusRow[0]["IsNo"] = 0;
    //        //tmpCheckBoxYes.Checked = false;
    //    }

    //    ViewState["InnerStatuses"] = tblInnerStatuses;
    //    BindInnerStatusGrid();
    //    mpeRequirementInnerStatuses.Show();
    //}


    private void SetUnitsServiceContext(int FilterCode)
    {
        string RealMosad = "";
        switch (FilterCode)
        {
            case 1: inpClinicAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString();  // for mosad
                break;
            case 2: inpClinicAutoCompleteExtender.ContextKey = "0";  // for all mosadot 
                break;
            case 3: inpClinicAutoCompleteExtender.ContextKey = "-1";  // for  taasukatit 
                break;
            case 4: RealMosad = inpMosad.SelectedIndex == 0 ? ViewState["GeneralMosad"].ToString() : inpMosad.SelectedValue;
                inpClinicAutoCompleteExtender.ContextKey = "-2:" + RealMosad + ":" + inpMinhelet.SelectedValue; // for  Minhelet
                break;
            case 5: RealMosad = inpMosad.SelectedIndex == 0 ? ViewState["GeneralMosad"].ToString() : inpMosad.SelectedValue;
                inpClinicAutoCompleteExtender.ContextKey = "-3:" + RealMosad + ":" + inpMinhelet.SelectedValue; // for  Minhelet sapakim hitzonim
                break;
            default:
                break;
        }

    }
    protected void inpMinhelet_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(int.Parse(inpMinhelet.SelectedValue) != 999)
            SetUnitsServiceContext(4);
        else
            SetUnitsServiceContext(5);
    }

    protected void lnkRequirementFileTypes_Click(object sender, EventArgs e)
    {
        mpeRequirementFileTypes.Show();
    }

    //protected void btnFileTypesOK_Click(object sender, EventArgs e)
    //{
    //    string FileTypeCode = "";

    //    inpFileType.Text = "";

    //    foreach (GridViewRow myRow in grdFileTypes.Rows)
    //    {

    //        CheckBox tmpCheckBoxExist = (CheckBox)myRow.FindControl("chkFileTypeExist");
    //        FileTypeCode = grdFileTypes.DataKeys[myRow.RowIndex].Values[0].ToString();

    //        if (tmpCheckBoxExist.Checked)
    //            inpFileType.Text += FileTypeCode.Trim() + ",";
    //    }


    //    if (inpFileType.Text.Length > 0)
    //        inpFileType.Text = inpFileType.Text.Substring(0, inpFileType.Text.Length - 1);

    //    mpeRequirementFileTypes.Hide();
    //}

    protected void btnFileTypesOK_Click(object sender, EventArgs e)
    {
        string FileTypeCode = "";
        string FileTypeDesc = "";
        string FileTypeCodes = "";
        string FileTypesDesc = "";
        int FileTypesChecked = 0;
        //string InnerStatusExists = "";
        //string InnerStatusNotExists = "";
        inpFileType.Text = "";

        DataTable tblFileTypes = new DataTable();
        tblFileTypes = (DataTable)ViewState["FileTypes"];

        foreach (GridViewRow myRow in grdFileTypes.Rows)
        {
            CheckBox tmpCheckBoxExist = (CheckBox)myRow.FindControl("chkFileTypeExist");
            
            FileTypeCode = grdFileTypes.DataKeys[myRow.RowIndex].Values[0].ToString();
            FileTypeDesc = grdFileTypes.DataKeys[myRow.RowIndex].Values[1].ToString();
            DataRow[] tmpRow = tblFileTypes.Select("FileType=" + FileTypeCode + "");

            if (tmpCheckBoxExist.Checked)
            {
                tmpRow[0]["IsChecked"] = 1;
                FileTypeCodes += FileTypeCode.Trim() + ",";
                FileTypesDesc += FileTypeDesc.Trim() + ",";
                FileTypesChecked++;
            }
            else
            {
                tmpRow[0]["IsChecked"] = 0;
            }
        }

        if (FileTypeCodes.Length > 0)
        {
            inpFileType.Text = FileTypeCodes.Substring(0, FileTypeCodes.Length - 1);
            inpFileTypeDesc.Text = FileTypesDesc.Substring(0, FileTypesDesc.Length - 1);
            inpFileTypeSelected.Text = "נבחרו " + FileTypesChecked.ToString(); // +" סוגי תיקים";
            inpFileTypeSelected.Visible = true;
        }
        else
            inpFileTypeSelected.Visible = false;

        ViewState["FileTypes"] = tblFileTypes;
        BindFileTypeGrid();
        //mpeRequirementFileTypes.Hide();
    }

    protected void lnkRequirementInnerStatuses_Click(object sender, EventArgs e)
    {
        mpeRequirementInnerStatuses.Show();
    }

    protected void btnInnerStatusesOK_Click(object sender, EventArgs e)
    {
        string InnerStatusCode = "";
        string InnerStatusDesc = "";
        string InnerStatusesCodes = "";
        string InnerStatusesDesc = "";
        int InnerStatusesChecked = 0;
        //string InnerStatusExists = "";
        //string InnerStatusNotExists = "";
        inpInnerStatus.Text = "";

        DataTable tblInnerStatuses = new DataTable();
        tblInnerStatuses = (DataTable)ViewState["InnerStatuses"];        

        foreach (GridViewRow myRow in grdInnerStatuses.Rows)
        {            
            CheckBox tmpCheckBoxExist = (CheckBox)myRow.FindControl("chkInnerStatusExist");
            //CheckBox tmpCheckBoxYes = (CheckBox)myRow.FindControl("chkInnerStatusYes");
            //CheckBox tmpCheckBoxNo = (CheckBox)myRow.FindControl("chkInnerStatusNo");
            
            InnerStatusCode = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[0].ToString();
            InnerStatusDesc = grdInnerStatuses.DataKeys[myRow.RowIndex].Values[1].ToString();

            DataRow[] tmpRow = tblInnerStatuses.Select("InnerStatusCode=" + InnerStatusCode);

            if (tmpCheckBoxExist.Checked)
            {                
                tmpRow[0]["IsChecked"] = 1;
                InnerStatusesCodes += InnerStatusCode.Trim() + ",";
                InnerStatusesDesc += InnerStatusDesc.Trim() + ",";
                InnerStatusesChecked++;
            }
            else
            {
                tmpRow[0]["IsChecked"] = 0;
                //if (tmpCheckBoxYes.Checked)
                //    InnerStatusExists += InnerStatusCode.Trim() + ",";
                //else
                //    if (tmpCheckBoxNo.Checked)
                //        InnerStatusNotExists += InnerStatusCode.Trim() + ",";
                //    else
                //    {
                //        tmpCheckBoxExist.Checked = false;
                //        tmpCheckBoxYes.Enabled = false;
                //        tmpCheckBoxNo.Enabled = false;
                //    }
            }
        }

        if (InnerStatusesCodes.Length > 0)
        {
            inpInnerStatus.Text = InnerStatusesCodes.Substring(0, InnerStatusesCodes.Length-1);
            inpInnerStatusDesc.Text = InnerStatusesDesc.Substring(0, InnerStatusesDesc.Length - 1);
            inpInnerStatusSelected.Text = "נבחרו " + InnerStatusesChecked.ToString().Trim(); // +" סטטוסים";
            inpInnerStatusSelected.Visible = true;
        }
        else
            inpInnerStatusSelected.Visible = false;
        //if(InnerStatusExists.Length > 0)
        //    inpInnerStatus.Text = InnerStatusExists.Substring(0, InnerStatusExists.Length - 1);
        //if (InnerStatusNotExists.Length > 0)
        //{
        //    inpInnerStatus.Text += "~";
        //    inpInnerStatus.Text += InnerStatusNotExists.Substring(0, InnerStatusNotExists.Length - 1);
        //}

        ViewState["InnerStatuses"] = tblInnerStatuses;
        BindInnerStatusGrid();
        mpeRequirementInnerStatuses.Hide();
    }
    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none";
        if (inpTZNumber.Text != "")
        {
            if (Utils.isLong(inpTZNumber.Text))
            {
                blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
                DataTable tblPatient = objblSysTablesGeneral.GetPatientProperties(long.Parse(inpTZNumber.Text)).Tables[0];
                if (tblPatient.Rows.Count > 0)
                {
                    inpFirstName.Text = tblPatient.Rows[0]["FirstName"].ToString();
                    inpLastName.Text = tblPatient.Rows[0]["LastName"].ToString();
                    inpTZNumber.Text = tblPatient.Rows[0]["TZNumber"].ToString();
                }
                else
                {
                    inpTZNumber.Text = "";
                    inpFirstName.Text = "";
                    inpLastName.Text = "";
                    ViewMessage();
                    lblMessage.Text = "ת.ז. לא נכונה ";
                }
            }
            else
            {
                inpFirstName.Text = "";
                inpLastName.Text = "";
                ViewMessage();
                lblMessage.Text = "ת.ז. שגויה.אנא הזן מספר תקין";
            }
            inpTZNumber.Focus();          
        }
        else
        {
            inpFirstName.Text = "";
            inpLastName.Text = "";
        }       
    }
    protected void inpDateType_SelectedIndexChanged(object sender, EventArgs e)
    {        
        if(int.Parse(ViewState["DateType"].ToString()) == 2)
        {
            inpFromDate.Text = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");        
        }
        ViewState["DateType"] = inpDateType.SelectedValue;
    }

    protected void btnCheckUnit_Click(object sender, EventArgs e)
    {
        CheckUnitString();
    }

    private void CheckUnitString()
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

        TextBox txtUnitCode = inpClinic;

        if (Utils.IsNumeric(txtUnitCode.Text.Split(':')[0].Trim()))
        {
            string unitCode = txtUnitCode.Text.Split(':')[0].ToString();
            inpSugMirpaaMikumFileGroup.SelectedValue = "-1";
            //SetSugMirpaaMikumFileGroup(unitCode);
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblClinic.Text + "'' לא תקין";
        }

        if (Error.Trim().Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = Error;
            inpClinic.Text = "";
            inpClinic.Focus();
        }

    }
    private string CheckUnitStringOnSave()
    {
        string Error = "";

        if (Utils.IsNumeric(inpClinic.Text.Split(':')[0].Trim()))
        {
            Error = "";
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblClinic.Text + "'' לא תקין";
        }

        return Error;

    }

    // Requester Search TextBox
    protected void inpRequesterSearch_TextChanged(object sender, EventArgs e)
    {
        CheckRequesterString();
    }
    protected void btnCheckRequester_Click(object sender, EventArgs e)
    {
        CheckRequesterString();
    }
    private void CheckRequesterString()
    {
        string Error = "";
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none";

        TextBox txtRequesterSearch = inpRequesterSearch;

        if (Utils.IsNumeric(txtRequesterSearch.Text.Split(':')[0].Trim()))
        {
            string requesterCode = txtRequesterSearch.Text.Split(':')[0].ToString();
            blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
            inpRequester.ClearSelection();
            DataTable tblSelectedRequester = objblSysTablesGeneral.GetRequesterByCode(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(requesterCode)).Tables[0];
            inpRequester.DataSource = tblSelectedRequester;
            inpRequester.DataBind();

            string requesterRowId = tblSelectedRequester.Rows[0]["RequesterRowID"].ToString();

            inpRequester.Items.FindByValue(requesterRowId.Trim()).Selected = true;

        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequester.Text + "'' לא תקין";
        }

        if (Error.Trim().Length > 0)
        {
            inpRequester.ClearSelection();
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline";
            lblMessage.Text = Error;
            inpRequesterSearch.Text = "";
            inpRequesterSearch.Focus();
        }

    }
    private string CheckRequesterStringOnSave()
    {
        string Error = "";

        if (Utils.IsNumeric(inpRequesterSearch.Text.Split(':')[0].Trim()))
        {
            Error = "";
        }
        else
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "שדה ''" + lblRequester.Text + "'' לא תקין";
        }

        return Error;

    }

    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            int rowIndex = e.Row.RowIndex;
            Label lblPaymentDesc = (Label)e.Row.FindControl("lblPaymentDesc");
            if (lblPaymentDesc.Text.Trim().Length == 0)
                lblPaymentDesc.Text = "רגיל";
        }
    }

    protected void btnExcelExport_Click(object sender, EventArgs e)
    {
        SetSearchParams();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);
    }
}

