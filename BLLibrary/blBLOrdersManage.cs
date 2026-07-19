using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;
using System.Configuration;

namespace BLLibrary
{
    public class blBLOrdersManage
    {
        public static dsBLOrdersForSearch OrdersForSearchDS = new dsBLOrdersForSearch();
        public static dsBLOrdersForSearch.BLOrdersForSearchParamsDataTable OrdersForSearchTable = new dsBLOrdersForSearch.BLOrdersForSearchParamsDataTable();
        public static dsBLOrdersForSearch.BLOrdersForSearchParamsRow OrdersForSearchRow = OrdersForSearchTable.NewBLOrdersForSearchParamsRow();

        private dlBLOrdersManage objOrders;
        private dlRequestsDBMLDataContext objDBML;
        public blBLOrdersManage()
        {
            objOrders = new dlBLOrdersManage();
            objDBML = new dlRequestsDBMLDataContext(ConfigurationManager.AppSettings["SqlServer"]);
        }

        public DataSet DeleteOrder(int onLineOrderNumber,int  onLineOrderYear, string UserName)
        {
            return objOrders.DeleteOrder(onLineOrderNumber, onLineOrderYear, UserName);
        }

        
        public DataSet GetRequestIDFromDatabase(string orderNumber)
        {
            return objOrders.GetRequestIDFromDatabase(orderNumber);
        }
        #region Orders Manage

        //get list of orders by search parameters
        public DataSet GetOrdersList(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow)
        {
            return objOrders.GetOrdersList(tmpRow);
        }
        public void GetOrdersListExcel(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow, string UserName)
        {
            objOrders.GetOrdersListExcel(tmpRow, UserName);
        }

        public DataSet GetOnlineOrder(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow)
        {
            return objOrders.GetOnlineOrder(tmpRow);
        }


        public DataSet GetOrdersGroupedList(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow)
        {
            return objOrders.GetOrdersGroupedList(tmpRow);
        }
        //get orders Search DPT tables
        public DataSet GetOrdersSearchDPTTables(int Mosad, int RequestGroup)
        {
            return objOrders.GetOrdersSearchDPTTables(Mosad, RequestGroup);
        }

        
        public DataSet GetOnlineOrderStatuses()
        {
            return objOrders.GetOnlineOrderStatuses();
        }
        public DataSet GetRequetsersForOnline()
        {
            return objOrders.GetRequetsersForOnline();
        }

        public DataSet GetRequetsForOrders(int Mosad, dsBLOrdersForSearch.OrderListDataTable tblOrdersList)
        {
            return objOrders.GetRequetsForOrders(Mosad, tblOrdersList);
        }
        public DataSet GetOrdersRows(int OrderNumber)
        {
            return objOrders.GetOrdersRows(OrderNumber);
        }
        public DataSet GetOrderFormTypeCurrentReasons(int OrderNumber, short FormTypeID)
        {
            return objOrders.GetOrderFormTypeCurrentReasons(OrderNumber, FormTypeID);
        }

        public void SetOrderFormType(int OrderNumber, short FormTypeID, short FormStatusID, byte Status, string UserName)
        {
            objOrders.SetOrderFormType(OrderNumber, FormTypeID, FormStatusID, Status, UserName);
        }

        public void SetOrderFormTypeStatus(int OrderNumber, short FormTypeID, short FormStatusID)
        {
            objOrders.SetOrderFormTypeStatus(OrderNumber, FormTypeID, FormStatusID);
        }

        public void SetOrderFormTypeCurrentReasons(int OrderNumber, short FormTypeID, string ReasonCodes, string Delimiter, byte Status)
        {
            objOrders.SetOrderFormTypeCurrentReasons(OrderNumber, FormTypeID, ReasonCodes, Delimiter, Status);
        }
        //get dropdown list tables
        public DataSet GetOrderGeneralDPTTables(int Mosad, int RequesterGroup, long TZNumber, int OrderNumber)
        {
            return objOrders.GetOrderGeneralDPTTables(Mosad, RequesterGroup, TZNumber, OrderNumber);

        }
        public void UpdateBLOrderDataInRequest(int OrderNumber, long RequestID)
        {
            objOrders.UpdateBLOrderDataInRequest(OrderNumber, RequestID);
        }
        public DataSet GetOnlineRowsForManage(int OrderNumber, int Mosad, long RequestID)
        {
            return objOrders.GetOnlineRowsForManage(OrderNumber, Mosad, RequestID);

        }

        public DataSet GetBLOrdersRowsForManage(int OrderNumber, int Mosad, long RequestID)
        {
            return objOrders.GetBLOrdersRowsForManage(OrderNumber, Mosad, RequestID);

        }
        public DataSet GetBLOrderRowProps(long OrderRowID, int Mosad)
        {
            return objOrders.GetBLOrderRowProps(OrderRowID, Mosad);
        }
        public DataSet GetRequirementsListForOrderRowMosad(int Mosad, long OrderRowID)
        {
            return objOrders.GetRequirementsListForOrderRowMosad(Mosad, OrderRowID);
        }
        public void SetOrderSharingToMosad(int SharedMosad, int OrderNumber, int ShareType)
        {
            objOrders.SetOrderSharingToMosad(SharedMosad, OrderNumber, ShareType);
        }
        public void CloseBLOrderRow(long OrderRowID, int Mosad)
        {
            objOrders.CloseBLOrderRow(OrderRowID, Mosad);
        }
        public void BLUpdateDeathDate(int OrderNumber, int Mosad, DateTime DeathDate, string UserName)
        {
            objOrders.BLUpdateDeathDate(OrderNumber, Mosad, DeathDate, UserName);
        }

        public DataSet GetBLOrderPatientProps(int OrderNumber)
        {
            return objOrders.GetBLOrderPatientProps(OrderNumber);
        }

        public void UpdateOrderPatientTZClalit(int OrderNumber, long TZNumberClalit, int CheckDigitClalit, DateTime DeathDateClalit)
        {
            objOrders.UpdateOrderPatientTZClalit(OrderNumber, TZNumberClalit, CheckDigitClalit, DeathDateClalit);
        }
        public DataSet GetBLOrdersSharedData(int OrderBLNumber)
        {
            return objOrders.GetBLOrdersSharedData(OrderBLNumber);
        }

        public DataSet GetVasarFilesForCheckSum(long LogFileID)
        {
            return objOrders.GetVasarFilesForCheckSum(LogFileID);
        }

        public void UpdateBLVasarCheckSumValue(dsBLOrdersForSearch.OrdersVasarListDataTable tblOrdersVasar)
        {
            objOrders.UpdateBLVasarCheckSumValue(tblOrdersVasar);
        }
        
        #endregion
    }
}