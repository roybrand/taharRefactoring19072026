using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.IO;
using System.Data;
using BLLibrary;
using ADClalit;

public partial class SysTablesManage_Security_UsersManage : System.Web.UI.Page
{
    private blSecurity objblSecurity = new blSecurity();        

    protected void Page_Load(object sender, EventArgs e)
    {
        SessionCheck();        
        if (!IsPostBack)
        {
            inpMosad.Text = Session["UserMosad"].ToString();
            FormInit();
        }
        CheckUserRights();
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
        Log.WriteLog(Session["UserName"].ToString(), Session["UserFullName"].ToString(), Session.SessionID.ToString(), Session["ClientIP"].ToString(), 1, 0, blSecurity.objQueryParams);
    }

    private void FormInit()
    {
        WriteToLog();
        ViewState["UserName"] = null;
        ViewState["SortOrder"] = "UserFullName";
        ViewState["SortOrderDesc"] = "שם משתמש מלא בסדר עולה";
        ViewState["PageSize"] = 5;//ConfigurationManager.AppSettings["PageSize"];
        ViewState["PagesinList"] = ConfigurationManager.AppSettings["PagesinList"];
        grdUsers.PageSize = int.Parse(ViewState["PageSize"].ToString());        
        Session["LastRequestTime"] = DateTime.Now.AddSeconds(-4);
        DataBindRightTypes("");

        blSysTablesGeneral objPhoneAreas = new blSysTablesGeneral();
        DataTable dtPhoneAreas = objPhoneAreas.GetPhoneAreas().Tables[0];
        BindDataUtils.BuildComboBoxWithOption(dtPhoneAreas, inpNewUserPhonePrefix, "PhoneAreaCode", "PhoneAreaCode", "PhoneAreaCode", "", "");        
        //ViewState["PhoneAreas"] = dtPhoneAreas;
        //inpNewUserPhonePrefix.DataSource = (DataTable)ViewState["PhoneAreas"];
        //inpNewUserPhonePrefix.DataBind();
        GetData();         
    }   

