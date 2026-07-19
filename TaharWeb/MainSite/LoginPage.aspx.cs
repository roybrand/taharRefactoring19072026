using System;
using System.Collections;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Windows.Interop;
using System.Xml.Linq;
using ADClalit;
using BLLibrary;
using DALLibrary;
using Tahar.Utilities.LoginManagment;
using TIBCO.EMS;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;


public partial class MainSite_LoginPage : System.Web.UI.Page
{


    protected void Page_Load(object sender, EventArgs e)
    {

        if (!IsPostBack)
        {
            SessionInit();
            if (User.Identity.IsAuthenticated)
            {
                SetUserDomain();
                FormInit();
                Session["ReturnFromClaimForm"] = null;
            }
            SetCaptchaText();
            if (isDevMzan())//הזנת סיסמא דיפולטיבית פונק' עזר עבור מיכל זנזורי
            {
                string pass = getPassForMzan();
                txtPass.Attributes["value"] = pass;
            }


        }
    }
    #region הפונק' הבאות הן פונק' עזר פיתוח - מיכל זנזורי
    private bool isDevMzan()
    {
        string site = ConfigurationManager.AppSettings["site"];
        bool isDev  = site.IndexOf("localhost") > 0;
        bool isTest = site.Contains("taharwebtest.clalit.org.il");
        return (isDev || isTest) && getPassForMzan() != "";
    }

    private string getPassForMzan()
    {
        Log("Environment.UserName: " + Environment.UserName);
        if (User.Identity.Name.ToLower()!= @"clalit\michalzan")//Environment.MachineName == "VDICTXDEV109" ||
            return "";
        string filePath = @"\\clalit\dfs$\USERS\michalzan\systemPMzan456234.txt";
        if (!File.Exists(filePath))
            return "";

        using (var reader = new StreamReader(filePath))
        {
            return reader.ReadLine();
        }        
    }

    private static void insertLog(string msg)
    {
        StackTrace stackTrace = new StackTrace();
        LoggerMessage loggerMessage = new LoggerMessage();
        loggerMessage.ServiceCode = "";
        loggerMessage.ServiceUrl = "loginPage";
        loggerMessage.Sourse = stackTrace.GetFrame(0).GetMethod().DeclaringType.FullName + "." + stackTrace.GetFrame(1).GetMethod().Name;
        loggerMessage.TZNumber = 0;
        loggerMessage.Request = msg;
        int logId = new LogUtility().InsertLog(loggerMessage);
    }

    private static void Log(string msg)
    {
        insertLog(msg);
    }
    #endregion ///////////////////////////////////////////////

