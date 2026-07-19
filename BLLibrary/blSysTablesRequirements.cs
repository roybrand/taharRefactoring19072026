using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;


namespace BLLibrary
{
    public class blSysTablesRequirements
    {

        public static dsTbl_StatusRequirementInner Tbl_StatusRequirementInnerDS = new dsTbl_StatusRequirementInner();
        public static dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerDataTable Tbl_StatusRequirementInnerTable = new dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerDataTable();
        public static dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerRow Tbl_StatusRequirementInnerRow = Tbl_StatusRequirementInnerTable.NewTbl_StatusRequirementInnerRow();

        private dlSysTablesRequirements objSysTablesRequirements;
        public blSysTablesRequirements()
        {
            objSysTablesRequirements = new dlSysTablesRequirements();
        }


        #region Tbl_StatusRequirement Manage

        public DataSet GetAllRequirementStatuses()
        {
            return objSysTablesRequirements.GetAllRequirementStatuses();
        }
        public void AddRequirementStatus(int Code, string Name)
        {
            objSysTablesRequirements.AddRequirementStatus(Code, Name);
        }
        public void DeleteRequirementStatus(int Code)
        {
            objSysTablesRequirements.DeleteRequirementStatus(Code);
        }
        public void UpdateRequirementStatus(int Code, string Name)
        {
            objSysTablesRequirements.UpdateRequirementStatus(Code, Name);
        }
        #endregion

        #region Tbl_StatusRequirementChange Manage

        public DataSet GetAllRequirementStatusesChange()
        {
            return objSysTablesRequirements.GetAllRequirementStatusesChange();
        }
        public void AddRequirementStatusChange(int FromStatus, int ToStatus)
        {
            objSysTablesRequirements.DeleteRequirementStatusChange(FromStatus, ToStatus);
        }
        public void DeleteRequirementStatusChange(int FromStatus, int ToStatus)
        {
            objSysTablesRequirements.DeleteRequirementStatusChange(FromStatus, ToStatus);
        }

        #endregion

        #region Tbl_StatusRequirementInner Manage

        public DataSet GetAllRequirementInnerStatuses()
        {
            return objSysTablesRequirements.GetAllRequirementInnerStatuses();
        }
        public void AddRequirementInnerStatus(dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerRow tmpRow)
        {
            objSysTablesRequirements.AddRequirementInnerStatus(tmpRow);
        }
        public void DeleteRequirementInnerStatus(int InnerStatusCode)
        {
            objSysTablesRequirements.DeleteRequirementInnerStatus(InnerStatusCode);
        }
        public void UpdateRequirementInnerStatus(dsTbl_StatusRequirementInner.Tbl_StatusRequirementInnerRow tmpRow)
        {
            objSysTablesRequirements.UpdateRequirementInnerStatus(tmpRow);
        }
        #endregion

        #region Tbl_StatusRequirementInnerChange Manage

        public DataSet GetAllRequirementInnerStatusesChange()
        {
            return objSysTablesRequirements.GetAllRequirementInnerStatusesChange();
        }
        public void AddRequirementInnerStatusChange(int FromInnerStatus, int ToInnerStatus)
        {
            objSysTablesRequirements.AddRequirementInnerStatusChange(FromInnerStatus, ToInnerStatus);
        }
        public void DeleteRequirementInnerStatusChange(int FromInnerStatus, int ToInnerStatus)
        {
            objSysTablesRequirements.DeleteRequirementInnerStatusChange(FromInnerStatus, ToInnerStatus);
        }

        #endregion

        #region Tbl_SugMinhalot Per Mosad

        public DataSet GetMinhalotPerMosad(int Mosad)
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();

            return obj.GetMinhalotPerMosad(Mosad);
        }

        #endregion

        #region Tbl_FileTypesRequirement Manage

        public DataSet GetFileTypes()
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();
            return obj.GetFileTypes();
        }
        #endregion

        #region Tbl_InnerStatusesRequirement Manage

        public DataSet GetInnerStatuses()
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();
            return obj.GetInnerStatuses();
        }
        #endregion

        public DataSet GetUpdateUsersPerMosad(int LogicalMosad, int Mosad)
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();
            return obj.GetUpdateUsersPerMosad(LogicalMosad, Mosad);
        }

        #region  Tbl_SugMiktzotDoctors
        public DataSet GetDoctorsPRofessions()
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();
            return obj.GetDoctorsPRofessions();
        }

        public DataSet Getspecializationcode(string GroupCode)
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();
            return obj.Getspecializationcode(GroupCode);
        }

        


        public DataSet GetSpecializationGroup()
        {
            dlSysTablesRequirements obj = new dlSysTablesRequirements();
            return obj.GetSpecializationGroup();
        }
        

        #endregion 
    }
}
