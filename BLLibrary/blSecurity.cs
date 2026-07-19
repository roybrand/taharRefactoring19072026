using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;

namespace BLLibrary
{
    public class blSecurity
    {
        public static dlSecurity.QueryParams [] objQueryParams;

        public static dlSecurity.AdvancedParams[] objAdvancedParams;
      
        public static dsTbl_Users Tbl_UsersDS = new dsTbl_Users();
        public static dsTbl_Users.Tbl_UsersDataTable Tbl_UsersTable = new dsTbl_Users.Tbl_UsersDataTable();
        public static dsTbl_Users.Tbl_UsersRow Tbl_UsersRow = Tbl_UsersTable.NewTbl_UsersRow();

        private dlSecurity objSecurity;
        public blSecurity()
        {
            objSecurity = new dlSecurity();
        }

        #region Tbl_SugPermission Manage
        public DataSet GetPermissionTypes()
        {
            return objSecurity.GetPermissionTypes();
        }
        public void AddPermissionType(int PermissionCode, string PermissionDesc)
        {
            objSecurity.AddPermissionType(PermissionCode, PermissionDesc);
        }
        public void DeletePermissionType(int PermissionCode)
        {
            objSecurity.DeletePermissionType(PermissionCode);
        }
        public void UpdatePermissionType(int PermissionCode, string PermissionDesc)
        {
            objSecurity.UpdatePermissionType(PermissionCode, PermissionDesc);
        }
        #endregion

        #region Tbl_SugUserRights Manage
        public DataSet GetUSerRights()
        {
            return objSecurity.GetUserRights();
        }
        public void AddUserRight(string RightCode, string RightDesc)
        {
            objSecurity.AddUserRight(RightCode, RightDesc);
        }
        public void DeleteUserRight(string RightCode)
        {
            objSecurity.DeleteUserRight(RightCode);
        }
        public void UpdateUserRight(string RightCode, string RightDesc)
        {
            objSecurity.UpdateUserRight(RightCode, RightDesc);
        }

        public DataSet GetRightsForPermission(int PermissionType)
        {
            return objSecurity.GetRightsForPermission(PermissionType);
        }

        public void DeleteRightForPermission(int PermissionType, string[] RightsList)
        {
            objSecurity.DeleteRightForPermission(PermissionType, RightsList);
        }
        public void AddRightForPermission(int PermissionType, string[] RightsList)
        {
            objSecurity.AddRightForPermission(PermissionType, RightsList);
        }

        public DataSet GetRightByGroups(string GroupFilter)
        {
            return objSecurity.GetRightByGroups(GroupFilter);
        }
        #endregion

        #region Tbl_Users Manage

        public bool IsUserExist(string UserName, int Mosad)
        {
            return objSecurity.IsUserExist(UserName, Mosad);
        }

        public DataSet GetAllUsers()
        {
            return objSecurity.GetAllUsers();
        }
        public void AddUser(string UserName, string FirstName, string LastName, string PhoneNo)
        {
            objSecurity.AddUser(UserName, FirstName, LastName, PhoneNo);
        }
        //public DataSet GetUserProps(string UserName)
        //{
        //    return objSecurity.GetUserProps(UserName);
        //}
        //
        //public void DeleteUser(string UserName)
        //{
        //    objSecurity.DeleteUser(UserName);
        //}
        //public void UpdateUser(dsTbl_Users.Tbl_UsersRow tmpRow)
        //{
        //    objSecurity.UpdateUser(tmpRow);
        //}
        public DataSet GetAllLoggedUsers(int Mosad)
        {
            return objSecurity.GetAllLoggedUsers(Mosad);
        }

        public DataSet GetUserRights(string UserName, int SystemCode)
        {
            return objSecurity.GetUserRights(UserName,  SystemCode);
        }

        public bool IsObjectPermittedForUser(string ObjectName, string PageName, string UserName)
        {
            return objSecurity.IsObjectPermittedForUser(ObjectName, PageName, UserName,"");
        }

        public bool IsObjectPermittedForUser(string ObjectName, string PageName, string UserName, string RightCode)
        {
            return objSecurity.IsObjectPermittedForUser(ObjectName, PageName, UserName, RightCode);
        }

        public DataSet GetAllMosadUsers(int Mosad, short Status,int TaharSystemCode)
        {
            return objSecurity.GetAllMosadUsers(Mosad, Status, TaharSystemCode);
        }

        public DataSet GetUserPermissions(string UserName)
        {
            return objSecurity.GetUserPermissions(UserName);
        }

        public DataSet GetUserHistory(string UserName)
        {
            return objSecurity.GetUserHistory(UserName);
        }

        public void AddUserUnit(string UserName, int UnitCode)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            objdlSecurity.AddUserUnit(UserName, UnitCode);
        }

        public DataSet GetAllPermissionTypes(string GrantingUserName, string UserName, short GroupType)
        {
            return objSecurity.GetAllPermissionTypes(GrantingUserName,UserName, GroupType);
        }

