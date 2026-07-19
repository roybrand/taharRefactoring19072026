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
using System.Drawing;
using DALLibrary.DataSets;
using DemographyService;


public partial class MainSite_RequestsManage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["DisplayLoginMessage"] != null)
        {
            if (Session["DisplayLoginMessage"].ToString() == "1")
            {
                if (!(Session["LoginMessage"] == null))
                {
                    lblMessage.Text = Session["LoginMessage"].ToString();
                    divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:normal;text-align: right;";
                    Session["LoginMessage"] = "";
                }
                else
                {
                    divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none;text-align: center;";
                }
                Session["DisplayLoginMessage"] = 0;
            }
            else
            {
                divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none;text-align: center;";
            }
        }
        SessionCheck();

        if (!IsPostBack)
            FormInit();

        CheckUserRights();
    }

    private void SessionCheck()
    {
        if (Session["UserFullName"] == null)
            Response.Redirect(ConfigurationManager.AppSettings["Site"]);
        int SessionResult;
        blSecurity SessionTest = new blSecurity();
        SessionResult = SessionTest.CheckSession(Session.SessionID.ToString(), Session["ClientIP"].ToString(), true);
        if (SessionResult > 0)
        {
            Session.Abandon();
            try { 
                Response.Redirect(ConfigurationManager.AppSettings["Site"]); 
            }
            catch { 
                Response.Redirect("LoginPage.aspx"); 
            }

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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 1, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();


        lnkOpenBlockedTZ.Visible = Session["MosadType"].ToString().Equals("1");

        Form.DefaultButton = btnSearch.UniqueID;
        ViewState["SortOrder"] = "RequestID desc";
        ViewState["SortOrderDesc"] = "מספר בקשה בסדר יורד";
        ViewState["GeneralMosad"] = Session["UserMosad"].ToString();
        ViewState["PageSize"] = ConfigurationManager.AppSettings["PageSize"];  // big hahahah
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        //inpClinicAutoCompleteExtender.ContextKey = Session["UserMosad"].ToString();
        grdResult.PageSize = int.Parse(ViewState["PageSize"].ToString());
        ClearFields();
        SetSearchParams();
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        //GetData();
        inpRequesterSearch.Attributes.Add("style", "display:none");
    }

    private void CheckUserRights()
    {
        blSecurity objblSecurity = new blSecurity();
        lnkOpenBlockedTZ.Visible = objblSecurity.IsObjectPermittedForUser(lnkOpenBlockedTZ.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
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
        dsRequestsForSearch.RequestForSearchParamsRow RequestsForSearchRow = (dsRequestsForSearch.RequestForSearchParamsRow)Session["RequestSearchParams"];
        RequestsForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        RequestsForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();
        Session["RequestSearchParams"] = RequestsForSearchRow;
        SetDataOnGrid();
    }

    private void SetSearchParams()
    {
        dsRequestsForSearch.RequestForSearchParamsDataTable RequestsForSearchTable = new dsRequestsForSearch.RequestForSearchParamsDataTable();
        dsRequestsForSearch.RequestForSearchParamsRow RequestsForSearchRow = RequestsForSearchTable.NewRequestForSearchParamsRow();


        RequestsForSearchRow.Mosad = int.Parse(lblMosadNumber.Text);
        RequestsForSearchRow.RequesterGroup = short.Parse(inpRequesterGroup.SelectedValue);
        RequestsForSearchRow.Requester = int.Parse(inpRequester.SelectedValue);

        RequestsForSearchRow.TZNumber = inpTZNumber.Text.Trim().Length > 0 ? long.Parse(inpTZNumber.Text) : long.Parse("0");
        RequestsForSearchRow.LastName = inpLastName.Text;
        RequestsForSearchRow.FirstName = inpFirstName.Text;

        RequestsForSearchRow.RequestStatus = byte.Parse(inpRequestStatus.SelectedValue);
        RequestsForSearchRow.RequestReason = byte.Parse(inpRequestReason.SelectedValue);

        RequestsForSearchRow.RequestNumber = inpRequestNo.Text;
        RequestsForSearchRow.isDept = inpDept.Checked ? (byte)1 : (byte)0;

        RequestsForSearchRow.isDeptDesc = inpDept.Checked ? "יש" : "ללא";
        RequestsForSearchRow.RequesterGroupDesc = inpRequesterGroup.SelectedItem.Text;
        RequestsForSearchRow.RequesterDesc = inpRequester.SelectedItem.Text;

        RequestsForSearchRow.RequestStatusDesc = inpRequestStatus.SelectedItem.Text;
        RequestsForSearchRow.RequestReasonDesc = inpRequestReason.SelectedItem.Text;
        RequestsForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        RequestsForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();
        if (inpUserName.Items.Count > 0)
        {
            RequestsForSearchRow.UserName = inpUserName.SelectedValue;
            RequestsForSearchRow.UserFullName = inpUserName.SelectedItem.Text;
        }
        else
        {
            RequestsForSearchRow.UserName = "";
            RequestsForSearchRow.UserFullName = "";
        }

        char[] delimiter = new char[] { ':' };
        //string[] UnitProp = inpClinic.Text.Split(delimiter);
        RequestsForSearchRow.Unit = 0;
        //if (UnitProp.Length == 2)
        //{
        //    int UnitCode = 0;
        //    int.TryParse(UnitProp[0].Trim(), out UnitCode);
        //    RequestsForSearchRow.Unit = UnitCode;
        //}
        //RequestsForSearchRow.UnitDesc = inpClinic.Text;
        RequestsForSearchRow.TransferTo = byte.Parse(inpTransferedTo.SelectedValue);

        RequestsForSearchRow.TransferToDesc = inpTransferedTo.SelectedItem.Text;

        RequestsForSearchRow.FromDate = DateTime.Parse(inpFromDate.Text);
        RequestsForSearchRow.ToDate = DateTime.Parse(inpToDate.Text);

        RequestsForSearchRow.RequesterSimuhin = inpRequesterSimuhin.Text;
        RequestsForSearchRow.Urgency = int.Parse(inpUrgency.SelectedValue);
        RequestsForSearchRow.RequestFormType = int.Parse(inpRequestFormType.SelectedValue);
        RequestsForSearchRow.RequestFormStatus = int.Parse(inpRequestFormStatus.SelectedValue);
        RequestsForSearchRow.UrgencyDesc = inpUrgency.SelectedItem.Text;
        RequestsForSearchRow.RequestFormTypeDesc = inpRequestFormType.SelectedItem.Text;
        RequestsForSearchRow.RequestFormStatusDesc = inpRequestFormStatus.SelectedItem.Text;
        RequestsForSearchRow.DateType = int.Parse(inpDateType.SelectedValue);

        if (int.Parse(inpDateType.SelectedValue) > 0)
            Session["DateTypeDesc"] = inpDateType.SelectedItem.Text;

        Session["RequestSearchParams"] = RequestsForSearchRow;

        if (RequestsForSearchRow.RequestStatus == 0)
        {
            lblRequestReason.Visible = false;
            inpRequestReason.Visible = false;
        }

    }
    private void GetData()
    {
        lblSearchResult.ForeColor = System.Drawing.Color.Black;
        double minTimeRequest = double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        TimeSpan timespan = (DateTime.Now - (DateTime)Session["LastRequestTime"]);
        if (timespan.TotalSeconds >= minTimeRequest)
        {
            blRequests objblRequests = new blRequests();
            dsRequestsForSearch.RequestForSearchParamsRow RequestsForSearchRow = (dsRequestsForSearch.RequestForSearchParamsRow)Session["RequestSearchParams"];
            DataTable tblResult = objblRequests.GetRequestsList(RequestsForSearchRow).Tables[0];

            Session["RequestManageResult"] = tblResult;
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
        DataView vResult = new DataView((DataTable)Session["RequestManageResult"]);
        vResult.Sort = ViewState["SortOrder"].ToString();



        //modify urgentTaarifName for column "דחיפות"

        foreach (DataRowView rowView in vResult)
        {
            if (rowView["urgenTaarifType"] == DBNull.Value || (int)rowView["urgenTaarifType"] == 0)
            {
                rowView["urgentTaarifName"] = "רגיל";
            }
        }


       



        grdResult.DataSource = vResult;
        grdResult.DataBind();
        lnkPrint.Visible = grdResult.Rows.Count > 0;

        if (grdResult.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " בקשות ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו בקשות בתחום המבוקש";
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
    private void ClearFields()
    {

        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), 0);
        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTables);
        lblMosadNumber.Text = ViewState["GeneralMosad"].ToString();
        if (Session["RequestSearchParams"] == null)
        {
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestsManage", false, true, null);
            inpFromDate.Text = DateTime.Today.AddMonths(-3).ToString("dd/MM/yyyy");
            inpToDate.Text = DateTime.Today.ToString("dd/MM/yyyy");
            inpDept.Checked = false;
            inpRequestStatus.SelectedIndex = -1;
            inpTransferedTo.SelectedIndex = -1;
            inpRequestReason.SelectedIndex = -1;
            inpRequester.SelectedIndex = 0;
            inpUserName.SelectedIndex = -1;
            inpDateType.SelectedIndex = 0;
            inpRequestFormType.SelectedIndex = 0;
            inpRequestFormStatus.SelectedIndex = 0;
            inpRequesterSimuhin.Text = "";
            inpRequesterSearch.Text = "";
        }
        else
        {
            DataRow tmpRow = (DataRow)Session["RequestSearchParams"];
            PageBuilding.SetFieldsDataOnPage(pnlMainUpdate, "RequestsManage", true, true, tmpRow);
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
        }

        tblPaging.Visible = false;
        grdResult.DataSource = null;
        grdResult.DataBind();
    }

    protected void btnClear_Click(object sender, EventArgs e)
    {
        Session["RequestSearchParams"] = null;
        ClearFields();
        SetSearchParams();
        // GetData();
        // saveURLToImage();
        //DemographyDll.Demography.GetPacientInformation("71,217,2892752,ירוןג9");
        //SendMailTest();
        //InitialContainer c = new InitialContainer("<html><body><div align=\"center\">This is my html, does it work here?</div></body></html>");
        //Bitmap m_Bitmap = new Bitmap(400, 700);
        //c.Paint(Graphics.FromImage(m_Bitmap));
        //m_Bitmap.Save(@"C:\Test.bmp");

        // SendMSMQ objMSMQ = new SendMSMQ();
        //  objMSMQ.SendMessage("test", 200000, 1111, "+972-3-6944942", "test", "igormo", 12);

        // TASUKA service test 
        // TasukatitLastVisitInfo obj = new TasukatitLastVisitInfo();
        //  CacheManage objCasheManage = new CacheManage();
        //  DataView vMosdotLogic = new DataView((DataTable)HttpContext.Current.Cache["mosdottoLogical"]);

        //   DataTable tblREsult = obj.GetPatientTasukatitLastVisitInfo(24514,2 ,int.Parse(ViewState["GeneralMosad"].ToString()), User.Identity.Name,true, vMosdotLogic);   // 3303084, 2,


    }

    private void saveURLToImage()
    {
        string content = "";
        content = Utils.Base64Encoding("<html><body><div align=\"center\">This is my html, does it work here?</div></body></html>"); ;//"sr.ReadToEnd();
                                                                                                                                      //  content = "<html><body><div align=\"center\">This is my html, does it work here?</div></body></html>";
                                                                                                                                      //save to file
                                                                                                                                      //byte[] b = Convert.FromBase64String(content);
        byte[] byteArray = System.Text.Encoding.UTF8.GetBytes(content);
        System.IO.MemoryStream stream = new System.IO.MemoryStream(byteArray);
        System.Drawing.Image img = System.Drawing.Image.FromStream(stream);
        img.Save(@"c:\pic.jpg", System.Drawing.Imaging.ImageFormat.Jpeg);

        img.Dispose();
        stream.Close();
        //if (!string.IsNullOrEmpty(url))
        //{
        //    

        //    System.Net.WebRequest webRequest = System.Net.WebRequest.Create(url);
        //    System.Net.WebResponse webResponse = webRequest.GetResponse();
        //    System.IO.StreamReader sr = new System.IO.StreamReader(webResponse.GetResponseStream(), System.Text.Encoding.GetEncoding("UTF-8"));

        //}
    }
    //protected void SendMailTest()
    //{
    //    SendMail objSendMail = new SendMail("igormo@Clalit.org.il","alizape@clalit.org.il");
    //    objSendMail.Sending("test", "test");
    //}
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


        // inpFromDate.Text = Utils.BuildDate(inpFromDate.Text);
        // inpToDate.Text = Utils.BuildDate(inpToDate.Text);

        if (inpTZNumber.Text.Trim().Length > 0)
        {
            if (!Utils.IsNumeric(inpTZNumber.Text))
                Error += Error.Trim().Length > 0 ? "<br/>" : "" + "אנא הזן ערך נומרי לשדה ''ת.ז.''";
        }
        if ((inpFromDate.Text.Trim().Length == 0 || inpToDate.Text.Trim().Length == 0) && inpRequestNo.Text.Trim().Length == 0)
        {
            Error += Error.Trim().Length > 0 ? "<br/>" : "" + "חובה לבחור טווח תאריכים ";
        }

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
    protected void inpRequesterGroups_SelectedIndexChanged(object sender, EventArgs e)
    {
        SetRequestersByGroup();
    }
    private void SetRequestersByGroup()
    {
        inpRequesterSearch.Text = "";
        string CurrentGroup = inpRequesterGroup.SelectedValue;
        blRequests objRequest = new blRequests();
        DataSet dsDPTables = objRequest.GetRequestSearchDPTTables(int.Parse(ViewState["GeneralMosad"].ToString()), int.Parse(inpRequesterGroup.SelectedValue));
        DataSet dsDPTTableRequesters = new DataSet();
        dsDPTTableRequesters.Tables.Add(dsDPTables.Tables[1].Copy());

        PageBuilding.BindCombosAndListsToPage(pnlMainUpdate, dsDPTTableRequesters);
        //inpRequester.DataSource = dsDPTables.Tables[1];
        //inpRequester.DataBind();

        inpRequesterGroup.SelectedIndex = -1;
        inpRequesterGroup.Items.FindByValue(CurrentGroup).Selected = true;

        if ((CurrentGroup == "2" || CurrentGroup == "5" || CurrentGroup == "9") && Session["isLogicalMosad"].ToString().Equals("1"))
        {
            inpRequester.ClearSelection();
            inpRequester.Visible = false;
            inpRequesterSearch.Attributes["style"] = "display:inline";
            inpRequesterSearchAutoCompleteExtender.ContextKey = ViewState["GeneralMosad"].ToString() + ":" + Session["isLogicalMosad"].ToString() + ":" + CurrentGroup;
        }
        else
        {
            inpRequester.Visible = true;
            inpRequesterSearch.Attributes["style"] = "display:none";
        }
    }
    protected void btnRequestNumber_Click(object sender, EventArgs e)
    {
        string RequestGroupNumber = "";
        LinkButton btnTemp = (LinkButton)sender;
        GridViewRow tmpRow = (GridViewRow)btnTemp.Parent.Parent;
        string RequesterGroupDesc = grdResult.DataKeys[tmpRow.RowIndex].Values["GroupDesc"].ToString();
        switch(RequesterGroupDesc)
        {
            case "משרדי ממשלה":
                RequestGroupNumber = "4";
                break;
            case "חברות":
                RequestGroupNumber = "9";
                break;
            case "בתי משפט":
                RequestGroupNumber = "5";
                break;
            case "עורכי דין":
                RequestGroupNumber = "2";
                break;
            case "מטופל עבור עצמו":
                RequestGroupNumber = "1";
                break;
            case "משטרה/בתי סוהר":
                RequestGroupNumber = "7";
                break;
            case "אונליין":
                RequestGroupNumber = "10";
                break;
            case "אחר עבור מטופל":
                RequestGroupNumber = "20";
                break;
            case "המוסד עצמו/גורם פנימי":
                RequestGroupNumber = "22";
                break;
        }
        string TZNumber = grdResult.DataKeys[tmpRow.RowIndex].Values["TZNumber"].ToString(); 
        string RequestID = grdResult.DataKeys[tmpRow.RowIndex].Values["RequestID"].ToString();
        string OnlineOrderNumber = grdResult.DataKeys[tmpRow.RowIndex].Values["OnlineOrderNumber"].ToString();
        string redirectUrl = "";
        if (RequestGroupNumber== "5" || RequestGroupNumber == "2" || RequestGroupNumber == "4" || RequestGroupNumber == "9" || RequestGroupNumber == "1" || RequestGroupNumber == "7" || RequestGroupNumber == "10" || RequestGroupNumber == "20" || RequestGroupNumber == "22")
        {
            redirectUrl = "RequestMainForm.aspx?RequestID=" + RequestID + "&RequesterGroup=" + RequestGroupNumber+ "&Tznumber=" + TZNumber;
        }
        else
        {
            redirectUrl = "RequestMainForm.aspx?RequestID=" + RequestID;
        }
        
        if (!string.IsNullOrEmpty(OnlineOrderNumber) && OnlineOrderNumber != "NULL")
        {
            redirectUrl += "&OrderNumberManage=" + OnlineOrderNumber;
        }

        Response.Redirect(redirectUrl);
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
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:inline;text-align:center";
    }


    protected void btnOpenBlockedTZNUmber_Click(object sender, EventArgs e)
    {

    }

    protected void grdResult_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            Label tmpRequesterNameLabel = (Label)e.Row.Cells[3].FindControl("lblRequesterName");
            Label tmpRequestStatusLabel = (Label)e.Row.Cells[3].FindControl("lblStatusDesc");
            Label tmpRequestFormTypeLabel = (Label)e.Row.Cells[3].FindControl("lblFormType");


            string LetterRequestDate = grdResult.DataKeys[e.Row.RowIndex].Values["ReceiveDate"].ToString();
            string RequesterSimuhin = grdResult.DataKeys[e.Row.RowIndex].Values["RequesterSimuhin"].ToString();
            string StatusDateTime = grdResult.DataKeys[e.Row.RowIndex].Values["StatusDateTime"].ToString();
            string RejectReasons = grdResult.DataKeys[e.Row.RowIndex].Values["RejectReasons"].ToString();
            string FormStatusDesc = grdResult.DataKeys[e.Row.RowIndex].Values["FormStatusDesc"].ToString();
            int FormStatusIndication = int.Parse(grdResult.DataKeys[e.Row.RowIndex].Values["Indication"].ToString());
            string VSRReasons = grdResult.DataKeys[e.Row.RowIndex].Values["VSRReasons"].ToString();

            LetterRequestDate = LetterRequestDate == "" ? LetterRequestDate : DateTime.Parse(LetterRequestDate).ToString("dd/MM/yyyy");

            tmpRequesterNameLabel.ToolTip = "תאריך בקשה במכתב: " + LetterRequestDate + Environment.NewLine + "אסמכתא: " + RequesterSimuhin;

            if (tmpRequestStatusLabel.Text != "פתוח")
            {
                StatusDateTime = StatusDateTime == "" ? StatusDateTime : DateTime.Parse(StatusDateTime).ToString("dd/MM/yyyy");
                tmpRequestStatusLabel.ToolTip = "תאריך סיבה: " + StatusDateTime + Environment.NewLine + "סיבות: " + RejectReasons;
            }

            //tmpRequestFormTypeLabel.ToolTip = "סטטוס טופס: " + FormStatusDesc;
            if (FormStatusIndication != 1)
                tmpRequestFormTypeLabel.ToolTip += VSRReasons + Environment.NewLine;
        }
    }
    /*protected void inpDateType_SelectedIndexChanged(object sender, EventArgs e)
    {
        AjaxControlToolkit.ComboBox tmpComboBox = (AjaxControlToolkit.ComboBox)sender;
        if (int.Parse(tmpComboBox.SelectedValue) == 1)
            inpFromDate.Text = DateTime.Parse(inpToDate.Text).AddMonths(-1).ToString("dd/MM/yyyy");
        else
            inpFromDate.Text = DateTime.Parse(inpToDate.Text).AddMonths(-3).ToString("dd/MM/yyyy");
    }*/
    protected void inpTZNumber_TextChanged(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:200px;left:450px;display:none;text-align:center";

        if (inpTZNumber.Text.Trim().Length == 0)
        {

        }

        if (Utils.isLong(inpTZNumber.Text))
        {
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Load", "onUpdating();", true);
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
                ViewMessage();
                lblMessage.Text = "ת.ז. לא נכונה ";
                inpTZNumber.Text = "";
            }
            ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Load", "onUpdated();", true);
        }
        else
        {
            ViewMessage();
            lblMessage.Text = "ת.ז. שגויה.אנא הזן מספר תקין";
        }
        inpTZNumber.Focus();
    }

    protected void inpRequestStatus_SelectedIndexChanged(object sender, EventArgs e)
    {
        int RequestStatusCode = int.Parse(inpRequestStatus.SelectedValue);

        if (RequestStatusCode != 0 && RequestStatusCode != 1 && RequestStatusCode != 4)
        {
            blRequests objblRequest = new blRequests();
            DataTable dtRequestStatusReasons = objblRequest.GetRequestStatusReasons(RequestStatusCode).Tables[0];
            inpRequestReason.DataSource = dtRequestStatusReasons;
            inpRequestReason.DataBind();

            lblRequestReason.Visible = true;
            inpRequestReason.Visible = true;
        }
        else
        {
            inpRequestReason.SelectedValue = "0";
            lblRequestReason.Visible = false;
            inpRequestReason.Visible = false;
        }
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
        divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:none;text-align:center";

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
            divMessage.Attributes["style"] = "position:absolute;top:100px;left:300px;display:inline;text-align:center";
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
    protected void btnExcelExport_Click(object sender, EventArgs e)
    {
        SetSearchParams();
        ScriptManager.RegisterClientScriptBlock(this, this.GetType(), "Excel", "MakeExcel();", true);
    }
}
