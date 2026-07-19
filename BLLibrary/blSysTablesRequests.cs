using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;

namespace BLLibrary
{
    public class blSysTablesRequests
    {

        public static dsTbl_Requesters Tbl_RequestersDS = new dsTbl_Requesters();
        public static dsTbl_Requesters.Tbl_RequestersDataTable Tbl_RequestersTable = new dsTbl_Requesters.Tbl_RequestersDataTable();
        public static dsTbl_Requesters.Tbl_RequestersRow Tbl_RequestersRow = Tbl_RequestersTable.NewTbl_RequestersRow();

        public static dsTbl_RequestersForSearch Tbl_RequestersForSearchDS = new dsTbl_RequestersForSearch();
        public static dsTbl_RequestersForSearch.Tbl_RequestersForSearchDataTable Tbl_RequestersForSearchTable = new dsTbl_RequestersForSearch.Tbl_RequestersForSearchDataTable();
        public static dsTbl_RequestersForSearch.Tbl_RequestersForSearchRow Tbl_RequestersForSearchRow = Tbl_RequestersForSearchTable.NewTbl_RequestersForSearchRow();

        public static dsTbl_RequestersAdditionalAddresses Tbl_RequestersAdditionalAddressesDS = new dsTbl_RequestersAdditionalAddresses();
        public static dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesDataTable Tbl_RequestersAdditionalAddressesTable = new dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesDataTable();
        public static dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesRow Tbl_RequestersAdditionalAddressesRow = Tbl_RequestersAdditionalAddressesTable.NewTbl_RequestersAdditionalAddressesRow();

        private dlSysTablesRequests objSysTablesRequests;

        public blSysTablesRequests()
        {
            objSysTablesRequests = new dlSysTablesRequests();
        }

        #region Tbl_RequesterGroups Manage

        public DataSet GetAllRequesterGroups()
        {
            return objSysTablesRequests.GetAllRequesterGroups();
        }
        public void AddRequesterGroup(string GroupDesc, int RequseterSuperGroup)
        {
            objSysTablesRequests.AddRequesterGroup( GroupDesc, RequseterSuperGroup);
        }
        public void DeleteRequesterGroup(int RequesterGroup)
        {
            objSysTablesRequests.DeleteRequesterGroup(RequesterGroup);
        }
        public void UpdateRequesterGroup(int RequesterGroup, string GroupDesc, int RequseterSuperGroup)
        {
            objSysTablesRequests.UpdateRequesterGroup(RequesterGroup, GroupDesc, RequseterSuperGroup);
        }
        public DataSet GetRequesterGroupProps(int GroupCode)
        {
            return objSysTablesRequests.GetRequesterGroupProps(GroupCode);
        }
        #endregion

        #region Tbl_RequesterSuperGroups Manage

        public DataSet GetAllRequesterSuperGroups()
        {
            return objSysTablesRequests.GetAllRequesterSuperGroups();
        }
        public DataSet GetRequesterGroupsToSuperGroups(int SuperGroup)
        {
            return objSysTablesRequests.GetRequesterGroupsToSuperGroups(SuperGroup);
        }
        public void AddRequesterSuperGroup(string GroupDesc)
        {
            objSysTablesRequests.AddRequesterSuperGroup( GroupDesc);
        }
        public void DeleteRequesterSuperGroup(int SuperGroup)
        {
            objSysTablesRequests.DeleteRequesterSuperGroup(SuperGroup);
        }
        public void UpdateRequesterSuperGroup(int SuperGroup, string GroupDesc)
        {
            objSysTablesRequests.UpdateRequesterSuperGroup(SuperGroup, GroupDesc);
        }
        #endregion

        #region Tbl_Requesters Manage

        public DataSet GetAllRequesters()
        {
            return objSysTablesRequests.GetAllRequesters();
        }
        public DataSet GetRequesterProps(int Mosad, int RequesterRowID)
        {
            return objSysTablesRequests.GetRequesterProps(Mosad, RequesterRowID);
        }
        public DataSet GetRequesterpaymentTypes(int Mosad, int RequesterRowID, int RequesterGroup)
        {
            return objSysTablesRequests.GetRequesterpaymentTypes(Mosad, RequesterRowID, RequesterGroup);
        }
        public DataSet AddRequester(dsTbl_Requesters.Tbl_RequestersRow tmpRow)
        {
            return objSysTablesRequests.AddRequester(tmpRow);
        }
        public void UpdateRequesterAdditionalID(int RequesterRowID, string AdditionalID)
        {
            objSysTablesRequests.UpdateRequesterAdditionalID(RequesterRowID, AdditionalID);
        }
        public void DeleteRequester(int Mosad, int RequesterRowID)
        {
            objSysTablesRequests.DeleteRequester(Mosad, RequesterRowID);
        }
        public void UpdateRequester(dsTbl_Requesters.Tbl_RequestersRow tmpRow)
        {
            objSysTablesRequests.UpdateRequester(tmpRow);
        }
        public DataSet GetRequestersBySearch(dsTbl_RequestersForSearch.Tbl_RequestersForSearchRow tmpRow, bool isLogicalMosad)
        {
            return objSysTablesRequests.GetRequestersBySearch(tmpRow, isLogicalMosad);
        }

