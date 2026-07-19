using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary;
using DALLibrary.DataSets;

namespace BLLibrary
{
    public class blSysTablesForms
    {
        private dlSysTablesForms objSysTablesForms;
        public blSysTablesForms()
        {
            objSysTablesForms = new dlSysTablesForms();
        }
        #region Tbl_StatusForm Manage

        public DataSet GetAllFormStatuses()
        {
            return objSysTablesForms.GetAllFormStatuses();
        }
        public void AddFormStatus(int Code, string Name, int Indication)
        {
            objSysTablesForms.AddFormStatus(Code, Name, Indication);
        }
        public void DeleteFormStatus(int Code)
        {
            objSysTablesForms.DeleteFormStatus(Code);
        }
        public void UpdateFormStatus(int Code, string Name, int Indication)
        {
            objSysTablesForms.UpdateFormStatus(Code, Name, Indication);
        }
        #endregion

        #region Tbl_SugForm Manage

        public DataSet GetAllFormTypes()
        {
            return objSysTablesForms.GetAllFormTypes();
        }
        public void AddFormType(int Code, string Name)
        {
            objSysTablesForms.AddFormType(Code, Name);
        }
        public void DeleteFormType(int Code)
        {
            objSysTablesForms.DeleteFormType(Code);
        }
        public void UpdateFormType(int Code, string Name)
        {
            objSysTablesForms.UpdateFormType(Code, Name);
        }
        #endregion

        #region Tbl_SugForm4RequesterSuperGroups Manage

        public DataSet GetAllFormTypes4RequesterSuperGroups()
        {
            return objSysTablesForms.GetAllFormTypes4RequesterSuperGroups();
        }
        public DataSet GetFormsForSuperGroups(int GroupCode, int PersonCode)
        {
            return objSysTablesForms.GetFormsForSuperGroups(GroupCode,PersonCode);
        }
        public void AddFormType4RequesterSuperGroup(int GroupCode, int PersonType, string [] FormTypes)
        {
            objSysTablesForms.AddFormType4RequesterSuperGroup(GroupCode, PersonType, FormTypes);
        }
        public void DeleteFormType4RequesterSuperGroup(int GroupCode, int PersonType, string[] FormTypes)
        {
            objSysTablesForms.DeleteFormType4RequesterSuperGroup(GroupCode, PersonType, FormTypes);
           
        }

        #endregion

    }
}
