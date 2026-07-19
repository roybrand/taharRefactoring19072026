using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary.DataSets;
using System.Data.SqlClient;

namespace DALLibrary
{
    public class dlSysTablesRequirements
    {
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlSysTablesRequirements()
        {
            objConnect = new DBConnect();
        }
        #region Tbl_StatusRequirement Manage

        public DataSet GetAllRequirementStatuses()
        {
            SQLComm = "select * from Tbl_StatusRequirement ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequirementStatus(int Code, string Name)
        {
            SQLComm = "insert into Tbl_StatusRequirement (StatusCode, StatusDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_StatusRequirement where StatusCode=" + Code + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequirementStatus(int Code)
        {
            SQLComm = "delete from Tbl_StatusRequirement  where StatusCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequirementStatus(int Code, string Name)
        {
            SQLComm = "update Tbl_StatusRequirement set  StatusDesc='" + Name.Trim().Replace("'", "''") +
                        " where StatusCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_StatusRequirementChange Manage

        public DataSet GetAllRequirementStatusesChange()
        {
            SQLComm = "select * from vTbl_StatusRequirementChange ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequirementStatusChange(int FromStatus, int ToStatus)
        {
            SQLComm = "insert into Tbl_StatusRequirementChange (FromStatus, ToStatus) " +
                    " select " + FromStatus + "," + ToStatus + " where not exists ( select * from Tbl_StatusRequirementChange where FromStatus=" + FromStatus + " and ToStatus="+ToStatus+")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequirementStatusChange(int FromStatus, int ToStatus)
        {
            SQLComm = "delete from Tbl_StatusRequirementChange  where FromStatus=" + FromStatus+" and ToStatus="+ToStatus;
            objConnect.NonQuery(SQLComm);
        }
       
        #endregion

        #region Tbl_StatusRequirementInner Manage

        public DataSet GetAllRequirementInnerStatuses()
        {
            SQLComm = "select * from vTbl_StatusRequirementInner ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequirementInnerStatus(dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerRow tmpRow)
        {
            SQLComm = "insert into Tbl_StatusRequirementInner (InnerStatusCode, InnerStatusDesc, MahozOrBeitHolim, isAutoStatusSet, StatusRequirement) " +
                    " select " + tmpRow.InnerStatusCode + ",'" + tmpRow.InnerStatusDesc.Trim().Replace("'", "''") + "','" + tmpRow.MahozOrBeitHolim.Trim().Replace("'", "''") + 
                    "',"+tmpRow.isAutoStatusSet+"," +tmpRow.StatusRequirement+
                    " where not exists ( select * from Tbl_StatusRequirementInner where InnerStatusCode=" + tmpRow.InnerStatusCode + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequirementInnerStatus(int InnerStatusCode)
        {
            SQLComm = "delete from Tbl_StatusRequirementInner  where InnerStatusCode=" + InnerStatusCode;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequirementInnerStatus(dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerRow tmpRow)
        {
            SQLComm = "update Tbl_StatusRequirementInner set  InnerStatusDesc='" + tmpRow.InnerStatusDesc.Trim().Replace("'", "''") +
                      "',MahozOrBeitHolim='" + tmpRow.MahozOrBeitHolim.Trim().Replace("'", "''") + "', isAutoStatusSet=" + tmpRow.isAutoStatusSet + 
                      ", StatusRequirement=" + tmpRow.StatusRequirement + " where InnerStatusCode=" + tmpRow.InnerStatusCode;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_StatusRequirementInnerChange Manage

        public DataSet GetAllRequirementInnerStatusesChange()
        {
            SQLComm = "select * from vTbl_StatusRequirementInnerChange ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequirementInnerStatusChange(int FromInnerStatus, int ToInnerStatus)
        {
            SQLComm = "insert into Tbl_StatusRequirementInnerChange (FromInnerStatus, ToInnerStatus) " +
                    " select " + FromInnerStatus + "," + ToInnerStatus + " where not exists ( select * from Tbl_StatusRequirementInnerChange where FromInnerStatus="
                    + FromInnerStatus + " and ToInnerStatus=" + ToInnerStatus + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequirementInnerStatusChange(int FromInnerStatus, int ToInnerStatus)
        {
            SQLComm = "delete from Tbl_StatusRequirementInnerChange  where FromInnerStatus=" + FromInnerStatus + " and ToInnerStatus=" + ToInnerStatus;
            objConnect.NonQuery(SQLComm);
        }

        #endregion

        #region Tbl_SugMinhalot Per Mosad

        public DataSet GetMinhalotPerMosad(int Mosad)
        {
            SqlCommand cmd = new SqlCommand("spGetMinhalotPerMosad", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            
            return objConnect.Execute(cmd);
        }

        #endregion

        #region Tbl_UpdateUsers Per Mosad

        public DataSet GetUpdateUsersPerMosad(int LogicalMosad, int Mosad)
        {
            SqlCommand cmd = new SqlCommand("spGetUpdateUsersPerMosad", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("LogicalMosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = LogicalMosad;
            cmd.Parameters.Add("Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;

            return objConnect.Execute(cmd);
        }

        #endregion

         #region Tbl_FileTypesRequirement Manage

        public DataSet GetFileTypes()
        {
            SqlCommand cmd = new SqlCommand("spGetRequirementsFileTypes", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            return objConnect.Execute(cmd);
        }
        #endregion

    #region Tbl_InnerStatusesRequirement Manage

        public DataSet GetInnerStatuses()
        {
            SqlCommand cmd = new SqlCommand("spGetRequirementsInnerStatuses", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;            
            return objConnect.Execute(cmd);
        }
    #endregion

        #region  Tbl_SugMiktzotDoctors 
        public DataSet GetDoctorsPRofessions()
        {
            SqlCommand cmd = new SqlCommand("spGetProfessionsDoctors", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);
        }
        public DataSet Getspecializationcode(string GroupCode)
        {
            SqlCommand cmd = new SqlCommand("spGetspecializationcode", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@groupCodes", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = GroupCode;

            return objConnect.Execute(cmd);
        }
        

        public DataSet GetSpecializationGroup()
        {
            SqlCommand cmd = new SqlCommand("spGetSpecializationGroup", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);
        }

        #endregion 
    }    
}