    public void CheckUserRights()
    {
        //blSecurity objblSecurity = new blSecurity();
        divNewUser.Visible = objblSecurity.IsObjectPermittedForUser(divNewUser.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        lblNewUserRightType.Visible = objblSecurity.IsObjectPermittedForUser(lblNewUserRightType.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        inpNewUserRightType.Visible = objblSecurity.IsObjectPermittedForUser(inpNewUserRightType.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        inpNewUserRightType.Enabled = objblSecurity.IsObjectPermittedForUser(inpNewUserRightType.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());        
    }    

    protected void grdUsers_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdUsers.PageIndex = e.NewPageIndex;
        SetDataOnPage();

    }
    protected void grdUsers_Sorting(object sender, GridViewSortEventArgs e)
    {
        ViewState["SortOrder"] = BindDataUtils.SetSortString(ViewState["SortOrder"].ToString(), e.SortExpression);
        ViewState["SortOrderDesc"] = BindDataUtils.GetSortColumnName(grdUsers, e.SortExpression, ViewState["SortOrder"].ToString());
        //dsRequestsForSearch.RequestForSearchParamsRow RequestsForSearchRow = (dsRequestsForSearch.RequestForSearchParamsRow)Session["RequestSearchParams"];
        //RequestsForSearchRow.OrderByText = ViewState["SortOrder"].ToString();
        //RequestsForSearchRow.OrderByTextDesc = ViewState["SortOrderDesc"].ToString();
        //Session["RequestSearchParams"] = RequestsForSearchRow;
        SetDataOnPage();
    }    

    private void SetDataOnPage()
    {        
        ltrPages.Text = "";
        int rowIndex = -1;
        DataView vResult = new DataView((DataTable)ViewState["UsersResult"]);
        string permissionTypeFilter = "";
        if(inpViewType.SelectedValue.Equals("1"))
            permissionTypeFilter = "PermissionType IS NOT NULL AND PermissionType <> ''";
        else
            permissionTypeFilter = "PermissionType IS NULL OR PermissionType = ''";
        
        //if (inpUserFullName.Text.Trim().Length > 0)
        vResult.RowFilter = permissionTypeFilter;//"UserFullName LIKE '%" + inpUserFullName.Text + "%'";
        vResult.Sort = ViewState["SortOrder"].ToString();        
        
        grdUsers.DataSource = vResult;
        grdUsers.DataBind();
        //lnkPrint.Visible = grdUsers.Rows.Count > 0;

        if (ViewState["UserFullName"] != null)
        {
            //if (ViewState["gvRowIndex"] == null)
            //{
                ViewState["gvRowIndex"] = vResult.Find(ViewState["UserFullName"].ToString());                
                rowIndex = int.Parse(ViewState["gvRowIndex"].ToString());
                if( rowIndex == -1 ||
                    vResult[rowIndex]["PermissionType"].ToString().Trim().Length == 0 && inpViewType.SelectedValue == "1" ||
                    vResult[rowIndex]["PermissionType"].ToString().Trim().Length > 0 && inpViewType.SelectedValue == "0")
                {
                    rowIndex = 0;
                    ViewState["gvRowIndex"] = rowIndex;
                    grdUsers.SelectedIndex = 0;
                    ViewState["UserName"] = vResult[rowIndex]["UserName"].ToString();
                    ViewState["UserFullName"] = vResult[rowIndex]["UserFullName"].ToString();
                    lblUserFullNameHeader.Text = ViewState["UserFullName"].ToString();
                    grdUsers.SelectedRow.BackColor = System.Drawing.Color.Yellow;     
                }
                RefreshData();                       

                //GetUserHistory(ViewState["UserName"].ToString());
                //GetUserPermissions(ViewState["UserName"].ToString());                
                                   
                //((Label)grdUsers.Rows[9].FindControl("lblLastStatus")).Focus();                        
                //grdUsers.PageIndex = rowIndex / int.Parse(ViewState["PageSize"].ToString());            
            //}
        }

        if (grdUsers.Rows.Count > 0)
        {
            trNoRowsMesage.Visible = false;
            lblResultMsg.Text = "נמצאו " + vResult.Count + " משתמשים ";
            lblSearchResult.Text = "";
            tblPaging.Visible = true;                        
        }
        else
        {
            lblSearchResult.Text = "לא נמצאו משתמשים בתחום המבוקש";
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

        int FromPage = PageSize * ((grdUsers.PageIndex) / PageSize);
        int ToPage = PageSize + PageSize * ((grdUsers.PageIndex) / PageSize); ;
        if (ToPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            ToPage = int.Parse(ViewState["TotalPageQty"].ToString());

        if (grdUsers.PageIndex > 0)
            ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + 0 + ");\">" + "<<" + "</a>";
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "<<" + "</a>";
        if (grdUsers.PageIndex > 0)
        {
            if (grdUsers.PageIndex % PageSize == 0 && grdUsers.PageIndex == FromPage) //first page in set 
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (FromPage - PageSize) + ");\">" + "קודם" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdUsers.PageIndex - 1) + ");\">" + "קודם" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a disabled=true class=page>" + "קודם" + "</a>";


        for (int i = FromPage; i < ToPage; i++)
        {
            int RealPage = i + 1;
            if (grdUsers.PageIndex == i)
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=pageActivate onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
            else
                ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + i + ");\">" + RealPage + "</a>";
        }

        if (grdUsers.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
        {
            if (grdUsers.PageIndex % PageSize == 0 && grdUsers.PageIndex > FromPage)
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + ToPage + ");\">" + "הבא" + "</a>";
            else
                ltrPages.Text += "" + "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + (grdUsers.PageIndex + 1) + ");\">" + "הבא" + "</a>";

        }
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + "הבא" + "</a>";

        if (grdUsers.PageIndex < int.Parse(ViewState["TotalPageQty"].ToString()) - 1)
            ltrPages.Text += "<a href=\"javascript:void(0)\" class=page onclick=\"javascript:SetPage(" + PageNumber + ");\">" + ">>" + "</a>";
        else
            ltrPages.Text += "" + "<a class=page disabled=true>" + " >> " + "</a>";



        //set text for paging 
        int CurrentPage = grdUsers.PageIndex + 1;
        lblPagesText.Text = "דף " + "<span class='subtitletextRed'>" + CurrentPage + "</span>" + " מתוך " + "<span class='subtitletextRed'>" + PageNumber + "</span>";
    }

    private void GetData()
    {
        //double minTimeRequest=double.Parse(ConfigurationManager.AppSettings["MinRequestTimeSpanSec"]);
        //TimeSpan timespan = (DateTime.Now - (DateTime )Session["LastRequestTime"]);
        //if (timespan.TotalSeconds >= minTimeRequest)
        //{

            blSecurity objblSecurity = new blSecurity();
            DataTable dtUsersResult = objblSecurity.GetAllMosadUsers(int.Parse(Session["UserMosad"].ToString()), 1, int.Parse(Session["TaharSystemCode"].ToString())).Tables[0];
            ViewState["UsersResult"] = dtUsersResult;

            if (dtUsersResult.Rows.Count > 0)
            {            
                SetDataOnPage();
            }            
        //}
        else
        {
            trNoRowsMesage.Visible = true;
            lblSearchResult.ForeColor = System.Drawing.Color.Red;
        //    lblSearchResult.Text = "לקבלת תוצאות חדשות יש להמתין " + ConfigurationManager.AppSettings["MinRequestTimeSpanSec"] + " שניות";
        }
        //Session["LastRequestTime"] = DateTime.Now;
    }
    private void RefreshData()
    {
        //blSecurity objblSecurity = new blSecurity();
        GetUserPermissions(ViewState["UserName"].ToString());
        GetUserHistory(ViewState["UserName"].ToString());        
        lnkCreateRight.Visible = objblSecurity.IsObjectPermittedForUser(lnkCreateRight.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString())
                                    && IsAddingPermissionForUserAllowed();
    }
    private void ClearFields()
    {
        inpNewUserName.Text = "";
        inpNewUserFirstName.Text = "";
        inpNewUserLastName.Text = "";
        uldAttachment.Attributes.Clear();
        DataBindRightTypes(ViewState["UserName"].ToString());
        inpNewUserRightType.SelectedIndex = -1;
        inpNewUserPhonePrefix.SelectedIndex = 0;
        inpNewUserPhoneNo.Text = "";
    }

    private void DataBindRightTypes(string UserName)
    {
        //blSecurity objblSecurity = new blSecurity();
        short GroupType = 0;

        if (Session["TaharSystemCode"] == null)
            Session["TaharSystemCode"] = 1;

        switch (Session["TaharSystemCode"].ToString())
        {
            case "1": // Tahar
                if (Session["isLogicalMosad"].ToString() == "1")
                    ViewState["GroupType"] = 3;
                else if (Session["MosadType"].ToString() == "1")
                    ViewState["GroupType"] = 1;
                else if (Session["MosadType"].ToString() == "2")
                    ViewState["GroupType"] = 2;
                break;
            case "2":  // First Dep
                if (Session["MosadType"].ToString() == "1")
                    ViewState["GroupType"] = 22;
                else if (Session["MosadType"].ToString() == "2")
                    ViewState["GroupType"] = 20;
                
                break;
            default:
                ViewState["GroupType"] = 0;
                break;
        }

        GroupType = short.Parse(ViewState["GroupType"].ToString());

        if (UserName.Trim().Equals(""))
        {
            inpNewUserRightType.DataSource = objblSecurity.GetAllPermissionTypes(Session["UserName"].ToString(),"", GroupType).Tables[0];
            inpNewUserRightType.DataBind();
        }
        else
        {
            inpUserRightType.DataSource = objblSecurity.GetAllPermissionTypes(Session["UserName"].ToString(),UserName, GroupType).Tables[0];
            inpUserRightType.DataBind();
        }
    }

    private void GetUserPermissions(string UserName)
    {        
        TabMain.Visible = true;        
        //blSecurity objblSecurity = new blSecurity();        
        grdPermissions.DataSource = objblSecurity.GetUserPermissions(UserName).Tables[0];
        grdPermissions.DataBind();
    }

    private void GetUserHistory(string UserName)
    {        
        //blSecurity objblSecurity = new blSecurity();
        grdHistory.DataSource = objblSecurity.GetUserHistory(UserName).Tables[0];
        grdHistory.DataBind();
    }

    //protected void btnOK_Click(object sender, EventArgs e)
    //{
    //    GetData();        
    //}
    protected void grdUsers_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //blSecurity objblSecurity = new blSecurity();        
        if (e.Row.RowType == DataControlRowType.DataRow)
        {                            
            Label tmpPermissionType = (Label)e.Row.Cells[2].FindControl("lblPermissionType");            
            LinkButton tmpResetUser = (LinkButton)e.Row.Cells[4].FindControl("lnkResetUser");
            
            string UserName = grdUsers.DataKeys[e.Row.RowIndex].Values["UserName"].ToString();
            string UserFullName = grdUsers.DataKeys[e.Row.RowIndex].Values["UserFullName"].ToString();
            string PermissionType = grdUsers.DataKeys[e.Row.RowIndex].Values["PermissionType"].ToString();            
            bool IsActive = grdUsers.DataKeys[e.Row.RowIndex].Values["IsActive"].ToString().Equals("1") && !(UserName.ToLower().Equals(Session["UserName"].ToString().ToLower()));

            if (e.Row.RowIndex == 0 && ViewState["UserName"] == null)
            {
                ViewState["UserName"] = UserName;
                ViewState["UserFullName"] = UserFullName;
                ViewState["gvRowIndex"] = e.Row.RowIndex;

                RefreshData();
                //GetUserPermissions(ViewState["UserName"].ToString());
                //GetUserHistory(ViewState["UserName"].ToString());
                //lnkCreateRight.Visible = objblSecurity.IsObjectPermittedForUser(lnkCreateRight.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString())
                //                    && IsAddingPermissionForUserAllowed();                                     

                lblUserFullNameHeader.Text = UserFullName;
                e.Row.BackColor = System.Drawing.Color.Yellow;
                
            }
            else if (ViewState["UserName"].ToString().Equals(UserName))
            {                
                grdUsers.PageIndex = (int)(e.Row.RowIndex / int.Parse(ViewState["PageSize"].ToString()));
                e.Row.BackColor = System.Drawing.Color.Yellow;                
            }

            tmpPermissionType.Text = PermissionType.Replace(",", "<br/>");            
            tmpResetUser.Visible = IsActive;            
        }
    }    

    protected void btnCreateUser_Click(object sender, EventArgs e)
    {
        //blSecurity objblSecurity = new blSecurity();        

        //if (FieldValidate())
        //{
        //    string FileName = FileUpload();
        //    if (FileName.Length > 0)
        //    {
        try
        {
            string NewUserPhoneNo = inpNewUserPhonePrefix.SelectedValue.Equals("0") ? "" : inpNewUserPhonePrefix.SelectedValue + (inpNewUserPhoneNo.Text.Trim().Equals("") ? "" : "-" + inpNewUserPhoneNo.Text.Trim());
            objblSecurity.AddUser(inpNewUserName.Text, inpNewUserFirstName.Text, inpNewUserLastName.Text, NewUserPhoneNo);
            objblSecurity.AddUserUnit(inpNewUserName.Text, int.Parse(Session["UserMosad"].ToString()));
            objblSecurity.AddUserRight(inpNewUserName.Text, short.Parse(inpNewUserRightType.SelectedValue), Session["UserName"].ToString(), ""); //FileName);
            //mpeCreateUser.Hide();
            //TEST.RemoveUserFromGroup("igormo", "TaharSuperUserGroup");
            if (Session["TaharSystemCode"] == null)
                Session["TaharSystemCode"] = 1;
            ADClalit.ADConnect objUser = new ADClalit.ADConnect();
            string SystemGroupName;
            switch (Session["TaharSystemCode"].ToString())
            {
                case "1":
                    SystemGroupName = System.Configuration.ConfigurationManager.AppSettings["MainTaharUserADGroup"];
                    break;
                case "2":
                    SystemGroupName = System.Configuration.ConfigurationManager.AppSettings["MainFDUserADGroup"];
                    break;
                default:
                    SystemGroupName = System.Configuration.ConfigurationManager.AppSettings["MainTaharUserADGroup"];
                    break;
            }
            try
            {
                objUser.AddUserToGroup(inpNewUserName.Text, SystemGroupName, Session["UserMosadLogin"].ToString());
            }
            catch (Exception ex)
            {

                
            }
            

            ViewState["UserName"] = inpNewUserName.Text;
            ViewState["UserFullName"] = inpNewUserFirstName.Text + " " + inpNewUserLastName.Text;
            ViewState["gvRowIndex"] = null;
            lblUserFullNameHeader.Text = ViewState["UserFullName"].ToString();
            GetData();
            ClearFields();
        }
        catch (Exception ex)
        {
        }
                //RefreshData();

                //GetUserHistory(ViewState["UserName"].ToString());
                //GetUserPermissions(ViewState["UserName"].ToString());
                //GetData();

                //SetDataOnPage();
            //}
        //    else
        //    {
        //        lblMessage.Text = "הראה תקלה בצירוף מסמך .אנא נסה שוב";
        //        divMessage.Visible = true;
        //        mpeCreateUser.Show();
        //    }
        //}
        //else
        //{
        //    mpeCreateUser.Show();            
        //}
    }

    protected void inpNewUserName_TextChanged(object sender, EventArgs e)
    {
       
        if (!(inpNewUserName.Text.Equals("")))
        {
            bool isSuccess = true;
            if (Session["UserMosad"].ToString().Equals("860000"))
            {// is mahon Mor
                isSuccess = CheckUser();
            }
            else
                isSuccess = CheckUserWS();  // new version 
            if (!isSuccess)  //! CheckUser()   
            {
                divMessage.Attributes["style"] = "position:absolute;top:150px;left:400px;display:inline;";
                ClearFields();
            }
            else
            {
                divMessage.Attributes["style"] = "position:absolute;top:150px;left:400px;display:none;";
            }
        }
    }

    private bool CheckUserWS()
    {
        blSecurity objblSecurity = new blSecurity();
        //if (objblSecurity.IsUserExist(inpNewUserName.Text, int.Parse(inpMosad.Text)))
        //{
        //    lblMessage.Text = "המשתמש מוגדר במערכת";
        //    btnCreateUser.Enabled = false;
        //    return false;
        //}
        string ErrorMessage = "";
        string ADMosad =Session["UserMosadLogin"].ToString();
        ADService objAD = new ADService();
        string DomainName = ADMosad.Trim().Length > 0 && !ADMosad.Trim().ToLower().Equals("clalit") ? ADMosad.Trim() + ".clalit.org.il" : "clalit.org.il";
     
         dsUsers.UsersDataDataTable tblResult = objAD.GetUserADProps(inpNewUserName.Text, DomainName, 71,out ErrorMessage);

        // has error in ws 
        if (ErrorMessage.Length > 0)
        {
            lblMessage.Text = ErrorMessage;
            return false;
        }    

        if(tblResult.Rows.Count > 0 )
        {
            foreach (dsUsers.UsersDataRow UserRow in tblResult.Rows)
            {
                if (UserRow.Mosad.Trim().Equals(inpMosad.Text) || UserRow.Email.ToLower().IndexOf("mor.org.il")>-1) //  for Mor only 
                {

                    inpNewUserFirstName.Text = UserRow.FirstName; //FirstName[0];
                    inpNewUserLastName.Text = UserRow.LastName; // LastName[0];

                    if (UserRow.Phone.Trim().Length > 0)
                    {
                        if (UserRow.Phone.Split('-').Length > 1)
                        {
                            try
                            {
                                inpNewUserPhonePrefix.SelectedIndex = -1;
                                inpNewUserPhonePrefix.Items.FindByValue(UserRow.Phone.Split('-')[0].Trim()).Selected = true;
                            }
                            catch
                            {

                            }
                            inpNewUserPhoneNo.Text = UserRow.Phone.Split('-')[1].Trim();
                        }
                        else
                            inpNewUserPhoneNo.Text = UserRow.Phone.Trim();
                    }
                    else
                    {
                        inpNewUserPhonePrefix.SelectedIndex = -1;
                        inpNewUserPhoneNo.Text = "";
                    }

                    inpNewUserRightType.Enabled = true;
                    btnCreateUser.Enabled = true;
                }
                else
                {
                    lblMessage.Text = "שם משתמש לא שייך למוסד";
                    btnCreateUser.Enabled = false;
                    return false;
                }
            }
            
           
        }
        else
        {
            lblMessage.Text = "שם משתמש שגוי";
            inpNewUserRightType.Enabled = false;
            btnCreateUser.Enabled = false;
            return false;
        }

        return true;
    }
    private bool CheckUser()
    {                
        ADConnect objAD;

        string[] DisplayName;
        string[] userMail;
        string FirstName;
        string LastName;
        string[] DistinguishedName;
        //string[] telephoneNumber;
        string PhonePrefix = "";
        string PhoneNo = "";       

        blSecurity objblSecurity = new blSecurity();
        //if (objblSecurity.IsUserExist(inpNewUserName.Text, int.Parse(inpMosad.Text)))
        //{
        //    lblMessage.Text = "המשתמש מוגדר במערכת";
        //    btnCreateUser.Enabled = false;
        //    return false;
        //}

        try
        {
            objAD = new ADConnect(Session["UserMosadLogin"].ToString(), inpNewUserName.Text, "user", Session["UserDomain"].ToString() + "\\" + Session["UserName"].ToString(), Utils.Base64Decoding(Session["UserPass"].ToString()));
            string[,] test = objAD.GetAllContainerProps();
        }
        catch
        {
            objAD = null;
        }
        if (objAD != null)
        {
            if (objAD.strError.Trim().Length > 0 && inpNewUserName.Text.Trim().Length > 0)
            {
                lblMessage.Text = "משתמש לא קיים";
                inpNewUserRightType.Enabled = false;
                btnCreateUser.Enabled = false;
                return false;
            }
            // GroupsArray = objAD.getUserGroups(objAD.getObjProp("memberof"));
            DisplayName = objAD.getObjProp("displayname");
            userMail = objAD.getObjProp("mail");            
            FirstName = DisplayName[0].Split(' ')[0]; //objAD.getObjProp("givenName");
            LastName = DisplayName[0].Split(' ')[1];
            if(DisplayName[0].Split(' ').Length > 2)
                LastName += DisplayName[0].Split(' ')[2].Trim().Length > 0 ?  " " + DisplayName[0].Split(' ')[2].Trim() : ""; 
            //objAD.getObjProp("sn");            
            
            //telephoneNumber = objAD.getObjProp("telephoneNumber");

            //if (!(telephoneNumber[0].Equals("Error")))
            //{
            //    if (telephoneNumber[0].Split('-').Length > 1)
            //    {
            //        PhonePrefix = telephoneNumber[0].Split('-')[0].Trim();
            //        PhoneNo = telephoneNumber[0].Split('-')[1].Trim();
            //    }
            //    else
            //        PhoneNo = telephoneNumber[0].Trim();
            //}
            DistinguishedName = objAD.getObjProp("distinguishedName");

            //if (HttpContext.Current.Cache["rightgroups"] == null)
            //{
            //    CacheManage objCache = new CacheManage();
            //    objCache.RefreshCache();
            //}
            //DataView vResult = new DataView((DataTable)HttpContext.Current.Cache["rightgroups"]);
            //bool isHasAnyTaharGroups = false;
            //string[] GroupsArray = new string[vResult.Count];
            //for (int i = 0; i < vResult.Count; i++)
            //{
            //    if (objAD.CheckUsersInGroup(vResult[i]["PermissionDesc"].ToString().Trim(), UserCN[0]))
            //    {
            //        GroupsArray[i] = vResult[i]["PermissionDesc"].ToString().Trim();
            //        isHasAnyTaharGroups = true;
            //    }

            //}

            //if (!isHasAnyTaharGroups)
            //{
            //    lblMessage.Text = "למשתמש אין הרשאה להיכנס למערכת";
            //    return false;
            //}

            if (DistinguishedName[0].ToLower().IndexOf(Session["UserMosadAD"].ToString().ToLower()) > 0)
            {                                
                inpNewUserFirstName.Text = FirstName; //FirstName[0];
                inpNewUserLastName.Text = LastName; // LastName[0];
                inpNewUserPhonePrefix.SelectedValue = PhonePrefix.Trim().Length > 0 ? PhonePrefix.Trim() : "0";
                inpNewUserPhoneNo.Text = PhoneNo.Trim().Length > 0 ? PhoneNo.Trim() : "";
                inpNewUserRightType.Enabled = true;
                btnCreateUser.Enabled = true;                
            }
            else
            {
                lblMessage.Text = "שם משתמש לא שייך למוסד";               
                btnCreateUser.Enabled = false;
                return false;
            }

            


            //Session["UserFullName"] = DisplayName[0];
            //Session["RightsList"] = BuildUserRightsFromGroups(GroupsArray);
            //Session["UserRightsList"] = BuildUserRights();

            //// add user name to table for first time 
            //DisplayName = objAD.getObjProp("givenName");
            //LastName = objAD.getObjProp("SN");
            //blSecurity objblSecurity = new blSecurity();
            //objblSecurity.AddUser(Session["UserName"].ToString(), DisplayName[0], LastName[0]);
        }
        else
        {
            lblMessage.Text = "שם משתמש שגוי";
            inpNewUserRightType.Enabled = false;
            btnCreateUser.Enabled = false;
            return false;
        }
        return true;
    }
    private string BuildUserRightsFromGroups(string[] Groups)
    {
        //blSecurity objblSecurity = new blSecurity();
        string Result = "";
        for (int i = 0; i < Groups.Length; i++)
        {
            if (Groups[i] != null)
                Result += Result.Length > 0 ? ",'" + Groups[i].Replace("'", "''") + "'" : "'" + Groups[i].Replace("'", "''") + "'";
        }
        if (Result.Length > 0)
        {
            DataTable tblRights = objblSecurity.GetRightByGroups(Result).Tables[0];
            Result = "";
            foreach (DataRow RightRow in tblRights.Rows)
            {
                Result += Result.Length > 0 ? ",'" + RightRow["RightCode"].ToString() + "'" : "'" + RightRow["RightCode"].ToString() + "'";
            }
        }
        return Result;
    }

    protected void lnkUserFullName_Click(object sender, EventArgs e)
    {
        //short GroupType = short.Parse(ViewState["GroupType"].ToString());
        //int TotalPermissionsAllowed = 0;
        //int TotalPermissionsLeft = 0;
        //short PermissionType = 0;

        divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
        LinkButton tmpLinkButton = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;
        int rowIndex = gvr.RowIndex;

        GridViewRow prevGvr = grdUsers.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        MarkGridViewRow(prevGvr, gvr);
        ViewState["gvRowIndex"] = rowIndex;

        string UserName = grdUsers.DataKeys[gvr.RowIndex].Values[0].ToString();
        string UserFullName = grdUsers.DataKeys[gvr.RowIndex].Values[1].ToString();
        ViewState["UserName"] = UserName;
        gvr.BackColor = System.Drawing.Color.Yellow;        

        if (ViewState["UserName"] != null)
        {
            //if (!(UserName.Equals(ViewState["UserName"].ToString())) &&
            //       !(ViewState["UserName"].ToString().Equals("")))
            //{
            //    lblUserFullNameHeader.Text = UserFullName + " - הרשאות";
            //    ViewState["UserFullName"] = UserFullName;
            //    GetUserPermissions(UserName);
            //}
            
            ViewState["UserFullName"] = UserFullName;            
            lblUserFullNameHeader.Text = ViewState["UserFullName"].ToString();
            GetData();
            //RefreshData();
            //GetUserPermissions(UserName);
            //GetUserHistory(UserName);            
            TabMain.ActiveTab = TabPermissions;

            //blSecurity objblSecurity = new blSecurity();            
            //lnkCreateRight.Visible = objblSecurity.IsObjectPermittedForUser(lnkCreateRight.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString())
            //                        && IsAddingPermissionForUserAllowed();                                     
        }

        
    }

    //protected void lnkHistory_Click(object sender, EventArgs e)
    //{
    //    divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
    //    LinkButton tmpLinkButton = (LinkButton)sender;
    //    GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;                                
    //    int rowIndex = gvr.RowIndex;

    //    GridViewRow prevGvr = grdUsers.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
    //    MarkGridViewRow(prevGvr, gvr);        
    //    ViewState["gvRowIndex"] = rowIndex;        

    //    string UserName = grdUsers.DataKeys[gvr.RowIndex].Values[0].ToString();
    //    string UserFullName = grdUsers.DataKeys[gvr.RowIndex].Values[1].ToString();
    //    gvr.BackColor = System.Drawing.Color.Yellow;

    //    if (ViewState["UserName"] != null)
    //    {
    //        //if (!(UserName.Equals(ViewState["UserName"].ToString())) &&
    //        //       !(ViewState["UserName"].ToString().Equals("")))
    //        //{
    //        //    lblUserFullNameHeader.Text = UserFullName + " - היסטוריה";
    //        //    ViewState["UserFullName"] = UserFullName;
    //        //    GetUserHistory(UserName);
    //        //}

    //        //lblUserFullNameHeader.Text = UserFullName + " - היסטוריה";
    //        ViewState["UserFullName"] = UserFullName;
    //        GetUserHistory(UserName);
    //    }
                
    //    ViewState["UserName"] = UserName;        
    //}

    protected void grdPermissions_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //blSecurity objblSecurity = new blSecurity();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowIndex == 0 && ViewState["UserName"] == null)
                ViewState["UserName"] = grdUsers.DataKeys[e.Row.RowIndex].Values["UserName"].ToString();
            
            Label tmpStatus = (Label)e.Row.Cells[2].FindControl("lblStatus");
            LinkButton tmpCancelRight = (LinkButton)e.Row.Cells[4].FindControl("lnkCancelRight");            
            string Status = grdPermissions.DataKeys[e.Row.RowIndex].Values["Status"].ToString();            
            tmpStatus.Text = Status.Replace("1", "פעיל").Replace("2", "מבוטל");
            tmpCancelRight.Visible = int.Parse(Status) == 1 && objblSecurity.IsObjectPermittedForUser(tmpCancelRight.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString());
        }
    }
    protected void grdHistory_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        //blSecurity objblSecurity = new blSecurity();
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if (e.Row.RowIndex == 0 && ViewState["UserName"] == null)
                ViewState["UserName"] = grdUsers.DataKeys[e.Row.RowIndex].Values["UserName"].ToString();
            
            Label tmpStatus = (Label)e.Row.Cells[2].FindControl("lblStatus");                        
            string Status = grdHistory.DataKeys[e.Row.RowIndex].Values["Status"].ToString();            
            tmpStatus.Text = Status.Replace("1", "פעיל").Replace("2", "מבוטל");            
        }
    }

    protected void GridViewlnkCreateRight_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
        LinkButton tmpLinkButton = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;
        int rowIndex = gvr.RowIndex;
        
        GridViewRow prevGvr = grdUsers.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        MarkGridViewRow(prevGvr, gvr);        
        ViewState["gvRowIndex"] = rowIndex;

        string UserName = grdUsers.DataKeys[gvr.RowIndex].Values[0].ToString();
        string UserFullName = grdUsers.DataKeys[gvr.RowIndex].Values[1].ToString();
        string FirstName = UserFullName.Split(' ')[0];
        string LastName = UserFullName.Split(' ')[1];

        ViewState["UserName"] = UserName;        
        ViewState["UserFullName"] = UserFullName;
        ViewState["FirstName"] = FirstName;
        ViewState["LastName"] = LastName;

        GetData();
        //RefreshData();
        
        //GetUserPermissions(ViewState["UserName"].ToString());
        //GetUserHistory(ViewState["UserName"].ToString());



        AjaxControlToolkit.ModalPopupExtender mp = (AjaxControlToolkit.ModalPopupExtender)pnlUpdate.FindControl("mpeCreateUserRight");
        Label lblUserName = (Label)mp.FindControl("inpUserName");
        Label lblFirstName = (Label)mp.FindControl("inpFirstName");
        Label lblLastName = (Label)mp.FindControl("inpLastName");
        lblUserName.Text = UserName;
        lblFirstName.Text = FirstName;
        lblLastName.Text = LastName;

        DataBindRightTypes(UserName);        
        mp.Show();        
    }

    protected void lnkCreateRight_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
        LinkButton tmpLinkButton = (LinkButton)sender;        
        
        string FirstName = ViewState["UserFullName"].ToString().Split(' ')[0];
        string LastName = ViewState["UserFullName"].ToString().Split(' ')[1];
        
        ViewState["FirstName"] = FirstName;
        ViewState["LastName"] = LastName;

        if (int.Parse(ViewState["TotalPermissionsAllowed"].ToString()) == 1 &&
            int.Parse(ViewState["TotalPermissionsLeft"].ToString()) == 1 &&
            short.Parse(ViewState["PermissionType"].ToString()) > 0)
        {
            //blSecurity objblSecurity = new blSecurity();
            objblSecurity.AddUserRight(ViewState["UserName"].ToString(), short.Parse(ViewState["PermissionType"].ToString()), Session["UserName"].ToString(), ""); //FileName);            
            GetData();
            //RefreshData();
        }
        else
        {
            AjaxControlToolkit.ModalPopupExtender mp = (AjaxControlToolkit.ModalPopupExtender)pnlUpdate.FindControl("mpeCreateUserRight");
            Label lblUserName = (Label)mp.FindControl("inpUserName");
            Label lblFirstName = (Label)mp.FindControl("inpFirstName");
            Label lblLastName = (Label)mp.FindControl("inpLastName");
            lblUserName.Text = ViewState["UserName"].ToString();
            lblFirstName.Text = FirstName;
            lblLastName.Text = LastName;

            DataBindRightTypes(ViewState["UserName"].ToString());
            mp.Show();
        }
    }

    protected void lnkResetUser_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
        LinkButton tmpLinkButton = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;
        int rowIndex = gvr.RowIndex;

        GridViewRow prevGvr = grdUsers.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        MarkGridViewRow(prevGvr, gvr);        
        ViewState["gvRowIndex"] = rowIndex;

        string UserName = grdUsers.DataKeys[gvr.RowIndex].Values[0].ToString();
        string UserFullName = grdUsers.DataKeys[gvr.RowIndex].Values[1].ToString();
        string SessionID = grdUsers.DataKeys[gvr.RowIndex].Values[5].ToString();

        ViewState["UserName"] = UserName;

        //blSecurity objblSecurity = new blSecurity();
        objblSecurity.SetSessionInactive(SessionID);

        tmpLinkButton.Attributes["Style"] = "display:none";
        tmpLinkButton.Visible = false;
        
        ViewState["UserFullName"] = UserFullName;

        GetData();
        //RefreshData();
        //GetUserPermissions(ViewState["UserName"].ToString());
        //GetUserHistory(ViewState["UserName"].ToString());        
    }

    protected void lnkCancelRight_Click(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
        LinkButton tmpLinkButton = (LinkButton)sender;
        GridViewRow gvr = (GridViewRow)tmpLinkButton.Parent.Parent;        
        
        int RightId = int.Parse(grdPermissions.DataKeys[gvr.RowIndex].Values[0].ToString());

        ViewState["RightId"] = RightId;

        if (Session["TaharSystemCode"] == null)
            Session["TaharSystemCode"] = 1;
        string SystemGroupName;
        switch (Session["TaharSystemCode"].ToString())
        {
            case "1":
                SystemGroupName = System.Configuration.ConfigurationManager.AppSettings["MainTaharUserADGroup"];
                break;
            case "2":
                SystemGroupName = System.Configuration.ConfigurationManager.AppSettings["MainFDUserADGroup"];
                break;
            default:
                SystemGroupName = System.Configuration.ConfigurationManager.AppSettings["MainTaharUserADGroup"];
                break;
        }

        try
        {
            //blSecurity objblSecurity = new blSecurity();
            objblSecurity.CancelUserRight(RightId);            
            tmpLinkButton.Attributes["Style"] = "display:none";
            tmpLinkButton.Visible = false;

            ADClalit.ADConnect objUser = new ADClalit.ADConnect();


            objUser.RemoveUserFromGroup(ViewState["UserName"].ToString(), SystemGroupName, Session["UserMosadLogin"].ToString());

           
            //RefreshData();
            //GetUserPermissions(ViewState["UserName"].ToString());
            //GetUserHistory(ViewState["UserName"].ToString());
            //GetData();
        }
        catch(Exception ex)
        {
        }
        GetData();
    }

    private string FileUpload()
    {
        string FileName = "";
        string DirPath = ConfigurationManager.AppSettings["UserAttachmentsDir"] + "User_" + inpNewUserName + "\\Right" + ViewState["RightId"].ToString();
        if (!Directory.Exists(DirPath))
            Directory.CreateDirectory(DirPath);

        FileName = DirPath + "\\" + uldAttachment.FileName;
        try
        {
            uldAttachment.SaveAs(FileName);
            FileName = "\\Right" + ViewState["RightId"].ToString() + "\\" + uldAttachment.FileName;
        }
        catch
        {
            FileName = "";
        }

        return FileName;
    }

    protected void btnClearNewUser_Click(object sender, EventArgs e)
    {
        ClearFields();    
       
    }
   
    protected void btnCreateUserRight_Click(object sender, EventArgs e)
    {
        //blSecurity objblSecurity = new blSecurity();        

        //if (FieldValidate())
        //{
        //    string FileName = FileUpload();
        //    if (FileName.Length > 0)
        //    {        
        objblSecurity.AddUserRight(inpUserName.Text, short.Parse(inpUserRightType.SelectedValue), Session["UserName"].ToString(), ""); //FileName);
        mpeCreateUserRight.Hide();

        GetData();
        //RefreshData();
        //GetUserPermissions(ViewState["UserName"].ToString());
        //GetUserHistory(ViewState["UserName"].ToString());
        //GetData();
        //lnkCreateRight.Visible = objblSecurity.IsObjectPermittedForUser(lnkCreateRight.ID, Page.GetType().Name.Split('_')[1], Session["UserName"].ToString())
        //                            && IsAddingPermissionForUserAllowed();

        //}
        //else
        //{
        //    lblMessage.Text = "הראה תקלה בצירוף מסמך .אנא נסה שוב";
        //    divMessage.Visible = true;
        //    mpeCreateUser.Show();
        //}
        //}
        //else
        //{
        //    mpeCreateUser.Show();            
        //}
    }

    protected void btnExitUserRight_Click(object sender, EventArgs e)
    {
        mpeCreateUserRight.Hide();        
    }
    protected void btnPaging_Click(object sender, EventArgs e)
    {
        int CurrentPage = int.Parse(hidPageCode.Value);
        if (CurrentPage < 0)
            grdUsers.PageIndex = 0;
        else if (CurrentPage > int.Parse(ViewState["TotalPageQty"].ToString()))
            grdUsers.PageIndex = int.Parse(ViewState["TotalPageQty"].ToString()) - int.Parse(ViewState["PagesinList"].ToString());
        else
        {
            if (grdUsers.PageIndex - CurrentPage == int.Parse(ViewState["PagesinList"].ToString())) //change page 
                grdUsers.PageIndex--;
            else
                grdUsers.PageIndex = CurrentPage;
        }

        SetDataOnPage();
    }

    private void MarkGridViewRow(GridViewRow CurrentMarkedGvr, GridViewRow NextMarkedGvr)
    {        
        CurrentMarkedGvr.BackColor = CurrentMarkedGvr.RowIndex % 2 == 0 ? System.Drawing.Color.White : System.Drawing.ColorTranslator.FromHtml("#d1dbf3");
        NextMarkedGvr.BackColor = System.Drawing.Color.Yellow;
    }
    private bool FieldValidate()
    {

        lblMessage.Text = "";

        FileUpload Attachment = (FileUpload)uldAttachment;

        if (Attachment.PostedFile == null)
        {
            lblMessage.Text += lblMessage.Text.Length > 0 ? "<br>" : "";
            lblMessage.Text += "אנא בחר/י מסמך לצירוף";
        }
        if (lblMessage.Text.Length > 0)
        {
            divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:inline;";            
            return false;
        }

        return true;
    }
    private bool IsAddingPermissionForUserAllowed()
    {
        short GroupType = short.Parse(ViewState["GroupType"].ToString());
        int TotalPermissionsAllowed = 0;
        int TotalPermissionsLeft = 0;
        short PermissionType = 0;

        //blSecurity objblSecurity = new blSecurity();
        DataTable dtPermissionsForAddition = objblSecurity.GetUserPermissionsForAddition(Session["UserName"].ToString(), ViewState["UserName"].ToString(), GroupType).Tables[0];
        TotalPermissionsAllowed = int.Parse(dtPermissionsForAddition.Rows[0]["TotalPermissionsAllowed"].ToString());
        TotalPermissionsLeft = int.Parse(dtPermissionsForAddition.Rows[0]["TotalPermissionsLeft"].ToString());
        PermissionType = short.Parse(dtPermissionsForAddition.Rows[0]["PermissionType"].ToString());

        ViewState["TotalPermissionsAllowed"] = TotalPermissionsAllowed;
        ViewState["TotalPermissionsLeft"] = TotalPermissionsLeft;
        ViewState["PermissionType"] = PermissionType;

        return TotalPermissionsAllowed > 0 && TotalPermissionsLeft > 0;
    }
    protected void grdUsers_RowCreated(object sender, GridViewRowEventArgs e)
    {
        int rowIndex = e.Row.RowIndex;
        
        GridViewRow prevGvr = grdUsers.Rows[int.Parse(ViewState["gvRowIndex"].ToString())];
        GridViewRow newGvr = grdUsers.Rows[rowIndex];        

        MarkGridViewRow(prevGvr, newGvr);
        ViewState["gvRowIndex"] = rowIndex;
    }
    protected void inpUserRightType_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (int.Parse(inpUserRightType.SelectedValue) > 0)
        {
            btnCreateUserRight.Enabled = true;
            mpeCreateUserRight.Show();
        }
    }
    protected void inpViewType_SelectedIndexChanged(object sender, EventArgs e)
    {
        divMessage.Attributes["style"] = "position:absolute;top:150px;left:325px;display:none;";
        ViewState["UserName"] = null;
        ViewState["UserFullName"] = null;
        GetData();
    }
}