        public DataSet GetRequesterSearchDPTTables(int Mosad)
        {
            return objSysTablesRequests.GetRequesterSearchDPTTables(Mosad);
        }
        public DataSet GetRequesterDPTTables(int Mosad, bool isNewRequester)
        {
            return objSysTablesRequests.GetRequesterDPTTables(Mosad, isNewRequester);
        }
        public void UpdateLastDateCallToRequester(int Mosad, int RequesterRowID)
        {
            objSysTablesRequests.UpdateLastDateCallToRequester(Mosad, RequesterRowID);
        }
        public void DeleteRequester(int RequesterRowID)
        {
            objSysTablesRequests.DeleteRequester(RequesterRowID);

        }

        public void AddAdditionalAddressesToRequester(dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesRow tmpRow)
        {
            objSysTablesRequests.AddAdditionalAddressesToRequester(tmpRow);
        }

        public void UpdateAdditionalAddressesToRequester(dsTbl_RequestersAdditionalAddresses.Tbl_RequestersAdditionalAddressesRow tmpRow)
        {
            objSysTablesRequests.UpdateAdditionalAddressesToRequester(tmpRow);
        }

        public DataSet GetRequesterAdditionalAddresses(int RequesterRowID)
        {
            return objSysTablesRequests.GetRequesterAdditionalAddresses(RequesterRowID);
        }

        public void RestoreRequester(int RequesterRowID)
        {
            objSysTablesRequests.RestoreRequester(RequesterRowID);
        }
        #endregion

        #region Tbl_RequetersSub_Manage
        public DataSet GetAllRequestersSub(int RequesterRowID)
        {
            return objSysTablesRequests.GetAllRequestersSub(RequesterRowID);
        }
        public DataSet GetRequesterSubProps(int RequesterRowID)
        {
            return objSysTablesRequests.GetRequesterSubProps(RequesterRowID);
        }

        public DataSet AddRequesterSub(dsTbl_RequestersSub.Tbl_RequestersSubRow tmpRow)
        {
            return objSysTablesRequests.AddRequesterSub(tmpRow);
        }
        public void UpdateRequesterSub(dsTbl_RequestersSub.Tbl_RequestersSubRow tmpRow)
        {
            objSysTablesRequests.UpdateRequesterSub(tmpRow);
        }
        public void DeleteRequesterSub(int Mosad, int RequesterRowID)
        {
            objSysTablesRequests.DeleteRequesterSub(Mosad, RequesterRowID);
        }
        /*public void UpdateRequesterSub(dsTbl_RequestersSub.Tbl_RequestersSubRow tmpRow)
        {
            objSysTablesRequests.UpdateRequesterSub(tmpRow);
        }
        public DataSet GetRequestersSubBySearch(dsTbl_RequestersSubForSearch.Tbl_RequestersSubForSearchRow tmpRow, bool isLogicalMosad)
        {
            return objSysTablesRequests.GetRequestersSubBySearch(tmpRow, isLogicalMosad);
        }

        public DataSet GetRequesterSubSearchDPTTables(int Mosad)
        {
            return objSysTablesRequests.GetRequesterSubSearchDPTTables(Mosad);
        }*/
        public DataSet GetRequesterSubDPTTables(bool isNewRequesterSub)
        {
            return objSysTablesRequests.GetRequesterSubDPTTables(isNewRequesterSub);
        }

        public void DeleteRequesterSub(int RequesterSubRowID)
        {
            objSysTablesRequests.DeleteRequesterSub(RequesterSubRowID);

        }
        public void RestoreRequesterSub(int RequesterSubRowID)
        {
            objSysTablesRequests.RestoreRequesterSub(RequesterSubRowID);
        }

        #endregion

        #region Tbl_StatusRequest Manage

        public DataSet GetAllRequestStatuses()
        {
            return objSysTablesRequests.GetAllRequestStatuses();
        }
        public void AddRequestStatus(int StatusCode, string StatusDesc)
        {
            objSysTablesRequests.AddRequestStatus(StatusCode, StatusDesc);
        }
        public void DeleteRequestStatus(int StatusCode)
        {
            objSysTablesRequests.DeleteRequestStatus(StatusCode);
        }
        public void UpdateRequestStatus(int StatusCode, string StatusDesc)
        {
            objSysTablesRequests.UpdateRequestStatus(StatusCode, StatusDesc);
        }
        #endregion