        public DataSet GetUserPermissionsForAddition(string GrantingUserName, string UserName, short GroupType)
        {
            return objSecurity.GetUserPermissionsForAddition(GrantingUserName, UserName, GroupType);
        }

        //public void GetUserPermissionsForAddition(string GrantingUserName, string UserName, short GroupType, out int TotalPermissionsAllowed, out int TotalPermissionsLeft, out short PermissionType)
        //{
        //    objSecurity.GetUserPermissionsForAddition(GrantingUserName, UserName, GroupType, out TotalPermissionsAllowed, out TotalPermissionsLeft, out PermissionType);
        //}

        public void AddUserRight(string UserName, short RightCode, string CreateUserName, string Attachment)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            objdlSecurity.AddUserRight(UserName, RightCode, CreateUserName,Attachment);
        }

        public void CancelUserRight(int RightId)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            objdlSecurity.CancelRight(RightId);
        }

        public string GetUserDefaultPage(string UserName, int SystemCode)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            return objdlSecurity.GetUserDefaultPage(UserName,SystemCode);
        }

        public void SetUserLoginFailureToLog(string UserName)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            objdlSecurity.SetUserLoginFailureToLog(UserName);
        }

        public short GetUserLoginFailures(string UserName)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            return objdlSecurity.GetUserLoginFailures(UserName);
        }

        public void ResetUserLoginFailures(string UserName)
        {
            dlSecurity objdlSecurity = new dlSecurity();
            objdlSecurity.ResetUserLoginFailures(UserName);
        }        

        #endregion



        public DataSet BuildSiteMenu(string RightsList, int MenuLocation)
        {
            return objSecurity.BuildSiteMenu(RightsList, MenuLocation);
        }

        #region Site Security Area
        //Write New Session to the Db
        public int OpenNewSession(string SessionId, string IPAddress, string CompName,string ClientInfo)
        {
            return objSecurity.OpenNewSession(SessionId, IPAddress, CompName, ClientInfo);
          
        }
        public int CheckSession(string SessionId, string IPAddress, bool setStatusOk = false)
        {
           return objSecurity.CheckSession(SessionId,  IPAddress, setStatusOk);
        }
        public void WriteLog(string UserName, string ADUserName, string SessionID, string UserIP, short ExecCode, int Illegal, dlSecurity.QueryParams [] Parameters)
        {
            objSecurity.WriteLog(UserName, ADUserName, SessionID, UserIP,  ExecCode,  Illegal,Parameters);

        }
        
        public DataSet GetLogOfPeriod(string FromDate, string ToDate, bool ViewIllegal)
        {

          return objSecurity.GetLogOfPeriod(FromDate,ToDate,ViewIllegal);

        }
        public DataSet GetParamForExec(double LogID)
        {

            return objSecurity.GetParamForExec(LogID);
        }
        public DataSet GeneralLogQuery(string FromDate, string ToDate, bool ViewIllegal)
        {
          return objSecurity.GeneralLogQuery(FromDate,  ToDate,  ViewIllegal);
        }

        public DataSet AdvancedLogQuery(dlSecurity.AdvancedParams Parameters, string FromDate, string ToDate, bool ViewIllegal)
        {
           return objSecurity.AdvancedLogQuery(Parameters,  FromDate,  ToDate,  ViewIllegal);
        }

        public DataSet GetExecList()
        {
            return objSecurity.GetExecList();
        }
        public string GetLastUserLogin(string SessionID, string LoginName)
        {
            DataTable dtLastUserLogin = objSecurity.GetLastUserLogin(SessionID, LoginName).Tables[0];
            if (dtLastUserLogin.Rows.Count > 0)
            {
                DateTime tmpDate;
                DateTime.TryParse(dtLastUserLogin.Rows[0]["LastUserLogin"].ToString(), out tmpDate);
                if (tmpDate != DateTime.MinValue)
                    return tmpDate.ToString("dd/MM/yyyy HH:mm");
                else
                    return null;
            }
            else
                return null;
        }
        public static void CreateStructObject(int ItemQty)
        {
            objQueryParams = new dlSecurity.QueryParams[ItemQty];
        }

        public bool IsUserAlreadyLoggedIn(string LoginName)
        {
            DataSet dsUserActiveSession = objSecurity.GetUserActiveSession(LoginName);
            DataTable dtUserActiveSession = dsUserActiveSession.Tables[0];
            return dtUserActiveSession.Rows[0]["IsActive"].ToString().Equals("1");
        }

        public void SetSessionInactive(string SessionID)
        {
            objSecurity.SetSessionInactive(SessionID);
        }

        public void AddNewTZNumberLog(int Mosad, long TZNumber, string FullName, string UserName)
        {
            objSecurity.AddNewTZNumberLog(Mosad, TZNumber, FullName, UserName);
        }

        #endregion

    }
}
