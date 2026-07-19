using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary;
using DALLibrary.DataSets;

namespace BLLibrary
{
    public class blSysTableFiles
    {
        private dlSysTableFiles objSysTableFiles;
        public blSysTableFiles()
        {
            objSysTableFiles = new dlSysTableFiles();
        }
        #region Tbl_SugDelivery Manage

        public DataSet GetAllDeliveryTypes()
        {
            return objSysTableFiles.GetAllDeliveryTypes();
        }
        public void AddDeliveryType(string DeliveryDesc)
        {
            objSysTableFiles.AddDeliveryType(DeliveryDesc);
        }
        public void DeleteDeliveryType(int DeliveryType)
        {
            objSysTableFiles.DeleteDeliveryType(DeliveryType);
        }
        public void UpdateDeliveryType(int DeliveryType,string DeliveryDesc)
        {
            objSysTableFiles.UpdateDeliveryType(DeliveryType,DeliveryDesc);
        }
       
        #endregion

        #region Tbl_SugDeliveryActivities Manage

        public DataSet GetDeliveryActivityTypes()
        {
            return objSysTableFiles.GetDeliveryActivityTypes();
        }
        public DataSet GetDeliveriesForActivityType(int ActivityType)
        {
            return objSysTableFiles.GetDeliveriesForActivityType(ActivityType);
        }
        public void AddDeliveryActivityType(string Name)
        {
            objSysTableFiles.AddDeliveryActivityType(Name);
        }
        public void DeletDeliveryActivityType(int Code)
        {
            objSysTableFiles.DeletDeliveryActivityType(Code);
        }
        public void UpdateDeliveryActivityType(int Code, string Name)
        {
            objSysTableFiles.UpdateDeliveryActivityType(Code,Name);
        }
        public void DeleteDeliveryTypeForActivity(int ActivityCode, string[] DeliveryTypes)
        {
            objSysTableFiles.DeleteDeliveryTypeForActivity(ActivityCode, DeliveryTypes);
        }
        public void AddDeliveryTypeForActivity(int ActivityCode, string [] DeliveryTypes)
        {
            objSysTableFiles.AddDeliveryTypeForActivity(ActivityCode, DeliveryTypes);
        }
        #endregion

        #region Tbl_SugFile Manage

        public DataSet GetFileTypes()
        {
            return objSysTableFiles.GetFileTypes();
        }
        public void AddFileType(string Name)
        {
            objSysTableFiles.AddFileType(Name);
        }
        public void DeleteFileType(int Code)
        {
            objSysTableFiles.DeleteFileType(Code);
        }
        public void UpdateFileType(int Code, string Name)
        {
            objSysTableFiles.UpdateFileType(Code, Name);
        }
        #endregion

        #region Tbl_SugFileLocation Manage

        public DataSet GetFileLocationTypes()
        {
            return objSysTableFiles.GetFileLocationTypes();
        }
        public void AddFileLocationType(string Name)
        {
            objSysTableFiles.AddFileLocationType(Name);
        }
        public void DeleteFileLocationType(int Code)
        {
            objSysTableFiles.DeleteFileLocationType(Code);
        }
        public void UpdateFileLocationType(int Code, string Name)
        {
            objSysTableFiles.UpdateFileLocationType(Code, Name);
        }
        #endregion

        #region Tbl_SugFilePrint Manage

        public DataSet GetFilePrintTypes()
        {
            return objSysTableFiles.GetFilePrintTypes();
        }
        public void AddFilePrintType(int Code, string Name)
        {
            objSysTableFiles.AddFilePrintType(Name);
        }
        public void DeleteFilePrintType(int Code)
        {
            objSysTableFiles.DeleteFilePrintType(Code);
        }
        public void UpdateFilePrintType(int Code, string Name)
        {
            objSysTableFiles.UpdateFilePrintType(Code, Name);
        }
        #endregion

        #region Tbl_SugTarget4CopyWaiting Manage

        public DataSet GetTarget4CopyWaitingTypes()
        {
            return objSysTableFiles.GetTarget4CopyWaitingTypes();
        }
        public void AddTarget4CopyWaitingType(int Code, string Name)
        {
            objSysTableFiles.AddTarget4CopyWaitingType(Name);
        }
        public void DeleteTarget4CopyWaitingType(int Code)
        {
            objSysTableFiles.DeleteTarget4CopyWaitingType(Code);
        }
        public void UpdateTarget4CopyWaitingType(int Code, string Name)
        {
            objSysTableFiles.UpdateTarget4CopyWaitingType(Code, Name);
        }
        #endregion

        #region Tbl_StatusPDF Manage

        public DataSet GetAllStatusPDFs()
        {
            return objSysTableFiles.GetAllStatusPDFs();
        }
        public void AddStatusPDF(int Code, string Name)
        {
            objSysTableFiles.AddStatusPDF(Name);
        }
        public void DeleteStatusPDF(int Code)
        {
            objSysTableFiles.DeleteStatusPDF(Code);
        }
        public void UpdateStatusPDF(int Code, string Name)
        {
            objSysTableFiles.UpdateStatusPDF(Code, Name);
        }
        #endregion

    }
}
