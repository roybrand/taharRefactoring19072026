using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ADClalit;
using DALLibrary;
using BLLibrary;
using System.Data;
using System.Data.SqlClient;

public partial class UnlockUser : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (User.Identity.IsAuthenticated)
            {
                SetUserDomain();
                FormInit();
            }
            SetCaptchaText();
        }
    }
    private void SetCaptchaText()
    {
        Random oRandom = new Random();
        int iNumber = oRandom.Next(100000, 999999);
        Session["Captcha"] = iNumber.ToString();
    }
    private void SetUserDomain()
    {
        txtUserName.Text = User.Identity.Name;
      
    }
   
    private void FormInit()
    {
        txtPass.Focus();
    }

    protected void BtnEnter_Click(object sender, EventArgs e)
    {
        lblError.Text = "";
        if (inpFailerBeforLock.Text.Trim().Length == 0)
        {
            lblError.Text = "יש להזין תאור קצר של פעולות אחרונות במערכת לפני תעופה ונעילה ";
        }
        else
        if (CheckUser())
        {
            UnlockUserSession();
            Session.Abandon();
            Response.Redirect("mainsite/loginpage.aspx");
        }
        SetCaptchaText();
    }
    private void UnlockUserSession()
    {
        DBConnect  objConnect = new DBConnect();
        SqlCommand cmd = new SqlCommand("spUnlockUserSession", objConnect.GetConn());
        cmd.CommandType = CommandType.StoredProcedure;

        cmd.Parameters.Add("@UserName", SqlDbType.VarChar);
        cmd.Parameters[cmd.Parameters.Count - 1].Value = Session["UserName"].ToString();
        cmd.Parameters.Add("@ActionBeforeLock", SqlDbType.VarChar);
        cmd.Parameters[cmd.Parameters.Count - 1].Value = inpFailerBeforLock.Text;
        objConnect.ExecuteNonQuery(cmd);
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
            ADConnect objAD;
            blSecurity objSecurity;

            string RightsList = "";
            string[] DisplayName;
           
            string[] UserCN;
            objSecurity = new blSecurity();
            try
            {
                objAD = new ADConnect(Session["UserDomain"].ToString(), Session["UserName"].ToString(), "user", Session["UserDomain"].ToString() + "\\" + Session["UserName"].ToString(), txtPass.Text);
                string[,] test = objAD.GetAllContainerProps();



                ViewState["IsUserExist"] = objSecurity.IsUserExist(Session["UserName"].ToString(), 0);
            }
            catch
            {
                objAD = null;
                ViewState["IsUserExist"] = objSecurity.IsUserExist(Session["UserName"].ToString(), 0);
            }
            if (objAD != null && objAD.strError.Trim().Length == 0 && bool.Parse(ViewState["IsUserExist"].ToString()))
            {
                DisplayName = objAD.getObjProp("displayname");
                UserCN = objAD.getObjProp("cn");
               
                if (HttpContext.Current.Cache["rightgroups"] == null)
                {
                    CacheManage objCache = new CacheManage();
                    objCache.RefreshCache();
                }
                DataView vResult = new DataView((DataTable)HttpContext.Current.Cache["rightgroups"]);
                bool isHasAnyTaharGroups = false;
                string[] GroupsArray = new string[vResult.Count];
                for (int i = 0; i < vResult.Count; i++)
                {
                    if (objAD.CheckUsersInGroup(vResult[i]["PermissionDesc"].ToString().Trim(), UserCN[0]))
                    {
                        GroupsArray[i] = vResult[i]["PermissionDesc"].ToString().Trim();
                        isHasAnyTaharGroups = true;
                    }
                }

                if (!isHasAnyTaharGroups)
                {
                    lblError.Text = "למשתמש אין הרשאה להיכנס למערכת";
                    return false;
                }

                RightsList = BuildUserRightsFromGroups(GroupsArray);
                if (BuildUserRights().ToString().Equals(""))
                {
                    lblError.Text = "המשתמש אינו משתמש פעיל";
                    return false;
                }

              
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

            return RightsList.Trim().Length > 0;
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
        if(Session["TaharSystemCode"]!=null)
             int.TryParse(Session["TaharSystemCode"].ToString(), out SystemCode);
        if (SystemCode == 0)
            SystemCode = 1;
        DataTable dtUserRights = objblSecurity.GetUserRights(Session["UserName"].ToString(), SystemCode).Tables[0];
        string Result = "";

        if (dtUserRights.Rows.Count > 0)
        {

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
   
}