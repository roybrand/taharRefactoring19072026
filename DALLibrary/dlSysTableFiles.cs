using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary.DataSets;

namespace DALLibrary
{
    public class dlSysTableFiles
    {
                
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlSysTableFiles()
        {
            objConnect = new DBConnect();
        }
        #region Tbl_SugDelivery Manage

        public DataSet GetAllDeliveryTypes()
        {
            SQLComm = "select * from Tbl_SugDelivery ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddDeliveryType( string DeliveryDesc)
        {
            SQLComm = "insert into Tbl_SugDelivery (DeliveryType, DeliveryDesc) " +
                    " select (select isnull(max(DeliveryType),0)+1 from Tbl_SugDelivery),'" + DeliveryDesc.Trim().Replace("'", "''") +
                    "'";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteDeliveryType(int DeliveryType)
        {
            SQLComm = "delete from Tbl_SugDelivery  where DeliveryType=" + DeliveryType ;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateDeliveryType(int DeliveryType, string DeliveryDesc)
        {
            SQLComm = "update Tbl_SugDelivery set DeliveryDesc='" + DeliveryDesc.Trim().Replace("'", "''") +
                        "'  where DeliveryType=" + DeliveryType ;

            objConnect.NonQuery(SQLComm);
        }
       
        #endregion

        #region Tbl_SugDeliveryActivities Manage

        public DataSet GetDeliveryActivityTypes()
        {
            SQLComm = "select * from Tbl_SugDeliveryActivities ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDeliveriesForActivityType(int ActivityType)
        {
            SQLComm = "select * from vTbl_SugDeliveriesForActivities where  ActivityCode=" + ActivityType + "; ";
            SQLComm += "select * from Tbl_SugDelivery where DeliveryType not in (select DeliveryType from Tbl_SugDeliveriesForActivities where ActivityCode=" + ActivityType + ")";
            return objConnect.GetProps(SQLComm);
        }
        public void AddDeliveryActivityType(string Name)
        {
            SQLComm = "insert into Tbl_SugDeliveryActivities (ActivityCode, ActivityDesc) " +
                    " select (select isnull(max(ActivityCode),0)+1 from Tbl_SugDeliveryActivities),'" + Name.Trim().Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
        public void DeletDeliveryActivityType(int Code)
        {
            SQLComm = "delete from Tbl_SugDeliveryActivities  where ActivityCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateDeliveryActivityType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugDeliveryActivities set  ActivityDesc='" + Name.Trim().Replace("'", "''") +
                        "' where ActivityCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        public void DeleteDeliveryTypeForActivity(int ActivityCode, string[] DeliveryTypes)
        {
            for (int i = 0; i < DeliveryTypes.Length; i++)
            {
                SQLComm += "delete from Tbl_SugDeliveriesForActivities  where DeliveryType=" + DeliveryTypes[i] + " and ActivityCode=" + ActivityCode +" ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        public void AddDeliveryTypeForActivity(int ActivityCode,string [] DeliveryTypes)
        {
            for (int i = 0; i < DeliveryTypes.Length; i++)
            {
                SQLComm += "insert into Tbl_SugDeliveriesForActivities (DeliveryType,ActivityCode ) select " + DeliveryTypes[i] + "," + ActivityCode +
                 " where not exists ( select * from  Tbl_SugDeliveriesForActivities where DeliveryType=" + DeliveryTypes[i] + " and ActivityCode=" + ActivityCode + ") ; ";
 
            }
             objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugFile Manage

        public DataSet GetFileTypes()
        {
            SQLComm = "select * from Tbl_SugFile ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFileType(string Name)
        {
            SQLComm = "insert into Tbl_SugFile (FileType, FileTypeDesc) " +
                    " select (select isnull(max(FileType),0)+1 from Tbl_SugFile),'" + Name.Trim().Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFileType(int Code)
        {
            SQLComm = "delete from Tbl_SugFile  where FileType=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFileType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugFile set  FileTypeDesc='" + Name.Trim().Replace("'", "''") +"' where FileType=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugFileLocation Manage

        public DataSet GetFileLocationTypes()
        {
            SQLComm = "select * from Tbl_SugFileLocation ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFileLocationType(string Name)
        {
            SQLComm = "insert into Tbl_SugFileLocation (FileLocationType, FileLocationDesc) " +
                    " select (select isnull(max(FileLocationType),0)+1 from Tbl_SugFileLocation ),'" + Name.Trim().Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFileLocationType(int Code)
        {
            SQLComm = "delete from Tbl_SugFileLocation  where FileLocationType=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFileLocationType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugFileLocation set  FileLocationDesc='" + Name.Trim().Replace("'", "''") +"' where FileLocationType=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugFilePrint Manage

        public DataSet GetFilePrintTypes()
        {
            SQLComm = "select * from Tbl_SugFilePrint ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFilePrintType(string Name)
        {
            SQLComm = "insert into Tbl_SugFilePrint (PrintOption, OptionDesc) " +
                    " select (select isnull(max(FileLocationType),0)+1 from Tbl_SugFilePrint ),'" + Name.Trim().Replace("'", "''") + "' ";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFilePrintType(int Code)
        {
            SQLComm = "delete from Tbl_SugFilePrint  where PrintOption=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFilePrintType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugFilePrint set  OptionDesc='" + Name.Trim().Replace("'", "''") + "' where PrintOption=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugTarget4CopyWaiting Manage

        public DataSet GetTarget4CopyWaitingTypes()
        {
            SQLComm = "select * from Tbl_SugTarget4CopyWaiting ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddTarget4CopyWaitingType( string Name)
        {
            SQLComm = "insert into Tbl_SugTarget4CopyWaiting (Target4CopyType, TargetDesc) " +
                    " select (select isnull(max(FileLocationType),0)+1 from Tbl_SugTarget4CopyWaiting ),'" + Name.Trim().Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteTarget4CopyWaitingType(int Code)
        {
            SQLComm = "delete from Tbl_SugTarget4CopyWaiting  where Target4CopyType=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateTarget4CopyWaitingType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugTarget4CopyWaiting set  TargetDesc='" + Name.Trim().Replace("'", "''") + "' where Target4CopyType=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_StatusPDF Manage

        public DataSet GetAllStatusPDFs()
        {
            SQLComm = "select * from Tbl_StatusPDF ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddStatusPDF( string Name)
        {
            SQLComm = "insert into Tbl_StatusPDF (StatusCode, StatusDesc) " +
                    " select (select isnull(max(FileLocationType),0)+1 from Tbl_StatusPDF ),'" + Name.Trim().Replace("'", "''") + "' ";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteStatusPDF(int Code)
        {
            SQLComm = "delete from Tbl_StatusPDF  where StatusCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateStatusPDF(int Code, string Name)
        {
            SQLComm = "update Tbl_StatusPDF set  StatusDesc='" + Name.Trim().Replace("'", "''") + "' where StatusCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion


    }
}
