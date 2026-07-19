using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary.DataSets;
using System.Data.SqlClient;

namespace DALLibrary
{
    public class dlSysTablesRequests
    {
             
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlSysTablesRequests()
        {
            objConnect = new DBConnect();
        }
        #region Tbl_RequesterGroups Manage

        public DataSet GetAllRequesterGroups()
        {
            SQLComm = "select * from vTbl_RequesterGroups ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequesterGroup(string GroupDesc, int RequseterSuperGroup)
        {
            SQLComm = "insert into Tbl_RequesterGroups (RequesterGroup, GroupDesc, RequseterSuperGroup) " +
                    " select (select isnull(max(RequesterGroup),0)+1 from Tbl_RequesterGroups),'" + GroupDesc.Trim().Replace("'", "''") + "' " +
                    "," + RequseterSuperGroup;
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequesterGroup(int RequesterGroup)
        {
            SQLComm = "delete from Tbl_RequesterGroups  where RequesterGroup=" + RequesterGroup;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequesterGroup(int RequesterGroup, string GroupDesc, int RequseterSuperGroup)
        {
            SQLComm = "update Tbl_RequesterGroups set  GroupDesc='" + GroupDesc.Trim().Replace("'", "''") + "', RequseterSuperGroup=" + RequseterSuperGroup +
                        " where RequesterGroup=" + RequesterGroup;

            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetRequesterGroupProps(int GroupCode)
        {
            SQLComm = "select * from vTbl_RequesterGroups where RequesterGroup="+GroupCode;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Tbl_RequesterSuperGroups Manage

        public DataSet GetAllRequesterSuperGroups()
        {
            SQLComm = "select * from Tbl_RequesterSuperGroups ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequesterGroupsToSuperGroups(int SuperGroup)
        {
            SQLComm = "select * from Tbl_RequesterGroups where RequseterSuperGroup=" + SuperGroup;
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequesterSuperGroup(string GroupDesc)
        {
            SQLComm = "insert into Tbl_RequesterSuperGroups (SuperGroup, GroupDesc) " +
                    " select (select isnull(max(SuperGroup),0)+1 from Tbl_RequesterSuperGroups),'" + GroupDesc.Trim().Replace("'", "''") + "' ";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequesterSuperGroup(int SuperGroup)
        {
            SQLComm = "delete from Tbl_RequesterSuperGroups  where SuperGroup=" + SuperGroup;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequesterSuperGroup(int SuperGroup, string GroupDesc)
        {
            SQLComm = "update Tbl_RequesterSuperGroups set  GroupDesc='" + GroupDesc.Trim().Replace("'", "''") + "' where SuperGroup=" + SuperGroup;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_Requesters Manage

        public DataSet GetAllRequesters()
        {
            SQLComm = "select * from vTbl_Requesters ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequesterProps(int Mosad, int RequesterRowID)
        {
            SQLComm = "exec spGetRequesterProps @RequesterRowID =" + RequesterRowID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequesterpaymentTypes(int Mosad, int RequesterRowID, int RequesterGroup)
        {
            SQLComm = "exec spGetRequesterPaymentTypesList @RequesterRowID =" + RequesterRowID + ",@RequesterGroup=" + RequesterGroup + ",@Mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet AddRequester(dsTbl_Requesters.Tbl_RequestersRow tmpRow)
        {
            SQLComm = "declare @NewRequesterCode int ; select @NewRequesterCode=ISNULL(max(RequesterCode),0)+1 from dbo.Tbl_Requesters where Mosad=" + tmpRow.Mosad + " ; " +
                       " insert into Tbl_Requesters (Mosad, RequesterCode, RequesterName, RequesterGroup, isPermanent," +
                                 " isPrePay, isNalan, PaymentTypeAccordingTo, DeliveryTypeLetters,DeliveryTypeCopies," +
                                 "isPDFPosibitly, ContactPersonName, Street, House, City, ZipCode, TaDoar, PhoneArea1," +
                                 "Phone1, PhoneArea2, Phone2, FaxArea, Fax, EMail, UpdateUser,AdditionalID) " +
                    " values (" + tmpRow.Mosad + ",@NewRequesterCode" +
                    ",'" + tmpRow.RequesterName.Trim().Replace("'", "''") + "'," + tmpRow.RequesterGroup + "," + tmpRow.isPermanent +
                    "," + tmpRow.isPrePay + "," + tmpRow.isNalan + "," + tmpRow.PaymentTypeAccordingTo + "," + tmpRow.DeliveryTypeLetters + "," + tmpRow.DeliveryTypeCopies +
                    "," + tmpRow.isPDFPosibitly + ",'" + tmpRow.ContactPersonName.Trim().Replace("'", "''") + "','" + tmpRow.Street.Trim().Replace("'", "''") + "','" + tmpRow.House.Trim().Replace("'", "''") + "'," + tmpRow.City +
                    "," + tmpRow.ZipCode + ",'" + tmpRow.TaDoar.Trim().Replace("'", "''") + "','" + tmpRow.PhoneArea1.Trim().Replace("'", "''") + "','" + tmpRow.Phone1.Trim().Replace("'", "''") +
                    "','" + tmpRow.PhoneArea2.Trim().Replace("'", "''") + "','" + tmpRow.Phone2.Trim().Replace("'", "''") + "','" + tmpRow.FaxArea.Trim().Replace("'", "''") + "','" + tmpRow.Fax.Trim().Replace("'", "''") +
                    "','" + tmpRow.EMail.Trim().Replace("'", "''") + "','" + tmpRow.UpdateUser.Trim().Replace("'", "''") + "','" + tmpRow.AdditionalID.Trim() + "' ) ; " +
                    "select @@IDENTITY as RequesterRowID,@NewRequesterCode as NewRequesterCode";
           return objConnect.GetProps(SQLComm);                    
        }

        public void UpdateRequesterAdditionalID(int RequesterRowID, string AdditionalID)
        {
            SQLComm = "update Tbl_Requesters  set AdditionalID='" + AdditionalID + "' where  RequesterRowID=" + RequesterRowID;
            objConnect.NonQuery(SQLComm);
        }

        public void DeleteRequester(int Mosad, int RequesterRowID)
        {
            SQLComm = "delete from Tbl_Requesters  where  RequesterRowID=" + RequesterRowID;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequester(dsTbl_Requesters.Tbl_RequestersRow tmpRow)
        {
           
            SQLComm = "update Tbl_Requesters set  RequesterName='" + tmpRow.RequesterName.Trim().Replace("'", "''") + "', RequesterGroup=" + tmpRow.RequesterGroup + ", isPermanent=" + tmpRow.isPermanent +
                                 ", isPrePay=" + tmpRow.isPrePay + ", isNalan=" + tmpRow.isNalan + ", PaymentTypeAccordingTo=" + tmpRow.PaymentTypeAccordingTo +
                                 ", DeliveryTypeLetters=" + tmpRow.DeliveryTypeLetters + ", DeliveryTypeCopies=" + tmpRow.DeliveryTypeCopies +
                                ",isPDFPosibitly=" + tmpRow.isPDFPosibitly + ", ContactPersonName='" + tmpRow.ContactPersonName.Trim().Replace("'", "''") +
                                "',Street='" + tmpRow.Street.Trim().Replace("'", "''") + "', House='" + tmpRow.House.Trim().Replace("'", "''") + "', City=" + tmpRow.City +
                                ", ZipCode=" + tmpRow.ZipCode + ", TaDoar='" + tmpRow.TaDoar.Trim().Replace("'", "''") + "', PhoneArea1='" + tmpRow.PhoneArea1.Trim().Replace("'", "''") +
                                "',Phone1='" + tmpRow.Phone1.Trim().Replace("'", "''") + "', PhoneArea2='" + tmpRow.PhoneArea2.Trim().Replace("'", "''") + "', Phone2='" + tmpRow.Phone2.Trim().Replace("'", "''") +
                                "',FaxArea='" + tmpRow.FaxArea.Trim().Replace("'", "''") + "', Fax='" + tmpRow.Fax.Trim().Replace("'", "''") + "', EMail='" + tmpRow.EMail.Trim().Replace("'", "''") +
                                "', UpdateUser='" + tmpRow.UpdateUser.Trim().Replace("'", "''") + "' ,UpdateDate=getdate()" +
            //,AdditionalID='" + tmpRow.AdditionalID + "'" +
                                " where RequesterRowID=" + tmpRow.RequesterRowID;

            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetRequestersBySearch(dsTbl_RequestersForSearch.Tbl_RequestersForSearchRow tmpRow,bool isLogicalMosad)
        {
            SQLComm = "select * from vTbl_Requesters where ";
            if(isLogicalMosad)
                SQLComm+=" Mosad="+tmpRow.Mosad;
            else
                SQLComm += " (Mosad=0 or Mosad=" + tmpRow.Mosad + ")";
            if (tmpRow.RequesterGroup > 0)
                SQLComm += " and RequesterGroup=" + tmpRow.RequesterGroup;
            
            if (tmpRow.RequesterName.Trim().Length > 0)
                SQLComm += " and RequesterName like '%" + tmpRow.RequesterName.Replace("'", "''") + "%'";
            if (tmpRow.isDebt > 0)
                SQLComm += " and isDebt='יש'";
            //if (tmpRow.isPermanent == 0)
            //    SQLComm += " and isPermanent=0";
            SQLComm += " and isDeleted=" + tmpRow.isDeleted;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequesterSearchDPTTables(int Mosad)
        {
            SQLComm = "exec spGetRequesterSearchDPTTables @Mosad=" + Mosad;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            return dsResult;
        }
        public DataSet GetRequesterDPTTables(int Mosad,bool isNewRequester)
        {
            int isNew = isNewRequester ? 1 : 0;
            SQLComm = "exec spGetRequesterDPTTables @Mosad=" + Mosad+",@isNewRequester="+isNew;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            dsResult.Tables[1].TableName = "PaymentTypeAccordingTo";
            dsResult.Tables[2].TableName = "DeliverType";
            dsResult.Tables[3].TableName = "DeliveryTypeCopies";
            dsResult.Tables[4].TableName = "Area1";
            dsResult.Tables[5].TableName = "Area2";
            dsResult.Tables[6].TableName = "FaxArea";
            //dsResult.Tables[7].TableName = "PaymentType";
            
            return dsResult;
        }
        public void UpdateLastDateCallToRequester(int Mosad, int RequesterRowID)
        {
            SQLComm = "update Tbl_Requesters set LastDateCall=getdate()  where  RequesterRowID=" + RequesterRowID;
            objConnect.NonQuery(SQLComm);

        }
        public void DeleteRequester(int RequesterRowID)
        {
            SQLComm = "update Tbl_Requesters set isDeleted=1  where  RequesterRowID=" + RequesterRowID;
            objConnect.NonQuery(SQLComm);

        }
        public void RestoreRequester(int RequesterRowID)
        {
            SQLComm = "update Tbl_Requesters set isDeleted=0  where  RequesterRowID=" + RequesterRowID;
            objConnect.NonQuery(SQLComm);

        }
        public DataSet GetRequesterAdditionalAddresses(int RequesterRowID)
        {
            SQLComm = "select * from vTbl_RequestersAdditionalAddresses where RequesterRowID=" + RequesterRowID+" order by AdditionalName";
            return objConnect.GetProps(SQLComm);
        }
        public void AddAdditionalAddressesToRequester(dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesRow tmpRow)
        {
            SQLComm = "insert into Tbl_RequestersAdditionalAddresses (RequesterRowID, AdditionalName, ContactName, Address, CityCode," +
                    "ZipCode, PhoneArea1, Phone1, PhoneArea2, Phone2, FaxArea, Fax, EMail, TaDoar, UpdateUser) values (" +
                    tmpRow.RequesterRowID + ",'" + tmpRow.AdditionalName.Replace("'", "''") + "','" + tmpRow.ContactName.Replace("'", "''") + "','" +
                    tmpRow.Address.Replace("'", "''") + "'," + tmpRow.CityCode + ",'" + tmpRow.ZipCode.Replace("'", "''") + "','" + tmpRow.PhoneArea1.Replace("'", "''") +
                    "','" + tmpRow.Phone1.Replace("'", "''") + "','" + tmpRow.PhoneArea2.Replace("'", "''") + "','" + tmpRow.Phone2.Replace("'", "''") +
                    "','" + tmpRow.FaxArea.Replace("'", "''") + "','" + tmpRow.Fax.Replace("'", "''") + "','" + tmpRow.EMail.Replace("'", "''") +
                    "','" + tmpRow.TaDoar.Replace("'", "''") + "','" + tmpRow.UpdateUser.Replace("'", "''") + "')";   
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateAdditionalAddressesToRequester(dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesRow tmpRow)
        {
            SQLComm = "update Tbl_RequestersAdditionalAddresses set AdditionalName='" + tmpRow.AdditionalName.Replace("'", "''") + "', ContactName='" + tmpRow.ContactName.Replace("'", "''") +
                    "', Address='" + tmpRow.Address.Replace("'", "''") + "', CityCode=" + tmpRow.CityCode + "," +
                   "ZipCode='" + tmpRow.ZipCode.Replace("'", "''") + "', PhoneArea1='" + tmpRow.PhoneArea1.Replace("'", "''") +
                   "', Phone1='" + tmpRow.Phone1.Replace("'", "''") + "', PhoneArea2='" + tmpRow.PhoneArea2.Replace("'", "''") +
                   "', Phone2='" + tmpRow.Phone2.Replace("'", "''") + "', FaxArea='" + tmpRow.FaxArea.Replace("'", "''") +
                   "', Fax='" + tmpRow.Fax.Replace("'", "''") + "', EMail='" + tmpRow.EMail.Replace("'", "''") +
                   "', TaDoar='" + tmpRow.TaDoar.Replace("'", "''") + "', UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") + "',UpdateDate=getdate() where RowID=" + tmpRow.RowID;
                 
            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_RequestersSub Manage

        public DataSet GetAllRequestersSub(int RequesterRowID)
        {
            SQLComm = "select * from vTbl_RequestersSub where RequesterRowID=" + RequesterRowID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequesterSubProps(int RequesterSubRowID)
        {
            SQLComm = "exec spGetRequesterSubProps @RequesterSubRowID =" + RequesterSubRowID;
            return objConnect.GetProps(SQLComm);
        }
        
        public DataSet AddRequesterSub(dsTbl_RequestersSub.Tbl_RequestersSubRow tmpRow)
        {
            SqlCommand cmd = new SqlCommand("spAddNewRequesterSub", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequesterRowID", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterRowID;
            cmd.Parameters.Add("RequesterSubName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterSubName;
            cmd.Parameters.Add("ContactPersonName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ContactPersonName;
            cmd.Parameters.Add("Street", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Street;
            cmd.Parameters.Add("House", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.House;
            cmd.Parameters.Add("City", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.City;
            cmd.Parameters.Add("ZipCode", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ZipCode;
            cmd.Parameters.Add("TaDoar", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.TaDoar;
            cmd.Parameters.Add("PhoneArea1", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.PhoneArea1;
            cmd.Parameters.Add("Phone1", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone1;
            cmd.Parameters.Add("Phone1Full", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone1Full;
            cmd.Parameters.Add("PhoneArea2", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.PhoneArea2;
            cmd.Parameters.Add("Phone2", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone2;
            cmd.Parameters.Add("Phone2Full", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone2Full;
            cmd.Parameters.Add("FaxArea", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FaxArea;
            cmd.Parameters.Add("Fax", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Fax;
            cmd.Parameters.Add("FaxFull", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FaxFull;
            cmd.Parameters.Add("Email", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Email;
            cmd.Parameters.Add("UpdateUser", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.UpdateUser;
            cmd.Parameters.Add("UpdateDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.UpdateDate;
            cmd.Parameters.Add("IsDeleted", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.IsDeleted;
            return objConnect.Execute(cmd);

            /*SQLComm = "declare @NewRequesterSubCode int ; select @NewRequesterSubCode=ISNULL(max(RequesterCode),0)+1 from dbo.Tbl_Requesters where Mosad=" + tmpRow.Mosad + " ; " +
                       " insert into Tbl_Requesters (Mosad, RequesterCode, RequesterName, RequesterGroup, isPermanent," +
                                 " isPrePay, isNalan, PaymentTypeAccordingTo, DeliveryTypeLetters,DeliveryTypeCopies," +
                                 "isPDFPosibitly, ContactPersonName, Street, House, City, ZipCode, TaDoar, PhoneArea1," +
                                 "Phone1, PhoneArea2, Phone2, FaxArea, Fax, EMail, UpdateUser,AdditionalID) " +
                    " values (" + tmpRow.Mosad + ",@NewRequesterCode" +
                    ",'" + tmpRow.RequesterName.Trim().Replace("'", "''") + "'," + tmpRow.RequesterGroup + "," + tmpRow.isPermanent +
                    "," + tmpRow.isPrePay + "," + tmpRow.isNalan + "," + tmpRow.PaymentTypeAccordingTo + "," + tmpRow.DeliveryTypeLetters + "," + tmpRow.DeliveryTypeCopies +
                    "," + tmpRow.isPDFPosibitly + ",'" + tmpRow.ContactPersonName.Trim().Replace("'", "''") + "','" + tmpRow.Street.Trim().Replace("'", "''") + "','" + tmpRow.House.Trim().Replace("'", "''") + "'," + tmpRow.City +
                    "," + tmpRow.ZipCode + ",'" + tmpRow.TaDoar.Trim().Replace("'", "''") + "','" + tmpRow.PhoneArea1.Trim().Replace("'", "''") + "','" + tmpRow.Phone1.Trim().Replace("'", "''") +
                    "','" + tmpRow.PhoneArea2.Trim().Replace("'", "''") + "','" + tmpRow.Phone2.Trim().Replace("'", "''") + "','" + tmpRow.FaxArea.Trim().Replace("'", "''") + "','" + tmpRow.Fax.Trim().Replace("'", "''") +
                    "','" + tmpRow.EMail.Trim().Replace("'", "''") + "','" + tmpRow.UpdateUser.Trim().Replace("'", "''") + "','" + tmpRow.AdditionalID.Trim() + "' ) ; " +
                    "select @@IDENTITY as RequesterSubRowID,@NewRequesterCode as NewRequesterSubCode";
            return objConnect.GetProps(SQLComm);*/
        }

        public void UpdateRequesterSub(dsTbl_RequestersSub.Tbl_RequestersSubRow tmpRow)
        {
            SqlCommand cmd = new SqlCommand("spUpdateRequesterSub", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequesterSubRowID", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterSubRowID;
            cmd.Parameters.Add("RequesterSubName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterSubName;
            cmd.Parameters.Add("ContactPersonName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ContactPersonName;
            cmd.Parameters.Add("Street", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Street;
            cmd.Parameters.Add("House", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.House;
            cmd.Parameters.Add("City", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.City;
            cmd.Parameters.Add("ZipCode", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ZipCode;
            cmd.Parameters.Add("TaDoar", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.TaDoar;
            cmd.Parameters.Add("PhoneArea1", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.PhoneArea1;
            cmd.Parameters.Add("Phone1", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone1;
            cmd.Parameters.Add("Phone1Full", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone1Full;
            cmd.Parameters.Add("PhoneArea2", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.PhoneArea2;
            cmd.Parameters.Add("Phone2", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone2;
            cmd.Parameters.Add("Phone2Full", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Phone2Full;
            cmd.Parameters.Add("FaxArea", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FaxArea;
            cmd.Parameters.Add("Fax", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Fax;
            cmd.Parameters.Add("FaxFull", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FaxFull;
            cmd.Parameters.Add("Email", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Email;
            cmd.Parameters.Add("UpdateUser", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.UpdateUser;
            cmd.Parameters.Add("UpdateDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.UpdateDate;
            cmd.Parameters.Add("IsDeleted", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.IsDeleted;
            objConnect.ExecuteNonQuery(cmd);            
        }

        //public void UpdateRequesterSubAdditionalID(int RequesterSubRowID, string AdditionalID)
        //{
        //    SQLComm = "update Tbl_RequestersSub  set AdditionalID='" + AdditionalID + "' where  RequesterSubRowID=" + RequesterSubRowID;
        //    objConnect.NonQuery(SQLComm);
        //}

        public void DeleteRequesterSub(int Mosad, int RequesterSubRowID)
        {
            SQLComm = "delete from Tbl_RequestersSub  where  RequesterSubRowID=" + RequesterSubRowID;
            objConnect.NonQuery(SQLComm);
        }
        /*public void UpdateRequesterSub(dsTbl_RequestersSub.Tbl_RequestersSubRow tmpRow)
        {

            SQLComm = "update Tbl_Requesters set  RequesterName='" + tmpRow.RequesterName.Trim().Replace("'", "''") + "', RequesterGroup=" + tmpRow.RequesterGroup + ", isPermanent=" + tmpRow.isPermanent +
                                 ", isPrePay=" + tmpRow.isPrePay + ", isNalan=" + tmpRow.isNalan + ", PaymentTypeAccordingTo=" + tmpRow.PaymentTypeAccordingTo +
                                 ", DeliveryTypeLetters=" + tmpRow.DeliveryTypeLetters + ", DeliveryTypeCopies=" + tmpRow.DeliveryTypeCopies +
                                ",isPDFPosibitly=" + tmpRow.isPDFPosibitly + ", ContactPersonName='" + tmpRow.ContactPersonName.Trim().Replace("'", "''") +
                                "',Street='" + tmpRow.Street.Trim().Replace("'", "''") + "', House='" + tmpRow.House.Trim().Replace("'", "''") + "', City=" + tmpRow.City +
                                ", ZipCode=" + tmpRow.ZipCode + ", TaDoar='" + tmpRow.TaDoar.Trim().Replace("'", "''") + "', PhoneArea1='" + tmpRow.PhoneArea1.Trim().Replace("'", "''") +
                                "',Phone1='" + tmpRow.Phone1.Trim().Replace("'", "''") + "', PhoneArea2='" + tmpRow.PhoneArea2.Trim().Replace("'", "''") + "', Phone2='" + tmpRow.Phone2.Trim().Replace("'", "''") +
                                "',FaxArea='" + tmpRow.FaxArea.Trim().Replace("'", "''") + "', Fax='" + tmpRow.Fax.Trim().Replace("'", "''") + "', EMail='" + tmpRow.EMail.Trim().Replace("'", "''") +
                                "', UpdateUser='" + tmpRow.UpdateUser.Trim().Replace("'", "''") + "' ,UpdateDate=getdate()" +
                //,AdditionalID='" + tmpRow.AdditionalID + "'" +
                                " where RequesterRowID=" + tmpRow.RequesterRowID;

            objConnect.NonQuery(SQLComm);
        }*/
        /*public DataSet GetRequestersSubBySearch(dsTbl_RequestersSubForSearch.Tbl_RequestersSubForSearchRow tmpRow, int RequesterRowID)
        {
            SQLComm = "select * from vTbl_RequestersSub where ";
            if (tmpRow.RequesterSubName.Trim().Length > 0)
                SQLComm += "RequesterName like '%" + tmpRow.RequesterSubName.Replace("'", "''") + "%'";
            SQLComm += " and isDeleted=" + tmpRow.isDeleted;
            return objConnect.GetProps(SQLComm);
        }*/
        /*public DataSet GetRequesterSubSearchDPTTables(int Mosad)
        {
            SQLComm = "exec spGetRequesterSubSearchDPTTables @Mosad=" + Mosad;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            return dsResult;
        }*/
        public DataSet GetRequesterSubDPTTables(bool isNewRequesterSub)
        {
            int isNew = isNewRequesterSub ? 1 : 0;
            SQLComm = "exec spGetRequesterSubDPTTables @isNewRequesterSub=" + isNew;
            DataSet dsResult = objConnect.GetProps(SQLComm);            
            dsResult.Tables[0].TableName = "Area1";
            dsResult.Tables[1].TableName = "Area2";
            dsResult.Tables[2].TableName = "FaxArea";            

            return dsResult;
        }
        /*public void UpdateLastDateCallToRequesterSub(int Mosad, int RequesterSubRowID)
        {
            SQLComm = "update Tbl_RequestersSub set LastDateCall=getdate()  where  RequesterSubRowID=" + RequesterSubRowID;
            objConnect.NonQuery(SQLComm);

        }*/
        public void DeleteRequesterSub(int RequesterSubRowID)
        {
            SQLComm = "update Tbl_RequestersSub set isDeleted=1  where  RequesterSubRowID=" + RequesterSubRowID;
            objConnect.NonQuery(SQLComm);

        }
        public void RestoreRequesterSub(int RequesterSubRowID)
        {
            SQLComm = "update Tbl_RequestersSub set isDeleted=0  where  RequesterSubRowID=" + RequesterSubRowID;
            objConnect.NonQuery(SQLComm);

        }
        /*public DataSet GetRequesterSubAdditionalAddresses(int RequesterSubRowID)
        {
            SQLComm = "select * from vTbl_RequestersSubAdditionalAddresses where RequesterSubRowID=" + RequesterSubRowID + " order by AdditionalName";
            return objConnect.GetProps(SQLComm);
        }
        public void AddAdditionalAddressesToRequesterSub(dsTbl_RequestersSubAdditionalAddresses.Tbl_RequestersSubAdditionalAddressesRow tmpRow)
        {
            SQLComm = "insert into Tbl_RequestersAdditionalAddresses (RequesterRowID, AdditionalName, ContactName, Address, CityCode," +
                    "ZipCode, PhoneArea1, Phone1, PhoneArea2, Phone2, FaxArea, Fax, EMail, TaDoar, UpdateUser) values (" +
                    tmpRow.RequesterRowID + ",'" + tmpRow.AdditionalName.Replace("'", "''") + "','" + tmpRow.ContactName.Replace("'", "''") + "','" +
                    tmpRow.Address.Replace("'", "''") + "'," + tmpRow.CityCode + ",'" + tmpRow.ZipCode.Replace("'", "''") + "','" + tmpRow.PhoneArea1.Replace("'", "''") +
                    "','" + tmpRow.Phone1.Replace("'", "''") + "','" + tmpRow.PhoneArea2.Replace("'", "''") + "','" + tmpRow.Phone2.Replace("'", "''") +
                    "','" + tmpRow.FaxArea.Replace("'", "''") + "','" + tmpRow.Fax.Replace("'", "''") + "','" + tmpRow.EMail.Replace("'", "''") +
                    "','" + tmpRow.TaDoar.Replace("'", "''") + "','" + tmpRow.UpdateUser.Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateAdditionalAddressesToRequesterSub(dsTbl_RequestersSubAdditionalAddresses.Tbl_RequestersSubAdditionalAddressesRow tmpRow)
        {
            SQLComm = "update Tbl_RequestersAdditionalAddresses set AdditionalName='" + tmpRow.AdditionalName.Replace("'", "''") + "', ContactName='" + tmpRow.ContactName.Replace("'", "''") +
                    "', Address='" + tmpRow.Address.Replace("'", "''") + "', CityCode=" + tmpRow.CityCode + "," +
                   "ZipCode='" + tmpRow.ZipCode.Replace("'", "''") + "', PhoneArea1='" + tmpRow.PhoneArea1.Replace("'", "''") +
                   "', Phone1='" + tmpRow.Phone1.Replace("'", "''") + "', PhoneArea2='" + tmpRow.PhoneArea2.Replace("'", "''") +
                   "', Phone2='" + tmpRow.Phone2.Replace("'", "''") + "', FaxArea='" + tmpRow.FaxArea.Replace("'", "''") +
                   "', Fax='" + tmpRow.Fax.Replace("'", "''") + "', EMail='" + tmpRow.EMail.Replace("'", "''") +
                   "', TaDoar='" + tmpRow.TaDoar.Replace("'", "''") + "', UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") + "',UpdateDate=getdate() where RowID=" + tmpRow.RowID;

            objConnect.NonQuery(SQLComm);
        }*/
        #endregion

        #region Tbl_StatusRequest Manage

        public DataSet GetAllRequestStatuses()
        {
            SQLComm = "select * from Tbl_StatusRequest ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequestStatus(int StatusCode, string StatusDesc)
        {
            SQLComm = "insert into Tbl_StatusRequest (StatusCode, StatusDesc) " +
                    " select " + StatusCode + ",'" + StatusDesc.Trim().Replace("'", "''") + "' " +
                    " where not exists ( select * from Tbl_StatusRequest where StatusCode=" + StatusCode + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequestStatus(int StatusCode)
        {
            SQLComm = "delete from Tbl_StatusRequest  where StatusCode=" + StatusCode;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequestStatus(int StatusCode, string StatusDesc)
        {
            SQLComm = "update Tbl_StatusRequest set  StatusDesc='" + StatusDesc.Trim().Replace("'", "''") + "' where StatusCode=" + StatusCode;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugZakaut Manage
        public int GetManualZakautCodeBySugZakaut(int zakautCode)
        {
            SqlCommand cmd = new SqlCommand("spGetManualZakautCodeBySugZakaut", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ZakautCode", zakautCode);

            object result = objConnect.ExecuteScalar(cmd);

            if (result == null || result == DBNull.Value)
                return 10;

            return Convert.ToInt32(result);
        }

        #endregion

        #region Tbl_SugRequestReason Manage

        public DataSet GetAllRequestReasonTypes()
        {
            SQLComm = "select * from Tbl_SugRequestReason ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequestReasonType(int ReasonCode, string ReasonDesc, int RequestStatus)
        {
            SQLComm = "insert into Tbl_SugRequestReason (ReasonCode, ReasonDesc, RequestStatus) " +
                    " select " + ReasonCode + ",'" + ReasonDesc.Trim().Replace("'", "''") + "'," +RequestStatus +
                    " where not exists ( select * from Tbl_SugRequestReason where StatusCode=" + ReasonCode + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequestReasonType(int ReasonCode)
        {
            SQLComm = "delete from Tbl_SugRequestReason  where ReasonCode=" + ReasonCode;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequestReasonType(int ReasonCode, string ReasonDesc, int RequestStatus)
        {
            SQLComm = "update Tbl_SugRequestReason set  ReasonDesc='" + ReasonDesc.Trim().Replace("'", "''") + "',RequestStatus=" + RequestStatus + " where ReasonCode=" + ReasonCode;

            objConnect.NonQuery(SQLComm);
        }
       
        #endregion

        #region Tbl_SugRequestToTransfer Manage

        public DataSet GetAllRequestToTransferTypes()
        {
            SQLComm = "select * from Tbl_SugRequestToTransfer ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddRequestToTransferType(int RequestTransferType, string TransferName)
        {
            SQLComm = "insert into Tbl_SugRequestToTransfer (RequestTransferType, TransferName) " +
                    " select " + RequestTransferType + ",'" + TransferName.Trim().Replace("'", "''") + "' " +
                    " where not exists ( select * from Tbl_SugRequestToTransfer where RequestTransferType=" + RequestTransferType + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequestToTransferType(int RequestTransferType)
        {
            SQLComm = "delete from Tbl_SugRequestToTransfer  where RequestTransferType=" + RequestTransferType;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequestToTransferType(int RequestTransferType, string TransferName)
        {
            SQLComm = "update Tbl_SugRequestToTransfer set  TransferName='" + TransferName.Trim().Replace("'", "''") + "' where RequestTransferType=" + RequestTransferType;

            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetTrasferToForRequest(long RequestID)
        {
            SQLComm = "exec spGetRequestTransferToTypes @RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        public short GetFormStatusIndication(short StatusCode)
        {
            SqlCommand cmd = new SqlCommand("spGetFormStatusIndication", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("StatusCode", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = StatusCode;
            cmd.Parameters.Add("Indication", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Direction = ParameterDirection.Output;            

            objConnect.ExecuteNonQuery(cmd);
            return short.Parse(cmd.Parameters["Indication"].Value.ToString());

            //return int.Parse(dsResult.Tables[0].Rows[0][0].ToString()) == 1;

        }
        
        //get specific requester debts
        public DataSet GetRequesterDebts(int RequesterRowID, int Mosad)
        {

            SQLComm = "select * from  vRequesterDebts where RequesterRowID=" + RequesterRowID +" and Mosad="+Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequesterDebtsForPerson(long TZNumber, int Mosad)
        {

            SQLComm = "select * from  vRequesterDebts where RequesterGroup in (1,20) and TZNUmber=" + TZNumber + " and(Mosad="+Mosad+" or Mosad in (select mosad from Tbl_MosadotToLogicalMosad where LogicalMosad="+Mosad+"))";
            return objConnect.GetProps(SQLComm);
        }
        //get shipping types
        public DataSet GetShippingTypes()
        {
            SQLComm = "select * from  vShippingTarifs ";
            return objConnect.GetProps(SQLComm);
        }
        //get shipping cost
        public decimal GetShippingCost(int TarifCode)
        {
            decimal TarifCost = 0;
            SQLComm = "select top 1 TotalCost from dbo.Tbl_Taarifim  where TaarifType="+TarifCode+" and getdate()>ValidSince order by ValidSince desc ";
            DataTable tblTemp = objConnect.GetProps(SQLComm).Tables[0];
            if (tblTemp.Rows.Count > 0)
                TarifCost = decimal.Parse(tblTemp.Rows[0]["TotalCost"].ToString());
            return TarifCost; 
        }

        public void UpdateRequesterPaymentTypes(long RequesterID, string[] FileList)
        {
            SQLComm = "delete from Tbl_RequestersToPaymentTypes where RequesterID=" + RequesterID + " ; ";
            for (int i = 0; i < FileList.Length; i++)
            {
                SQLComm += "insert into Tbl_RequestersToPaymentTypes (RequesterID, PaymentType) values (" + RequesterID + "," + FileList[i] + ") ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        #region Attachment Types

        //get attachment Types
        public DataSet GetAttachmentTypes()
        {
            SQLComm = "select * from  dbo.Tbl_SugAttachments ";
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetParamValueByRequesterGroup(int requesterGroupCode)
        {
            SqlCommand cmd = new SqlCommand("sp_GetParamValueByRequesterGroup", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@requesterGroupCode ", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = requesterGroupCode;


            return objConnect.Execute(cmd);
           
        }

        public DataSet VerifyAttachmenttype(long RequestID)
        {
            SQLComm = "select AttachmentType from  Tbl_RequestAttachments where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetFileProps(long RequestID)
        {
            SQLComm = "select distinct Rs.RequesterCode,case when   R.RequesterSimuhin = '' then  ''  else R.RequesterSimuhin END as RequesterSimuhin, R.RequestNumber" +
                       " from Requests R join Tbl_Requesters Rs on R.RequesterRowID = Rs.RequesterRowID"+
                        " where R.RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet AddAttachmentToRequest(long RequestID, string AttachName, int AttachmentType, string FileName, string UserName)
        {
            //SQLComm = "insert into dbo.Tbl_RequestAttachments (RequestID, AttachmentType, AttachmentDesc, FileName, CreateUser) "+
            //            " values (" + RequestID + "," + AttachmentType + ",'" + AttachName.Replace("'","''")+ "','"+FileName.Replace("'","''")+"','"+UserName.Replace("'","''")+"')";
            //objConnect.NonQuery(SQLComm);



            SqlCommand cmd = new SqlCommand("spAddAttachmentToRequest", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("@AttachName", SqlDbType.VarChar, 100);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = AttachName;
            cmd.Parameters.Add("@AttachmentType", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = AttachmentType;
            cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 256);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FileName;
            cmd.Parameters.Add("@UserName", SqlDbType.VarChar, 30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;


            return objConnect.Execute(cmd);
        }
        public DataSet GetAttachmentsForRequest(long RequestID)
        {
            SQLComm = "select * from  dbo.vTbl_RequestAttachments where RequestID="+RequestID;
            return objConnect.GetProps(SQLComm);
        }
        public void DeleteAttachmentFromRequest(long AttachmentID)
        {
            SQLComm = "delete from dbo.Tbl_RequestAttachments where AttachmentID="+AttachmentID;
            objConnect.NonQuery(SQLComm);
        }
        #endregion

        
    }
}
