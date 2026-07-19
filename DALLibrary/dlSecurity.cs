using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using DALLibrary.DataSets;

namespace DALLibrary
{
    public class dlSecurity
    {
        public struct QueryParams
        {
            public int ParamCode;
            public string ParamValue;
            public string SearchType;
        }
        public struct AdvancedParams
        {
            public int ExecCode;
            public string LoginName;
            public char SearchLoginNameType;
            public string ADUserName;
            public char SearchADNameType;
            public string IPAddress;
        }
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlSecurity()
        {
            objConnect = new DBConnect();
        }
        #region Tbl_SugPermission Manage

        public DataSet GetPermissionTypes()
        {
            SQLComm = "select * from Tbl_SugUserPermissions ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddPermissionType(int PermissionCode, string PermissionDesc)
        {
            SQLComm = "insert into Tbl_SugUserPermissions (PermissionCode, PermissionDesc) " +
                    " select " + PermissionCode + ",'" + PermissionDesc.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugUserPermissions where PermissionType=" + PermissionCode + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeletePermissionType(int PermissionCode)
        {
            SQLComm = "delete from Tbl_SugUserPermissions  where PermissionType=" + PermissionCode;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdatePermissionType(int PermissionCode, string PermissionDesc)
        {
            SQLComm = "update Tbl_SugUserPermissions set  PermissionDesc='" + PermissionDesc.Trim().Replace("'", "''") +
                        "' where PermissionType=" + PermissionCode;

            objConnect.NonQuery(SQLComm);
        }

        #endregion

        #region Tbl_SugUserRights Manage

        public DataSet GetUserRights()
        {
            SQLComm = "select * from Tbl_SugUserRights ";
            return objConnect.GetProps(SQLComm);
        }        

        public void AddUserRight(string RightCode, string RightDesc)
        {
            SQLComm = "insert into Tbl_SugUserRights (RightCode, RightDesc) " +
                    " select '" + RightCode.Replace("'", "''") + "','" + RightDesc.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugUserRights where RightCode='" + RightCode.Replace("'","''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteUserRight(string RightCode)
        {
            SQLComm = "delete from Tbl_SugUserRights  where RightCode='" + RightCode.Replace("'", "''")+"'";
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateUserRight(string RightCode, string RightDesc)
        {
            SQLComm = "update Tbl_SugUserRights set  RightDesc='" + RightDesc.Trim().Replace("'", "''") +
                        "' where RightCode='" + RightCode.Replace("'", "''")+"'";

            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetRightsForPermission(int PermissionType)
        {
            SQLComm = "select * from vUserRightsToPermissions where  PermissionType=" + PermissionType + "; ";
            SQLComm += "select * from Tbl_SugUserRights where RightCode not in (select RightCode from Tbl_SugUserPermissionRights where PermissionType=" + PermissionType + ")";
            return objConnect.GetProps(SQLComm);
        }

        public void DeleteRightForPermission(int PermissionType, string[] RightsList)
        {
            for (int i = 0; i < RightsList.Length; i++)
            {
                SQLComm += "delete from Tbl_SugUserPermissionRights  where RightCode='" + RightsList[i].Replace("'","''") + "' and PermissionType=" + PermissionType + " ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        public void AddRightForPermission(int PermissionType, string[] RightsList)
        {
            for (int i = 0; i < RightsList.Length; i++)
            {
                SQLComm += "insert into Tbl_SugUserPermissionRights ( RightCode,PermissionType ) select '" + RightsList[i].Replace("'", "''") + "'," + PermissionType +
                 " where not exists ( select * from  Tbl_SugUserPermissionRights where RightCode='" + RightsList[i].Replace("'", "''") + "' and PermissionType=" + PermissionType + ") ; ";

            }
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetRightByGroups(string GroupFilter)
        {
            SQLComm = "select distinct RightCode from vUserRightsToPermissions where PermissionDesc in (" + GroupFilter + ")";
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Tbl_Users Manage

        public bool IsUserExist(string UserName, int Mosad)
        {
            SqlCommand cmd = new SqlCommand("spIsUserExist", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("UnitCode", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("IsUserExist", SqlDbType.Bit);
            cmd.Parameters[cmd.Parameters.Count - 1].Direction = ParameterDirection.Output;

            objConnect.Execute(cmd);
            return bool.Parse(cmd.Parameters["IsUserExist"].Value.ToString());
        }
        public DataSet GetAllUsers()
        {
            SQLComm = "select * from vTbl_Users ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddUser(string UserName,string FirstName,string LastName, string PhoneNo)
        {
            SQLComm = "insert into Tbl_Users (UserName, FirstName, LastName, PhoneNo) " +
                    " select '" + UserName.Replace("'", "''") + "','" + FirstName.Replace("'", "''") + "','" + LastName.Replace("'", "''") + "','" + PhoneNo +
                    "' where not exists ( select * from Tbl_Users where UserName='" + UserName.Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetAllLoggedUsers(int Mosad)
        {
            SQLComm = "select * from vNetSessionActive where Mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetUserRights(string UserName,int SystemCode)
        {
            SqlCommand cmd = new SqlCommand("spGetUserRights", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("@SystemCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SystemCode;
            
            return objConnect.Execute(cmd);
        }

        public bool IsObjectPermittedForUser(string ObjectName, string PageName, string UserName, string RightCode)
        {
            SqlCommand cmd = new SqlCommand("spIsObjectPermittedForUser", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.Parameters.Add("ObjectName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ObjectName;
            cmd.Parameters.Add("PageName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = PageName;            
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("RightCode", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RightCode;    
            cmd.Parameters.Add("IsPermitted", SqlDbType.Bit);
            cmd.Parameters[cmd.Parameters.Count - 1].Direction = ParameterDirection.Output;
            
            objConnect.Execute(cmd);
            return bool.Parse(cmd.Parameters["IsPermitted"].Value.ToString());
        }

        public DataSet GetAllMosadUsers(int Mosad, short Status,int TaharSystemCode)
        {
            SqlCommand cmd = new SqlCommand("spGetAllMosadUsers", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("Mosad", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("Status", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Status;
            cmd.Parameters.Add("SystemCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = TaharSystemCode;

            return objConnect.Execute(cmd);
        }

        public DataSet GetAllPermissionTypes(string GrantingUserName, string UserName, short GroupType)
        {
            SqlCommand cmd = new SqlCommand("spGetAllPermissionTypes", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("GrantingUserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = GrantingUserName;
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("GroupType", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = GroupType;

            return objConnect.Execute(cmd);
        }

        public DataSet GetUserPermissionsForAddition(string GrantingUserName, string UserName, short GroupType)
        {
            SqlCommand cmd = new SqlCommand("spGetUserPermissionsForAddition", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("GrantingUserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = GrantingUserName;
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("GroupType", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = GroupType;
            
            return objConnect.Execute(cmd);            
        }

        //public void GetUserPermissionsForAddition(string GrantingUserName, string UserName, short GroupType, out int TotalPermissionsAllowed, out int TotalPermissionsLeft, out short PermissionType)
        //{
        //    SqlCommand cmd = new SqlCommand("spGetUserPermissionsForAddition", objConnect.GetConn());
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add("GrantingUserName", SqlDbType.VarChar);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = GrantingUserName;
        //    cmd.Parameters.Add("UserName", SqlDbType.VarChar);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
        //    cmd.Parameters.Add("GroupType", SqlDbType.TinyInt);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = GroupType;

        //    SqlParameter param = new SqlParameter();
        //    param.ParameterName = "TotalPermissionsAllowed";
        //    param.SqlDbType = SqlDbType.Int;
        //    param.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(param);
        //    //cmd.Parameters[cmd.Parameters.Count - 1].Value = TotalPermissionsAllowed;

        //    param.ParameterName = "TotalPermissionsLeft";
        //    param.SqlDbType = SqlDbType.Int;
        //    param.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(param);
        //    //cmd.Parameters[cmd.Parameters.Count - 1].Value = TotalPermissionsLeft;

        //    param.ParameterName = "PermissionType";
        //    param.SqlDbType = SqlDbType.TinyInt;
        //    param.Direction = ParameterDirection.Output;
        //    cmd.Parameters.Add(param);
        //    //cmd.Parameters[cmd.Parameters.Count - 1].Value = PermissionType;
                                                
        //    objConnect.Execute(cmd);

        //    TotalPermissionsAllowed = int.Parse(cmd.Parameters["TotalPermissionsAllowed"].Value.ToString());
        //    TotalPermissionsLeft = int.Parse(cmd.Parameters["TotalPermissionsLeft"].Value.ToString());
        //    PermissionType = short.Parse(cmd.Parameters["PermissionType"].Value.ToString());
        //}


        public DataSet GetUserPermissions(string UserName)
        {
            SqlCommand cmd = new SqlCommand("spGetUserPermissions", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;

            return objConnect.Execute(cmd);
        }

        public DataSet GetUserHistory(string UserName)
        {
            SqlCommand cmd = new SqlCommand("spGetUserHistory", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;

            return objConnect.Execute(cmd);
        }

        public void AddUserUnit(string UserName, int UnitCode)
        {
            SqlCommand cmd = new SqlCommand("spAddUserUnit", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("UnitCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UnitCode;

            objConnect.ExecuteNonQuery(cmd);
        }


        public void AddUserRight(string UserName, short RightCode, string CreateUserName, string Attachment)
        {
            SqlCommand cmd = new SqlCommand("spAddUserRight", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("PermissionType", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RightCode;
            cmd.Parameters.Add("CreateDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DateTime.Now;
            cmd.Parameters.Add("CreateUserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = CreateUserName;
            cmd.Parameters.Add("Status", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = 1;
            cmd.Parameters.Add("Attachment", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Attachment;

            objConnect.ExecuteNonQuery(cmd);
        }
        public void CancelRight(int RightId)
        {
            SqlCommand cmd = new SqlCommand("spCancelRight", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;            
            cmd.Parameters.Add("RightId", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RightId;

            objConnect.ExecuteNonQuery(cmd);
        }

        public string GetUserDefaultPage(string UserName,int SystemCode)
        {
            string defaultPage = "";
           
            SqlCommand cmd = new SqlCommand("spGetDefaultPage", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("@SystemCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SystemCode;

            DataTable tblResult =  objConnect.Execute(cmd).Tables[0];
            if (tblResult.Rows.Count>0)
            {
                defaultPage = tblResult.Rows[0]["DefaultPage"].ToString();
            }
            return defaultPage;
        }

        public void SetUserLoginFailureToLog(string UserName)
        {
            SqlCommand cmd = new SqlCommand("spSetUserLoginFailureToLog", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            objConnect.ExecuteNonQuery(cmd);
        }

        public short GetUserLoginFailures(string UserName)
        {
            short userLoginFailures = 0;
            SqlCommand cmd = new SqlCommand("spGetUserLoginFailures", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;

            DataTable dtUserLoginFailures = objConnect.Execute(cmd).Tables[0];
            if (dtUserLoginFailures.Rows.Count > 0)
                userLoginFailures = short.Parse(objConnect.Execute(cmd).Tables[0].Rows[0][0].ToString());
            else
                userLoginFailures = 0;
            return userLoginFailures;
        }

        public void ResetUserLoginFailures(string UserName)
        {
            SqlCommand cmd = new SqlCommand("spResetUserLoginFailures", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            objConnect.ExecuteNonQuery(cmd);
        }    

        #region not In Use
        //public DataSet GetUserProps(string UserName)
        //{
        //    SQLComm = "select * from vTbl_Users where UserName='" + UserName.Replace("","''")+ "'";
        //    return objConnect.GetProps(SQLComm);
        //}
        //
        //public void DeleteUser(string UserName)
        //{
        //    SQLComm = "delete from Tbl_Users  where UserName='" + UserName.Trim().Replace("'", "''")+"'";
        //    objConnect.NonQuery(SQLComm);
        //}
        //public void UpdateUser(dsTbl_Users.Tbl_UsersRow tmpRow)
        //{
        //    SQLComm = "update Tbl_Users set  Mosad=" + tmpRow.Mosad + ",FirstName='" + tmpRow.UserName.Trim().Replace("'", "''") + "', LastName='" + tmpRow.FirstName.Trim().Replace("'", "''") +
        //               "',isActive=" + tmpRow.isActive + ", UpdateUser='" + tmpRow.UpdateUser.Trim().Replace("'", "''") + "',UpdateDate=getdate(),PermissionType=" + tmpRow.PermissionType + 
        //              " where UserName='" + tmpRow.UserName.Trim().Replace("'", "''") + "'";

        //    objConnect.NonQuery(SQLComm);
        //}
        #endregion
        #endregion

        public DataSet BuildSiteMenu(string RightsList, int MenuLocation)
        {
            SQLComm = "exec spGetSiteMenu @RightsList='" + RightsList.Replace("'", "''") + "',@Location=" + 1;
            return objConnect.GetProps(SQLComm);
          
        }

        #region Site Security Area
        //Write New Session to the Db
        public int OpenNewSession(string SessionId, string IPAddress, string CompName,string ClientInfo)
        {
            //Checks if Session exists in DB
            string SQLComm = "select * from dbo.NetSiteSessions ";
            SQLComm += " where SessionID='" + SessionId.Trim().Replace("'", "''") + "'";
            DataSet SessionData = new DataSet();
            SessionData = objConnect.GetProps(SQLComm);
            if (SessionData.Tables[0].Rows.Count > 0)
            {
                return this.CheckSession(SessionId, IPAddress); //if session exists

            }
            else
            {
                SQLComm = "insert into dbo.NetSiteSessions (SessionID,IPAddress,CompName,ClientInfo) values ('"
                    + SessionId.Trim().Replace("'", "''") + "','" + IPAddress.Trim().Replace("'", "''") + "','" + CompName.Trim().Replace("'", "''") + "','" + ClientInfo.Trim().Replace("'", "''") + "')";
                objConnect.NonQuery(SQLComm);
                return 0;
            }
        }
        public int CheckSession(string SessionId, string IPAddress, bool setStatusOk = false)
        {
            //Checks if Session exists in DB
            string SQLComm = "select NS.*,GP.ParamValue as SessionTimeout from dbo.NetSiteSessions NS "+
                             " inner join Tbl_GlobalParameters GP on GP.ParamCode = 'SessionTimeout' ";
            SQLComm += " where SessionID='" + SessionId.Trim().Replace("'", "''") + "' and IPAddress='" + IPAddress.Trim().Replace("'", "''") + "'";
            DataSet SessionData = new DataSet();
            SessionData = objConnect.GetProps(SQLComm);
            DateTime TempDate;
            int SessionTimeOut = 0;
            
            if (SessionData.Tables[0].Rows.Count > 0)
            {
                int.TryParse(SessionData.Tables[0].Rows[0]["SessionTimeout"].ToString(), out SessionTimeOut);
                TempDate = Convert.ToDateTime(SessionData.Tables[0].Rows[0]["LastEntrance"].ToString());
                if (DateTime.Compare(DateTime.Now, TempDate.AddMinutes(SessionTimeOut)) > 0)
                {
                    if (setStatusOk)
                    {
                        UpdateNetSiteSessions(SessionId);
                        return 3;
                    }

                    return 1;//error
                }
                else
                {
                    //SQLComm = "update dbo.NetSiteSessions set LastEntrance=getdate() " +
                    //    "where SessionID='" + SessionId.Trim() + "' ";
                    //objConnect.NonQuery(SQLComm);
                    UpdateNetSiteSessions(SessionId);
                    return 0;
                }
            }
            else
            {
                return 2;//Send Error Message
            }
        }

        public void UpdateNetSiteSessions(string SessionId)
        {
            SQLComm = "update dbo.NetSiteSessions set LastEntrance=getdate() " +
                       "where SessionID='" + SessionId.Trim() + "' ";
            objConnect.NonQuery(SQLComm);
        }

        public void WriteLog(string UserName, string ADUserName, string SessionID, string UserIP, short ExecCode,int Illegal, QueryParams[] Parameters)
        {
            //Create Log		

            string SQLComm = "insert into dbo.NetLogHeader (SessionID,LoginName,ADDisplayName,"
                + "IPAddress,ExecCode,Illegal) values ('"
                + SessionID.Trim().Replace("'", "''") + "','" + UserName.Trim().Replace("'", "''") + "','" + ADUserName.Trim().Replace("'", "''") + "','"
                + UserIP.Trim().Replace("'", "''") + "'," + ExecCode + "," + Illegal + ")";
            //Get New ID
            double LogID = 0;
            SQLComm += "select @@IDENTITY as 'Identity'";
            DataSet Result = new DataSet();
            Result = objConnect.GetProps(SQLComm);
            LogID = Convert.ToDouble(Result.Tables[0].Rows[0]["Identity"].ToString());
            //Write Log Property for each Parameters
            foreach (QueryParams item in Parameters)
            {
                SQLComm = "insert into dbo.NetLogProperties (LogID,ParamCode,ParamValue,SearchType) values ("
                    + LogID + "," + item.ParamCode + ",'" + item.ParamValue.Replace("'", "''")
                    + "','" + item.SearchType + "')";
                objConnect.NonQuery(SQLComm);
            }

        }





        public DataSet GetLogOfPeriod(string FromDate, string ToDate, bool ViewIllegal)
        {

            string SQLComm = "select * from vLogHeadersList  ";
            SQLComm += " where LogDate>='" + FromDate.Trim() + "' and LogDate<=dateadd(hh,24,'"
                + ToDate.Trim() + "') ";
            if (ViewIllegal) SQLComm += " and illegal=1 ";
            SQLComm += " order by LogDate desc";
            DataSet LogList = new DataSet();
            LogList = objConnect.GetProps(SQLComm);
            return LogList;

        }
        public DataSet GetParamForExec(double LogID)
        {

            string SQLComm = "select * from vLogParamList  ";
            SQLComm += " where LogId=" + LogID;
            DataSet ParamList = new DataSet();
            ParamList = objConnect.GetProps(SQLComm);
            return ParamList;
        }
        public DataSet GeneralLogQuery(string FromDate, string ToDate, bool ViewIllegal)
        {
            string SQLComm = "select * from vLogHeadersList  ";
            SQLComm += " where LogDate>='" + FromDate.Trim() + "' and LogDate<=dateadd(hh,24,'"
                + ToDate.Trim() + "') ";
            if (ViewIllegal) SQLComm += " and illegal=1 ";
            SQLComm += " order by LogDate desc";
            DataSet LogList = new DataSet();
            LogList = objConnect.GetProps(SQLComm);
            return LogList;
        }
    
        public DataSet AdvancedLogQuery( AdvancedParams Parameters, string FromDate, string ToDate, bool ViewIllegal)
        {
            string SQLComm = "select * from vLogHeadersList  ";
            SQLComm += " where LogDate>='" + FromDate.Trim() + "' and LogDate<=dateadd(hh,24,'"
                + ToDate.Trim() + "') ";
           
            if (Parameters.ExecCode != 999) SQLComm += " and ExecCode=" + Parameters.ExecCode;
            if (Parameters.LoginName.Trim().Length > 0)
                if (Parameters.SearchLoginNameType == '2')
                    SQLComm += "and LoginName like '" + Parameters.LoginName.Replace("'", "''") + "%' ";
                else
                    SQLComm += "and LoginName like '%" + Parameters.LoginName.Replace("'", "''") + "%' ";
            if (Parameters.ADUserName.Trim().Length > 0)
                if (Parameters.SearchADNameType == '2')
                    SQLComm += "and ADDisplayName like '" + Parameters.ADUserName.Replace("'", "''") + "%' ";
                else
                    SQLComm += "and ADDisplayName like '%" + Parameters.ADUserName.Replace("'", "''") + "%' ";
            if (Parameters.IPAddress.Trim().Length > 0)
                SQLComm += " and IPAddress like '" + Parameters.IPAddress.Replace("'", "''") + "%'";
            if (ViewIllegal) SQLComm += " and illegal=1 ";
            SQLComm += " order by LogDate desc";
            DataSet LogList = new DataSet();
            LogList = objConnect.GetProps(SQLComm);
            return LogList;
        }
              
        public DataSet GetExecList()
        {

            string SQLComm = "select * from dbo.NetExecCodes ";
            SQLComm += " order by ExecCode";
            DataSet ExecList = new DataSet();
            ExecList = objConnect.GetProps(SQLComm);
            return ExecList;
        }

        public DataSet GetLastUserLogin(string SessionID, string LoginName)
        {
            string SQLComm = "select MAX(LastEntrance) as LastUserLogin from dbo.vNetSessions where SessionID <> '" + SessionID.Replace("'", "''") + "' AND LoginName = '" + LoginName.Replace("'", "''") + "'";
            DataSet LastUserLogin = new DataSet();
            LastUserLogin = objConnect.GetProps(SQLComm);
            return LastUserLogin;
        }

        public DataSet GetUserActiveSession(string LoginName)
        {
            string SQLComm = "exec spGetUserActiveSession  @LoginName = '" + LoginName.Replace("'", "''") + "'";
            DataSet UserActiveSession = new DataSet();
            UserActiveSession = objConnect.GetProps(SQLComm);
            return UserActiveSession;            
        }

        public void SetSessionInactive(string SessionID)
        {
            string SQLComm = "exec spSetSessionInactive @SessionID = '" + SessionID.Replace("'","''") + "'";                        
            objConnect.NonQuery(SQLComm);                        
        }

        public void AddNewTZNumberLog(int Mosad, long TZNumber, string FullName, string UserName)
        {
            SqlCommand cmd = new SqlCommand("spAddNewTZNumberLog", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("TZNumber", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = TZNumber;
            cmd.Parameters.Add("FullName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FullName;
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;

            objConnect.ExecuteNonQuery(cmd);
        }


        #endregion


    }
}