        #region Tbl_SugZakaut Manage
        public int GetManualZakautCodeBySugZakaut(int zakautCode)
        {
            return objSysTablesRequests.GetManualZakautCodeBySugZakaut(zakautCode);
        }

        #endregion

        #region Tbl_SugRequestReason Manage

        public DataSet GetAllRequestReasonTypes()
        {
            return objSysTablesRequests.GetAllRequestReasonTypes();
        }
        public void AddRequestReasonType(int ReasonCode, string ReasonDesc, int RequestStatus)
        {
            objSysTablesRequests.AddRequestReasonType(ReasonCode, ReasonDesc, RequestStatus);
        }
        public void DeleteRequestReasonType(int ReasonCode)
        {
            objSysTablesRequests.DeleteRequestReasonType(ReasonCode);
        }
        public void UpdateRequestReasonType(int ReasonCode, string ReasonDesc, int RequestStatus)
        {
            objSysTablesRequests.UpdateRequestReasonType(ReasonCode, ReasonDesc, RequestStatus);
        }

        #endregion

        #region Tbl_SugRequestToTransfer Manage

        public DataSet GetAllRequestToTransferTypes()
        {
            return objSysTablesRequests.GetAllRequestToTransferTypes();
        }
        public void AddRequestToTransferType(int RequestTransferType, string TransferName)
        {
            objSysTablesRequests.AddRequestToTransferType(RequestTransferType, TransferName);
        }
        public void DeleteRequestToTransferType(int RequestTransferType)
        {
            objSysTablesRequests.DeleteRequestToTransferType(RequestTransferType);
        }
        public void UpdateRequestToTransferType(int RequestTransferType, string TransferName)
        {
            objSysTablesRequests.UpdateRequestToTransferType(RequestTransferType, TransferName);
        }
        public DataSet GetTrasferToForRequest(long RequestID)
        {
            return objSysTablesRequests.GetTrasferToForRequest(RequestID);
        }
        #endregion

        //get specific requester debts
        public DataSet GetRequesterDebts(int RequesterRowID, int Mosad)
        {
            return objSysTablesRequests.GetRequesterDebts(RequesterRowID, Mosad);
        }
        public DataSet GetRequesterDebtsForPerson(long TZNumber, int Mosad)
        {
            return objSysTablesRequests.GetRequesterDebtsForPerson(TZNumber, Mosad);

        }
        public void UpdateRequesterPaymentTypes(long RequesterID ,string PaymentTypeList)
        {
            char[] delimiter = new char[1] { ',' };
            objSysTablesRequests.UpdateRequesterPaymentTypes(RequesterID, PaymentTypeList.Split(delimiter));
        }
        #region Attachment Types

        //get attachment Types
        public DataSet GetAttachmentTypes()
        {
            return objSysTablesRequests.GetAttachmentTypes();
        }



        public DataSet GetParamValueByRequesterGroup(int  requesterGroupCode)
        {
            return objSysTablesRequests.GetParamValueByRequesterGroup(requesterGroupCode);
        }

        public DataSet VerifyAttachmenttype(long RequestID)
        {
            return objSysTablesRequests.VerifyAttachmenttype(RequestID);
        }
        public DataSet GetFileProps(long RequestID)
        {
            return objSysTablesRequests.GetFileProps(RequestID );
        }
        public DataSet AddAttachmentToRequest(long RequestID, string AttachName, int AttachmentType, string FileName, string UserName)
        {
            return objSysTablesRequests.AddAttachmentToRequest(RequestID, AttachName, AttachmentType, FileName, UserName);
        }
        public DataSet GetAttachmentsForRequest(long RequestID)
        {
            return objSysTablesRequests.GetAttachmentsForRequest(RequestID);
        }
        public void DeleteAttachmentFromRequest(long AttachmentID)
        {
            objSysTablesRequests.DeleteAttachmentFromRequest(AttachmentID);
        }
        #endregion
        //get shipping types
        public DataSet GetShippingTypes()
        {

            return objSysTablesRequests.GetShippingTypes();
        }
        //get shipping cost
        public decimal GetShippingCost(int TarifCode)
        {
            return objSysTablesRequests.GetShippingCost(TarifCode);
        }


        //get form status indication
        public short GetFormStatusIndication(short StatusCode)
        {
            return objSysTablesRequests.GetFormStatusIndication(StatusCode);
        }
    }
}