    private void SetCaptchaText()
    {
        Random oRandom = new Random();
        int iNumber = oRandom.Next(100000, 999999);
        Session["Captcha"] = iNumber.ToString();
    }
    private void SetUserDomain()
    {
        txtUserName.Text = User.Identity.Name;
        //   Session["UserDomain"] = UserProps[0];
        //    Session["UserName"] = UserProps[1]; 

    }
    private void GetLastUserLogin()
    {

    }
    private void CreateSessionLog()
    {
        blSecurity objSec = new blSecurity();
        string ClientInfo = "Screen Resolution: " + ScreenResolution.Value + " ; Client Info: " + Request.UserAgent;
        objSec.OpenNewSession(Session.SessionID, Request.UserHostAddress, Session["UserName"].ToString(), ClientInfo);
        Session["ClientIP"] = Request.UserHostAddress;
    }
    private void FormInit()
    {
        trMahoz.Visible = false;
        trSystem.Visible = false;
        btnEnterAfterPass.Visible = false;
        //Session["BadLoginsCountLimit"] = ConfigurationManager.AppSettings["BadLoginsCountLimit"];
        //Session["BadLoginsCount"] = 0;

        txtPass.Focus();
    }
    private void GetUserUnits()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblUnitsForUser = objblSysTablesGeneral.GetUnitForUser(Session["UserName"].ToString()).Tables[0];
        ViewState["UnitsUser"] = tblUnitsForUser;

        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCasheManage.GetUnits();
        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);


        if (tblUnitsForUser.Rows.Count > 0)
        {
            if (tblUnitsForUser.Rows.Count == 1)
            {
                Session["UserMosad"] = tblUnitsForUser.Rows[0]["UnitCode"].ToString();
                Session["UserMosadForDemo"] = tblUnitsForUser.Rows[0]["UnitCodeDemography"].ToString();
                Session["MosadType"] = tblUnitsForUser.Rows[0]["MahozOrBeitHolim"].ToString();
                Session["isLogicalMosad"] = tblUnitsForUser.Rows[0]["isLogicalMosad"].ToString();
                Session["PrintPaymentForDTM"] = tblUnitsForUser.Rows[0]["PrintPaymentForDTM"].ToString();
                Session["UserMosadAD"] = tblUnitsForUser.Rows[0]["MosadAD"].ToString();
                Session["UserMosadLogin"] = tblUnitsForUser.Rows[0]["MosadLogin"].ToString();
                Session["ChameleonHospID"] = tblUnitsForUser.Rows[0]["ChameleonHospID"].ToString();
                Session["HospBLCode"] = tblUnitsForUser.Rows[0]["HospBLCode"].ToString();

                SetMosadGlobalParams();
                if (sltSystems.Items.Count == 1)
                    Response.Redirect(Session["DefaultPage"].ToString());
            }
            else
            {
                sltUnits.DataSource = tblUnitsForUser;
                sltUnits.DataBind();
                trMahoz.Visible = true;
                trUserName.Visible = false;
                btnEnterAfterPass.Visible = true;
                BtnEnter.Attributes["style"] = "display:none";
                trUserPass.Visible = false;
                if (isDevMzan()) //בחירת מכון מור ודילוג למערכת - עזר פיתוח למיכל זנזורי
                {
                    var targetValue = Convert.ToString(860000, System.Globalization.CultureInfo.InvariantCulture).Trim();

                    // 3) בדיקה אם הערך קיים, ורק אז בחירה
                    var li = sltUnits.Items.FindByValue(targetValue);
                    if (li != null)
                    {
                        sltUnits.ClearSelection();
                        li.Selected = true;                    // או: sltUnits.SelectedValue = targetValue;
                    }
                    this.btnEnterAfterPass_Click(null, null);
                }
            }
        }
        else
        {
            lblError.Text = "משתמש לא משויך למוסד כלשהו במערכת";
        }

    }
    protected void BtnEnter_Click(object sender, EventArgs e)
    {
        blSecurity objSec = new blSecurity();
        string userName = txtUserName.Text.Trim();
        lblError.Text = "";
        //if (LoginAttemptTracker.IsBlocked(userName) && !trCapchaCode.Visible)
        //{
        //    lblError.Text = "עברת מספר כשלונות המותר לכניסה. יש להקיש קוד אבטחה";
        //    trCapchaCode.Visible = true;
        //    trCapchaimg.Visible = true;
        //    return;
        //}
        bool requiresCaptcha = trCapchaCode.Visible; // LoginAttemptTracker.NeedsCaptcha(userName);
        // this code is in CheckUser()
        //if (requiresCaptcha)
        //{
        //    string correctCaptcha = Session["CaptchaCode"] as string;
        //    if (captchaInput != correctCaptcha)
        //    {
        //        lblMsg.Text = "Incorrect CAPTCHA.";
        //        GenerateAndStoreCaptcha(); // regenerate new CAPTCHA
        //        return;
        //    }
        //}


        if (CheckUser())
        {
       
            // logged in OK !
            //Session["BadLoginsCount"] = objSec.GetUserLoginFailures(Session["UserName"].ToString());
            Session["LastUserLogin"] = objSec.GetLastUserLogin(Session.SessionID, Session["UserName"].ToString());
            Session["LastUserLogin"] = Session["LastUserLogin"] == null ? DateTime.Now.ToString("dd/MM/yyyy HH:mm") : Session["LastUserLogin"];

            Session["LoginMessage"] = "שלום " + Session["UserFullName"].ToString() + "," + "<br/>" + "כניסתך האחרונה בתאריך " + Session["LastUserLogin"];
            int attepts= LoginAttemptTracker.getAttemptsInfo(userName);
            if (attepts > 0)
                Session["LoginMessage"] += "<br/>" + "מספר כשלונות כניסה למערכת לפני הכניסה הנוכחית הוא " + attepts.ToString();

            CreateSessionLog();
            objSec.ResetUserLoginFailures(Session["UserName"].ToString()); // not in use
            //Session["BadLoginsCount"] = 0;
            LoginAttemptTracker.ResetAttempts(userName);
            Session["DisplayLoginMessage"] = 1;
            GetUserUnits();
            // no need more Capcha
            trCapchaCode.Visible = false;
            trCapchaimg.Visible = false;
        }
        else
        {
            // found user, but not password - incorrect password
            if (bool.Parse(ViewState["IsUserExist"].ToString()))
            {
                LoginAttemptTracker.RegisterFailure(userName);
                lblBadLogins.Text = "";
                lblBadLogins.Visible = false;
                objSec.SetUserLoginFailureToLog(Session["UserName"].ToString());
                //int BadLogins = 0;
                //try
                //{
                //    BadLogins = int.Parse(Session["BadLoginsCount"].ToString());
                //}
                //catch { }

                if (LoginAttemptTracker.NeedsCaptcha(userName))
                {
                    lblError.Text = "עברת מספר כשלונות המותר לכניסה. יש להקיש קוד אבטחה";
                    trCapchaCode.Visible = true;
                    trCapchaimg.Visible = true;
                    
                }

                //Session["BadLoginsCount"] = ++BadLogins;

                //if (Session["BadLoginsCountLimit"] != null && int.Parse(Session["BadLoginsCount"].ToString()) >= int.Parse(Session["BadLoginsCountLimit"].ToString()))
                //{
                //    lblError.Text = lblError.Text.Length > 0 ? lblError.Text : "עברת מספר כשלונות המותר לכניסה. יש להקיש קוד אבטחה";
                //    trCapchaCode.Visible = true;
                //    trCapchaimg.Visible = true;
                //}
            }
        }
        SetCaptchaText();
    }

    private bool CheckUser()
    {
        if (trCapchaCode.Visible)
        {
            if (Session["Captcha"].ToString() != txtCapcha.Text.Trim())
            {
                lblError.Text = "הזנת קוד אבטחה שגוי";
                txtPass.Focus();
                return false;
            }
            txtCapcha.Text = "";
        }

        if (txtUserName.Text.Trim().Length == 0 || txtPass.Text.Trim().Length == 0)
        {
            lblError.Text = "אנא הזן שם משתמש וסיסמא";
            return false;
        }
        else
        {

            ResetDomain();

            Session["UserPass"] = Utils.Base64Encoding(txtPass.Text);
            ADConnect objAD;
            blSecurity objSecurity;


            string[] DisplayName;
            string[] userMail;
            string[] LastName;
            string[] UserCN;
            string[] telephoneNumber;

            bool IsUserExist = false;
            objSecurity = new blSecurity();
            try
            {
                objAD = new ADConnect(Session["UserDomain"].ToString(), Session["UserName"].ToString(), "user", Session["UserDomain"].ToString() + "\\" + Session["UserName"].ToString(), txtPass.Text);
                string[,] test = objAD.GetAllContainerProps();



                ViewState["IsUserExist"] = objSecurity.IsUserExist(Session["UserName"].ToString(), 0);
            }
            catch (Exception ex)
            {
                objAD = null;
                ViewState["IsUserExist"] = objSecurity.IsUserExist(Session["UserName"].ToString(), 0);
                // lblError.Text =
            }
            if (objAD != null && objAD.strError.Trim().Length == 0 && bool.Parse(ViewState["IsUserExist"].ToString()))
            {
                // GroupsArray = objAD.getUserGroups(objAD.getObjProp("memberof"));
                DisplayName = objAD.getObjProp("displayname");
                userMail = objAD.getObjProp("mail");
                UserCN = objAD.getObjProp("cn");
                telephoneNumber = objAD.getObjProp("telephoneNumber");
                Session["UserMail"] = userMail != null ? userMail[0] : null;


                if (HttpContext.Current.Cache["rightgroups"] == null)
                {
                    CacheManage objCache = new CacheManage();
                    objCache.RefreshCache();
                }
                DataView vResult = new DataView((DataTable)HttpContext.Current.Cache["rightgroups"]);
                bool isHasAnyTaharGroups = false;
                string[] GroupsArray = new string[vResult.Count];
                if (Session["UserDomain"].ToString().ToLower().IndexOf("mor") == -1)  // not mahon Mor
                {
                    for (int i = 0; i < vResult.Count; i++)
                    {
                        if (objAD.CheckUsersInGroup(vResult[i]["PermissionDesc"].ToString().Trim(), UserCN[0]))
                        {
                            GroupsArray[i] = vResult[i]["PermissionDesc"].ToString().Trim();
                            isHasAnyTaharGroups = true;
                            //if (vResult[i]["PermissionDesc"].ToString().Trim().ToLower().Equals("firstdepartusergroup"))
                            //    Session["TaharSystemCode"] = 2;
                            //else
                            //    Session["TaharSystemCode"] = 1; 

                        }
                    }

                    if (!isHasAnyTaharGroups)
                    {
                        lblError.Text = "למשתמש אין הרשאה להיכנס למערכת";
                        return false;
                    }
                }
                else
                {
                    GroupsArray[0] = "TaharSuperUserGroup";    // for mahon Mor only 
                }
                Session["UserFullName"] = DisplayName[0];
                Session["UserLetterName"] = "";
                Session["RightsList"] = BuildUserRightsFromGroups(GroupsArray);
                /// Session["UserRightsList"] = BuildUserRights(); 17.02.22  canceled for mutliple system working for user moved to new method 
                /// 
                SetSystemsCombo();  // for multiple system mode

                //if (Session["UserRightsList"].ToString().Equals(""))
                if (ViewState["UserSystemList"] == null)
                {
                    lblError.Text = "המשתמש אינו משתמש פעיל";
                    return false;
                }

                if (sltSystems.Items.Count > 1)
                    trSystem.Visible = true;
                else
                {
                    Session["TaharSystemCode"] = sltSystems.SelectedValue;
                    Session["UserRightsList"] = BuildUserRights();

                }

                // add user name to table for first time 
                DisplayName = objAD.getObjProp("givenName");
                LastName = objAD.getObjProp("SN");
                blSecurity objblSecurity = new blSecurity();
                objblSecurity.AddUser(Session["UserName"].ToString(), DisplayName[0], LastName[0], telephoneNumber[0]);
                DataView vUsers = new DataView(objblSecurity.GetAllUsers().Tables[0]);
                vUsers.RowFilter = "username='" + Session["UserName"].ToString() + "'";
                if (vUsers.Count > 0)
                    Session["UserLetterName"] = vUsers[0]["UserFullName"].ToString() + "<br/>" + vUsers[0]["PhoneNo"].ToString();
                else
                    Session["UserLetterName"] = Session["UserFullName"];
            }
            else
            {
                if (objAD == null)
                    lblError.Text = "שם משתמש או סיסמא שגוים";
                else
                    if (objAD.strError.Trim().Length > 0 || !(bool.Parse(ViewState["IsUserExist"].ToString())))
                    lblError.Text = "משתמש לא קיים";

                lblBadLogins.Visible = false;
              
                return false;

            }

            blSecurity objSec = new blSecurity();

            // 22/7/2025 : this makes problems sometimes
            // suggestion : to remove this code
            // Test : removed this code
            //if (objSec.IsUserAlreadyLoggedIn(Session["UserName"].ToString()))
            //{
            //    lblError.Text = "משתמש זה כבר מחובר למערכת";
            //    return false;
            //}
            return Session["RightsList"].ToString().Trim().Length > 0;
        }
    }


    private string BuildUserRightsFromGroups(string[] Groups)
    {
        blSecurity objblSecurity = new blSecurity();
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

    private string BuildUserRights()
    {
        blSecurity objblSecurity = new blSecurity();
        int SystemCode = 0;
        int.TryParse(Session["TaharSystemCode"].ToString(), out SystemCode);
        if (SystemCode == 0)
            SystemCode = 1;
        if (Session["UserName"] == null)
            Response.Redirect("LoginPage.aspx");

        DataTable dtUserRights = objblSecurity.GetUserRights(Session["UserName"].ToString(), SystemCode).Tables[0];
       
        string Result = "";

        if (dtUserRights.Rows.Count > 0)
        {
            Session["DefaultPage"] = objblSecurity.GetUserDefaultPage(Session["UserName"].ToString(), SystemCode);            

                foreach (DataRow row in dtUserRights.Rows)
            {
                if (row != null)
                    Result += Result.Length > 0 ? ",'" + row["RightCode"] + "'" : "'" + row["RightCode"] + "'";
            }

            if (Result == "" || Result == null)
                Result = "'AllowExit'";
        }

        return Result;
    }

    protected void ResetDomain()
    {
        char[] delimeter = new char[1] { '\\' };
        string[] UserProps = User.Identity.Name.Split(delimeter);
        string[] NewUserProps = txtUserName.Text.Split(delimeter);
        if (NewUserProps.Length > 1)    // with domain 
        {
            Session["UserDomain"] = NewUserProps[0];
            Session["UserName"] = NewUserProps[1];
        }
        else
        {
            Session["UserDomain"] = UserProps[0];
            Session["UserName"] = NewUserProps[0];
        }
    }
    protected void btnEnterAfterPass_Click(object sender, EventArgs e)
    {
        
        
        
        
        if (sltSystems.Items.Count > 1)
        {
            Session["TaharSystemCode"] = sltSystems.SelectedValue;
            Session["UserRightsList"] = BuildUserRights();
        }

        if (sltUnits.SelectedIndex > -1)
        {


            DataTable tblUnitsForUser = (DataTable)ViewState["UnitsUser"];
            DataRow[] Row = tblUnitsForUser.Select("UnitCode=" + sltUnits.SelectedValue);
            if (Row.Length > 0)
            {
                Session["UserMosad"] = Row[0]["UnitCode"].ToString();
                Session["UserMosadForDemo"] = Row[0]["UnitCodeDemography"].ToString();
                Session["MosadType"] = Row[0]["MahozOrBeitHolim"].ToString();
                Session["isLogicalMosad"] = Row[0]["isLogicalMosad"].ToString();
                Session["PrintPaymentForDTM"] = Row[0]["PrintPaymentForDTM"].ToString();
                Session["UserMosadAD"] = Row[0]["MosadAD"].ToString();
                Session["UserMosadLogin"] = Row[0]["MosadLogin"].ToString();
                Session["ChameleonHospID"] = Row[0]["ChameleonHospID"].ToString();
                Session["HospBLCode"] = Row[0]["HospBLCode"].ToString();
                SetMosadGlobalParams();
            }


        }
        if (Session["TaharSystemCode"] != null && Session["UserMosad"] != null &&
        Session["TaharSystemCode"].ToString() == "2" && Session["UserMosad"].ToString() == "860000")
        {
            string script = "var modal = document.createElement('div');" +
                            "modal.innerHTML = '<div style=\"position: fixed; top: 0; left: 0; width: 100%; height: 100%; background-color: rgba(0, 0, 0, 0.7); display: flex; justify-content: center; align-items: center;\">' + " +
                            "'<div style=\"background-color: #fff; padding: 20px; border-radius: 5px; box-shadow: 0 4px 8px rgba(0, 0, 0, 0.2); text-align: center;\">' + " +
                            "'<p>  מכון מור לא קיים במחלקה ראשונה נא בחר מוסד אחר</p>' + " +
                            "'<button onclick=\"document.body.removeChild(modal);\">סגור</button>' + " +
                            "'</div></div>';" +
                            "document.body.appendChild(modal);";

            ScriptManager.RegisterStartupScript(this, GetType(), "ShowModal", script, true);
        }
        else
        {
            ////עזר פיתוח Mzan
            //if (isDevMzan())//רדירקט לדף הרצוי - פונק' עזר עבור מיכל זנזורי
            //{
            //    Session["DefaultPage"] = "PDFListManage.aspx";
            //    Response.Redirect("PDFListManage.aspx", false);                
            //    return;
            //}
            //else
            ////////////////////////////////
            if (Session["DefaultPage"] != null)
                    Response.Redirect(Session["DefaultPage"].ToString(), false);
        }
    }

    private void SetMosadGlobalParams()
    {
        CacheManage objCasheManage = new CacheManage();
        if (HttpContext.Current.Cache["mosdot"] == null)
            objCasheManage.GetUnits();
        DataView vMosdot = new DataView((DataTable)HttpContext.Current.Cache["mosdot"]);

        vMosdot.RowFilter = "Mosad=" + Session["UserMosad"].ToString();
        if (vMosdot.Count > 0)
        {
            Session["isAutoStatusWin"] = vMosdot[0]["isAutoStatusView"].ToString();
        }
    }
    private void SetSystemsCombo()
    {
        blSysTablesGeneral objblSysTablesGeneral = new blSysTablesGeneral();
        DataTable tblSystemsForUser = objblSysTablesGeneral.GetSystemsForUser(Session["UserName"].ToString()).Tables[0];
        if (tblSystemsForUser.Rows.Count > 0)
        {
            ViewState["UserSystemList"] = tblSystemsForUser;
            sltSystems.DataSource = ViewState["UserSystemList"];
            sltSystems.DataBind();            
        }
        else
            ViewState["UserSystemList"] = null;


    }

    private void SessionInit()
    {
        Session["RightsList"] = "'none'";
        Session["UserRightsList"] = "'none'";
        Session["UserName"] = "";
        Session["UserDomain"] = "";
        Session["UserPass"] = "";
        Session["UserMosad"] = 0;
        Session["UserMosadForDemo"] = 0;
        Session["UserFullName"] = "";
        Session["isCreateDTM"] = 0;
        Session["CurrentPaymentid"] = 0;
        Session["CurrentDTMCode"] = 0;
        Session["CurrentAutoCloseDTM"] = 0;
        Session["isAutoStatusWin"] = 1;
        // Session["isFirstDepGroup"] = 0;
        Session["TaharSystemCode"] = 1;

    }

}
