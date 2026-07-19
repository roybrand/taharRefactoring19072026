using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace DALLibrary
{
    public class dlSysTablesForms
    {
            
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlSysTablesForms()
        {
            objConnect = new DBConnect();
        }
        #region Tbl_StatusForm Manage

        public DataSet GetAllFormStatuses()
        {
            SQLComm = "select * from Tbl_StatusForm ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFormStatus(int Code, string Name,int Indication)
        {
            SQLComm = "insert into Tbl_StatusForm (StatusCode, StatusDesc, Indication) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "',"+Indication+" where not exists ( select * from Tbl_StatusForm where StatusCode=" + Code + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFormStatus(int Code)
        {
            SQLComm = "delete from Tbl_StatusForm  where StatusCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFormStatus(int Code, string Name, int Indication)
        {
            SQLComm = "update Tbl_StatusForm set  StatusDesc='" + Name.Trim().Replace("'", "''") +",Indication="+Indication+
                        " where StatusCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugForm Manage

        public DataSet GetAllFormTypes()
        {
            SQLComm = "select * from Tbl_SugForm ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFormType(int Code, string Name)
        {
            SQLComm = "insert into Tbl_SugForm (TypeCode, TypeDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugForm where TypeCode=" + Code + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFormType(int Code)
        {
            SQLComm = "delete from Tbl_SugForm  where TypeCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFormType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugForm set  TypeDesc='" + Name.Trim().Replace("'", "''") + 
                        " where TypeCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugForm4RequesterSuperGroups Manage

        public DataSet GetAllFormTypes4RequesterSuperGroups()
        {
            SQLComm = "select * from vTbl_SugForm4RequesterSuperGroups ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetFormsForSuperGroups(int GroupCode,int PersonCode)
        {
            SQLComm = "select * from vTbl_SugForm4RequesterSuperGroups where  SuperGroup=" + GroupCode + " and PersonType=" + PersonCode + "; ";
            SQLComm += "select * from Tbl_SugForm where TypeCode not in (select FormTypeForPerson from vTbl_SugForm4RequesterSuperGroups where SuperGroup=" + GroupCode + " and PersonType=" + PersonCode + ")";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFormType4RequesterSuperGroup(int GroupCode, int PersonType, string [] FormTypes)
        {
            for (int i = 0; i < FormTypes.Length; i++)
            {
                SQLComm += "insert into Tbl_SugForm4RequesterSuperGroups (SuperGroup, PersonType, FormTypeForPerson) " +
                        " select " + GroupCode + "," + PersonType + "," + FormTypes[i] +
                        " where not exists ( select * from Tbl_SugForm4RequesterSuperGroups where SuperGroup="
                        + GroupCode + " and PersonType=" + PersonType + " and FormTypeForPerson=" + FormTypes[i] + ") ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFormType4RequesterSuperGroup(int GroupCode, int PersonType, string[] FormTypes)
        {
            for (int i = 0; i < FormTypes.Length; i++)
            {
                SQLComm += "delete from Tbl_SugForm4RequesterSuperGroups  where SuperGroup="
                        + GroupCode + " and PersonType=" + PersonType + " and FormTypeForPerson=" + FormTypes[i]+ " ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        
        #endregion
    }
}
