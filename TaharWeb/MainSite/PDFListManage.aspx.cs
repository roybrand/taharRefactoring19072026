using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using BLLibrary;
using System.Configuration;
using System.Data;

public partial class MainSite_PDFListManage : System.Web.UI.Page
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 18, 0, blSecurity.objQueryParams);
    }
    private void FormInit()
    {
        WriteToLog();

        ViewState["SortOrder"] = "RequestID desc";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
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
        SetDataOnGrid();
    }
  
    private void GetData()
    {
        blPDFFiles objblPDFFiles = new blPDFFiles();
        byte isHistory = chkishistory.Checked ? (byte)1 : (byte)0;
        int RequesterGroup=0;
        int RequesterRowID=0;
        byte RowStatus=0;
        long TZNumber=0;
        RequesterGroup = int.Parse(inpRequesterGroup.SelectedValue);
        if (isHistory==1)
        {
            RequesterRowID= int.Parse(inpRequester.SelectedValue);
            RowStatus=byte.Parse(inpRowStatus.SelectedValue);
        }

        if(inpTZNumber.Text.Trim().Length>0)
        {
            long.TryParse(inpTZNumber.Text, out TZNumber);
            if (TZNumber == 0)
                inpTZNumber.Text = "";
        }
        DataSet dsResult = objblPDFFiles.GetPDFList(int.Parse(ViewState["GeneralMosad"].ToString()), RequesterGroup, RequesterRowID, TZNumber, RowStatus, isHistory);
        Session["PDFtManageResult"] = dsResult.Tables[0];
        ViewState["StatusList"] = dsResult.Tables[1];
        SetDataOnGrid();


    }
    private void SetDataOnGrid()
    {
        ltrPages.Text = "";
        DataView vResult = new DataView((DataTable)Session["PDFtManageResult"]);
        DataTable tblStatuses = (DataTable)ViewState["StatusList"];
        //vResult.RowFilter = "PDFStatus=0";
        vResult.Sort = ViewState["SortOrder"].ToString();
        if (chkishistory.Checked)
        {
            grdResult.Columns[0].Visible = true;
            grdResult.Columns[1].Visible = true;
            grdResult.Columns[2].Visible = false;
            grdResult.Columns[3].Visible = false;
        }
        else
        {
            grdResult.Columns[0].Visible = false;
            grdResult.Columns[1].Visible = false;
            grdResult.Columns[2].Visible = true;
            grdResult.Columns[3].Visible = true;
        }

        grdResult.DataSource = vResult;
        grdResult.DataBind();
       // string PDfServerpath = ConfigurationManager.AppSettings["PDFServer"];
        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " קבצים ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
            int RequesterGroup = 0;
            int.TryParse(inpRequesterGroup.SelectedValue, out RequesterGroup);
            foreach (GridViewRow myRow in grdResult.Rows)
            {
                string RequirementID = grdResult.DataKeys[myRow.RowIndex].Values["RequirementID"].ToString();
                HyperLink tmpBtn = (HyperLink)myRow.FindControl("lnkRequirement");
                if (grdResult.DataKeys[myRow.RowIndex].Values[4].ToString().Equals("0") ) //(RequesterGroup!=3 && RequesterGroup != 1) removed after talking with boaz 22/02/2024
                {
                    tmpBtn.Enabled = false;
                    tmpBtn.Text = grdResult.DataKeys[myRow.RowIndex].Values[4].ToString().Equals("0")?"אין": tmpBtn.Text;
                }
                else
                {
                    tmpBtn.NavigateUrl = "../MainSite/PDFRequirementsList.aspx?RowID=" + grdResult.DataKeys[myRow.RowIndex].Values[0].ToString() + "&TZNumber=" + grdResult.DataKeys[myRow.RowIndex].Values[1].ToString()+ "&RequestGroup=" + grdResult.DataKeys[myRow.RowIndex].Values["RequesterGroup"].ToString() + "&RequirementID=" +RequirementID ;
                    tmpBtn.Attributes["onclick"] = "return GB_showCenter('רשימת דרישות לת.ז: " + grdResult.DataKeys[myRow.RowIndex].Values[1].ToString() + " , שם: " + grdResult.DataKeys[myRow.RowIndex].Values[14].ToString().Replace("'","").Replace("\"","") + "', this.href,590,920)";
                }
                HyperLink tmpLink = (HyperLink)myRow.FindControl("lnkFile");
                string fullPath = grdResult.DataKeys[myRow.RowIndex].Values[6].ToString();
                //if (grdResult.DataKeys[myRow.RowIndex].Values[6].ToString().Length > 0)
                //{
                //    tmpLink.NavigateUrl = grdResult.DataKeys[myRow.RowIndex].Values[6].ToString();
                //}
                if(!string.IsNullOrEmpty(fullPath))
                {
                    //encode the full path so its ssafe for use in a query string 
                    string encodedPath = HttpUtility.UrlEncode(fullPath);
                    // i wish the client wouldnt see the actual folder names or the actual path.
                    //I need to send tthe request to the handler withouht revealing the actual path where the client user could see it 
                    //Call the handler with the full UNC path as a qeury param
                    string handlerUrl = "~/MainSite/PdfHandler.ashx?fullPath=" + encodedPath;
                    tmpLink.NavigateUrl = handlerUrl;
                    tmpLink.Text = "הצג";
                }


                else
                {
                    tmpLink.NavigateUrl = "";
                    tmpLink.Text = "לא צורף קובץ";
                }
           
                DropDownList tmpList = (DropDownList)myRow.FindControl("sltStatus");

                if (!chkishistory.Checked)
                {
                    BindDataUtils.BuildComboBox(tblStatuses, tmpList, "Code", "CodeDesc", "Code", "");
                    try
                    {
                        tmpList.SelectedIndex = -1;
                        tmpList.Items.FindByValue(grdResult.DataKeys[myRow.RowIndex].Values[7].ToString()).Selected = true;
                    }
                    catch
                    {
                        tmpList.SelectedIndex = 0;
                    }
                }
                if(grdResult.DataKeys[myRow.RowIndex].Values[15].ToString().Length>0)
                    myRow.Cells[11].ToolTip=grdResult.DataKeys[myRow.RowIndex].Values[15].ToString();
                else
                    myRow.Cells[11].ToolTip="";
                if (grdResult.DataKeys[myRow.RowIndex].Values[16].ToString().Length > 0)
                    myRow.Cells[6].ToolTip = grdResult.DataKeys[myRow.RowIndex].Values[16].ToString();
                else
                    myRow.Cells[6].ToolTip = "";
                if (grdResult.DataKeys[myRow.RowIndex].Values[17].ToString().Length > 0)
                    myRow.Cells[5].ToolTip = grdResult.DataKeys[myRow.RowIndex].Values[17].ToString();
                else
                    myRow.Cells[5].ToolTip = "";
                //////  when old simul exists     ,OldSimul   add to grid 
                ////if (grdResult.DataKeys[myRow.RowIndex].Values[18].ToString().Length > 0)
                ////       myRow.Cells[7].ToolTip = "סימול ישן: "+ grdResult.DataKeys[myRow.RowIndex].Values[18].ToString();
                ////else
                ////    myRow.Cells[7].ToolTip = "";

                //  for checking multiple requester group types    
                //if (grdResult.DataKeys[myRow.RowIndex].Values[13].ToString().Length == 0)
                //{
                //    myRow.Cells[2].ToolTip = "למטופל נמצאו בקשות לקב' גורמים מבקשים שונות";
                //    myRow.Cells[2].BackColor = System.Drawing.Color.Salmon;
                //}
            }
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו קבצים לטיפול";
            trNoRowsMesage.Visible = true;
            lblResultMsg.Text = "";
            tblPaging.Visible = false;
        }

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
  
   
    private void ViewMessage()
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline";
    }
    protected void sltStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        DropDownList tmpList = (DropDownList)sender;
        GridViewRow tmpRow = (GridViewRow)tmpList.Parent.Parent;
        long RowID=long.Parse(grdResult.DataKeys[tmpRow.RowIndex].Values[0].ToString());
        blPDFFiles objblPDFFiles = new blPDFFiles();
        objblPDFFiles.UpdatePDFRowStatus(RowID, int.Parse(tmpList.SelectedValue),0);
        if (grdResult.Rows.Count == 1 && grdResult.PageIndex > 0)
            grdResult.PageIndex--;
        GetData();
    }
    protected void btnRefresh_Click(object sender, EventArgs e)
    {
        GetData();
    }
    protected void btnClear_Click(object sender, EventArgs e)
    {
        ClearFields();
        GetData();
    }
    protected void btnSearch_Click(object sender, EventArgs e)
    {
        GetData();
    }

    private void ClearFields()
    {
        blPDFFiles objRequest = new blPDFFiles();
        DataSet dsDPTables = objRequest.GetPDFSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 3); // deafult for bituah leumi 
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpRequester.SelectedIndex = 0;
        inpRequesterGroup.SelectedIndex = 0;
        try
        {
            inpRequesterGroup.SelectedIndex = -1;
            inpRequesterGroup.Items.FindByValue("3").Selected = true;
        }
        catch 
        {

           
        }
        
        inpTZNumber.Text = "";
        inpRowStatus.SelectedIndex = 0;
        chkishistory.Checked = false;
        SetSearchFieldsEnable(chkishistory.Checked);
     }
    protected void inpRequesterGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(chkishistory.Checked)
            SetRequestersByGroup();
        else
            GetData();

    }
    private void SetRequestersByGroup()
    {
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        string CurrentStatus = inpRowStatus.SelectedValue;
        blPDFFiles objRequest = new blPDFFiles();
        DataSet dsDPTables = objRequest.GetPDFSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue));
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        inpRequesterGroup.SelectedIndex = -1;
        inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;
        inpRowStatus.SelectedIndex = -1;
        inpRowStatus.Items.FindByValue(CurrentStatus).Selected = true;
    }
    protected void chkishistory_CheckedChanged(object sender, EventArgs e)
    {
        SetSearchFieldsEnable(chkishistory.Checked);
        //GetData();
    }

    private void SetSearchFieldsEnable(bool isEnable)
    {
        inpRowStatus.Enabled = isEnable;
       // inpRequesterGroup.Enabled = isEnable;
        inpRequester.Enabled = isEnable;
    }
}