using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary.DataSets;
using System.Data;
using System.Data.Sql;
using System.Data.SqlClient;

namespace DALLibrary
{

    public class dlBLOrdersManage
    {
        protected DBConnect objConnect;

        protected string SQLComm = "";
        public dlBLOrdersManage()
        {
            objConnect = new DBConnect();

        }

        public DataSet DeleteOrder(int onLineOrderNumber, int onLineOrderYear,string UserName)
        {
            SqlCommand cmd = new SqlCommand("spDeleteOnlineOrder");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@onLineOrderNumber", onLineOrderNumber);
            cmd.Parameters.AddWithValue("@onLineOrderYear", onLineOrderYear);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            return objConnect.Execute(cmd);
        }

        
         public DataSet GetRequestIDFromDatabase(string orderNumber)
        {
            SQLComm = "select RequestID from [dbo].[Requests] where OnlineOrdernumber=" + Convert.ToInt32(orderNumber);
            return objConnect.GetProps(SQLComm);
        }
        //get list of request by search parameters
        public DataSet GetOrdersList(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow)
        {
            SQLComm = "select * from vBLOrdersForManage OM "; 

            if (tmpRow.OrderNumber > 0)  //search by order number
            {
                SQLComm += " where (OM.Mosad=" + tmpRow.Mosad+ " or isBetweenMosad=1) and OrderNumber=" + tmpRow.OrderNumber;
            }
            else  // other options 
            {
                if (tmpRow.OrderStatus > 0)
                    SQLComm += " cross apply (select top 1 OS.StatusCode from vBLOrdersRowsLastStatus OS "+
                              " where OS.OrderNumber = OM.OrderNumber and OS.Mosad = OM.Mosad and OS.StatusCode = " + tmpRow.OrderStatus+") OrderStatus";

                SQLComm += " where  (OM.Mosad=" + tmpRow.Mosad + " or isBetweenMosad=1)";
                if (tmpRow.ByOrderDate==1)
                    SQLComm += " and OrderDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                                     "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                if (tmpRow.ByUploadDate==1)
                    SQLComm += " and UploadTime between '" + tmpRow.UploadDate.ToString("MM/dd/yyyy") +
                                                     "' and dateadd(d,1,'" + tmpRow.UploadDate.ToString("MM/dd/yyyy") + "')";
                if (tmpRow.Requester > 0)
                    SQLComm += " and RequesterRowID=" + tmpRow.Requester;
                if (tmpRow.TZNumber > 0)
                    SQLComm += " and cast(TZnumber as varchar(20))like '" + tmpRow.TZNumber + "%'";
                if (tmpRow.LastName.Trim().Length > 0)
                    SQLComm += " and LastName like '" + tmpRow.LastName.Replace("'", "''") + "%'";
                if (tmpRow.FirstName.Trim().Length > 0)
                    SQLComm += " and FirstName like '" + tmpRow.FirstName.Replace("'", "''") + "%'";
              
                if (tmpRow.GimlaType > 0)
                    SQLComm += " and GimlaCode=" + tmpRow.GimlaType;
                if (tmpRow.VasarStatus > 0)
                    SQLComm += " and VasarStatus=" + tmpRow.VasarStatus;
                if (tmpRow.AnyMosad > -1)
                    SQLComm += " and isBetweenMosad=" + tmpRow.AnyMosad;
            }

            return objConnect.GetProps(SQLComm);
        }
        // prepare data for excel report
        public void GetOrdersListExcel(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow, string UserName)
        {

            SQLComm = " delete from ExcelReportsTempTable where userName='" + UserName.Replace("'", "''") + "' " +
                    // insert 
                    " insert into dbo.ExcelReportsTempTable (UserName, RowID, " +
                    " Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9, Field10, Field11, Field12, Field13," +
                    " Field14, Field15, Field16, Field17, Field18, Field19, Field20, Field21, Field22, Field23, Field24 ) " +
                    " select '" + UserName.Replace("'", "''") + "',row_number() OVER(ORDER BY FullRequestNumber) , " +
                     "FullRequestNumber, convert(varchar(12),CreateDate,103),GroupDesc,RequesterName,MainContactPerson, " +
                     "RequesterSimuhin,convert(varchar(12),ReceiveDate,103),TZNumber,LastName,FirstName, " +
                     "StatusDesc,RejectReasons,convert(varchar(12),StatusDateTime,103),FormTypeDesc,FormStatusDesc, " +
                     "VSRReasons,UrgentTaarifName,RequestReasonDesc,convert(varchar(12),EventDate,103),convert(varchar(12),RequestSignDate,103)," +
                     "case when StatusDesc='פתוח' then '' else convert(varchar(12),StatusDateTime,103) end ,Comments,RequirementQty, UserFullName " +
                      " from vRequestsForManage where Mosad=" + tmpRow.Mosad;

            if (tmpRow.OrderNumber > 0)  //search by order number
            {
                SQLComm += " and OrderNumber=" + tmpRow.OrderNumber;
            }
            else  // other options 
            {
                SQLComm += " and OrderDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                                      "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                if (tmpRow.Requester > 0)
                    SQLComm += " and RequesterRowID=" + tmpRow.Requester;
                if (tmpRow.TZNumber > 0)
                    SQLComm += " and cast(TZnumber as varchar(20))like '" + tmpRow.TZNumber + "%'";
                if (tmpRow.LastName.Trim().Length > 0)
                    SQLComm += " and LastName like '" + tmpRow.LastName.Replace("'", "''") + "%'";
                if (tmpRow.FirstName.Trim().Length > 0)
                    SQLComm += " and FirstName like '" + tmpRow.FirstName.Replace("'", "''") + "%'";
                if (tmpRow.OrderStatus > 0)
                    SQLComm += " and Status=" + tmpRow.OrderStatus;

            }

            objConnect.NonQuery(SQLComm);
        }
        
        public DataSet GetOnlineOrder(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow)
        {
            SqlCommand cmd = new SqlCommand("spGetOnlineOrders");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@RequesterGroup", tmpRow.Requester);
            cmd.Parameters.AddWithValue("@OrderStatus", tmpRow.OrderStatus);
            cmd.Parameters.AddWithValue("@OrderNumber", tmpRow.OrderNumber);
            cmd.Parameters.AddWithValue("@TZNumber", tmpRow.TZNumber);
            cmd.Parameters.AddWithValue("@LastName", tmpRow.LastName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FirstName", tmpRow.FirstName ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@FromDate", tmpRow.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", tmpRow.ToDate);
            cmd.Parameters.AddWithValue("@Mosad", tmpRow.Mosad);
            

            return objConnect.Execute(cmd);
        }
        
            //get list of request by search parameters
            public DataSet GetOrdersGroupedList(dsBLOrdersForSearch.BLOrdersForSearchParamsRow tmpRow)
        {
            SQLComm = "select * from vBLOrdersGroupedForManage OGM ";

            if (tmpRow.OrderIDClalit > 0)  //search by clalit order number
            {
                SQLComm += " where (OGM.Mosad=" + tmpRow.Mosad + " or isBetweenMosad=1) and OrderIDClalit=" + tmpRow.OrderIDClalit;
            }

            else
            {
                SQLComm += " where OGM.OrderIDClalit in ( select OM.OrderIDClalit from Requests_BLOrdersList OM ";

                if (tmpRow.OrderNumber > 0)  //search by BL order number
                {
                    SQLComm += " where (OM.MosadClalit=" + tmpRow.Mosad + " or isBetweenMosad=1) and OM.OrderNumber=" + tmpRow.OrderNumber+")";
                }
                else  // other options 
                {
                    if (tmpRow.OrderStatus > 0)
                        SQLComm += " cross apply (select top 1 OS.StatusCode from vBLOrdersRowsLastStatus OS " +
                                  " where OS.OrderNumber = OM.OrderNumber and OS.Mosad = OM.MosadClalit and OS.StatusCode = " + tmpRow.OrderStatus + ") OrderStatus";

                    SQLComm += " where  (OM.MosadClalit=" + tmpRow.Mosad + " or isBetweenMosad=1)";

                    if (tmpRow.LastName.Trim().Length > 0)
                        SQLComm += " and LastNameHeb like '" + tmpRow.LastName.Replace("'", "''") + "%'";
                    if (tmpRow.FirstName.Trim().Length > 0)
                        SQLComm += " and FirstNameHeb like '" + tmpRow.FirstName.Replace("'", "''") + "%'";
                    if (tmpRow.AnyMosad > -1)
                        SQLComm += " and isBetweenMosad=" + tmpRow.AnyMosad;
                    SQLComm += ")";  // params from Requests_BLOrdersList   table 


                    if (tmpRow.ByOrderDate == 1)
                        SQLComm += " and OrderDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                                         "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                    if (tmpRow.ByUploadDate == 1)
                        SQLComm += " and UploadTime between '" + tmpRow.UploadDate.ToString("MM/dd/yyyy") +
                                                         "' and dateadd(d,1,'" + tmpRow.UploadDate.ToString("MM/dd/yyyy") + "')";
                    if (tmpRow.Requester > 0)
                        SQLComm += " and RequesterRowID=" + tmpRow.Requester;
                    if (tmpRow.TZNumber > 0)
                        SQLComm += " and cast(TZnumber as varchar(20))like '" + tmpRow.TZNumber + "%'";
                   
                    if (tmpRow.GimlaType > 0)
                        SQLComm += " and GimlaCode=" + tmpRow.GimlaType;
                    if (tmpRow.VasarStatus > 0)
                        SQLComm += " and VasarStatus=" + tmpRow.VasarStatus;
                   
                   
                }
            }
            return objConnect.GetProps(SQLComm);
        }
        

        //get specific order general props 

        public DataSet GetOrdersSearchDPTTables(int Mosad, int RequesterGroup)
        {
            SQLComm = "exec spGetBLOrdersSearchDPTTables @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);

            dsResult.Tables[0].TableName = "Requester";
            dsResult.Tables[1].TableName = "OrderStatus";
            dsResult.Tables[2].TableName = "VasarStatus";
            dsResult.Tables[3].TableName = "Gimla";

            return dsResult;
        }

        public DataSet GetRequetsersForOnline()
        {
            SqlCommand cmd = new SqlCommand("spGetRequetsersForOnline");
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);
        }
        public DataSet GetOnlineOrderStatuses()
        {
            SqlCommand cmd = new SqlCommand("spGetOnlineOrderStatuses");
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);
        }
        

        public DataSet GetRequetsForOrders(int Mosad, dsBLOrdersForSearch.OrderListDataTable tblOrdersList)
        {
            SqlCommand cmd = new SqlCommand("spGetRequestsForBlOrders", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("@OrdersList", SqlDbType.Structured);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tblOrdersList;
           
            return objConnect.Execute(cmd);
        }
        public DataSet GetOrdersRows(int OrderNumber)
        {
            SqlCommand cmd = new SqlCommand("spGetBLOrdersRows", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
         
            return objConnect.Execute(cmd);
        }
        public DataSet GetOrderFormTypeCurrentReasons(int OrderNumber,  int FormTypeID)
        {
            SqlCommand cmd = new SqlCommand("spGetReasonsForOrderFormType", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("ItemType", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = 3;
            return objConnect.Execute(cmd);
        }

        // Set Request Form Type
        public void SetOrderFormType(int OrderNumber, short FormTypeID, short FormStatusID, byte Status,string UserName)
        {
            SqlCommand cmd = new SqlCommand("spSetOrderFormType", objConnect.GetConn()); //spSetRequestFormType
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("FormStatusID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormStatusID;
            cmd.Parameters.Add("Status", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Status;
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            objConnect.ExecuteNonQuery(cmd);
        }

        // Set Request Form Type Status
        public void SetOrderFormTypeStatus(int OrderNumber, short FormTypeID, short FormStatusID)
        {
            SqlCommand cmd = new SqlCommand("spSetOrderFormTypeStatus", objConnect.GetConn()); // spSetRequestFormTypeStatus
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("FormStatusID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormStatusID;

            objConnect.ExecuteNonQuery(cmd);
        }

        //Set Request Form Type current reasons
        public void SetOrderFormTypeCurrentReasons(int OrderNumber, short FormTypeID, string ReasonCodes, string Delimiter, byte Status)
        {
            SqlCommand cmd = new SqlCommand("spSetOrderFormTypeReasons", objConnect.GetConn());  //  spSetRequestFormTypeReasons
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("SelectedReasons", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReasonCodes;
            cmd.Parameters.Add("Delimiter", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Delimiter;
            cmd.Parameters.Add("Status", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Status;
            objConnect.ExecuteNonQuery(cmd);
        }
        //get dropdown list tables
        public DataSet GetOrderGeneralDPTTables(int Mosad, int RequesterGroup, long TZNumber, int OrderNumber)
        {
            SQLComm = "exec spGetOrderGeneralDPTTables @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup + ",@TZNumber=" + TZNumber + ",@OrderNumber=" + OrderNumber ;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "DefaultForm";   //3
            dsResult.Tables[1].TableName = "RequestFormStatus";  //4
            dsResult.Tables[2].TableName = "RequestedFormTypes";  //8
            return dsResult;
        }
          //Set Request Form Type current reasons
        public void UpdateBLOrderDataInRequest(int OrderNumber, long RequestID)
        {
            SqlCommand cmd = new SqlCommand("spUpdateBLOrderDataInRequest", objConnect.GetConn());  
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            objConnect.ExecuteNonQuery(cmd);
        }
        

        public DataSet GetOnlineRowsForManage(int OrderNumber, int Mosad, long RequestID)
        {
            SqlCommand cmd = new SqlCommand("spGetOnlineRowsForManage", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int).Value = OrderNumber;
            cmd.Parameters.Add("@Mosad", SqlDbType.Int).Value = Mosad;
            cmd.Parameters.Add("@RequestID", SqlDbType.BigInt).Value = RequestID;
            return objConnect.Execute(cmd);

        }
        public DataSet GetBLOrdersRowsForManage(int OrderNumber,int Mosad, long RequestID)
        {
            SqlCommand cmd = new SqlCommand("spGetBLOrdersRowsManage", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("@RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            return  objConnect.Execute(cmd);
        }
        public DataSet GetBLOrderRowProps( long OrderRowID, int Mosad)
        {
            SqlCommand cmd = new SqlCommand("spGetBLOrderRowProps", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

           
            cmd.Parameters.Add("@OrderRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderRowID;
            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            return objConnect.Execute(cmd);
        }

        public DataSet GetRequirementsListForOrderRowMosad(int Mosad,long OrderRowID)
        {

            SqlCommand cmd = new SqlCommand("spGetRequirementsListForOrderRow", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("@OrderRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderRowID;
          
            return objConnect.Execute(cmd);
           

        }
        public void SetOrderSharingToMosad(int SharedMosad, int OrderNumber,int ShareType)
        {

            SqlCommand cmd = new SqlCommand("spSetOrderSharingToMosad", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@SharedMosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SharedMosad;
            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("@ShareType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ShareType;
           

             objConnect.ExecuteNonQuery(cmd);


        }
        public void CloseBLOrderRow(long OrderRowID , int Mosad)
        {

            SqlCommand cmd = new SqlCommand("spCloseBLOrderRow", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

           
            cmd.Parameters.Add("@OrderRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderRowID;
            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;


            objConnect.ExecuteNonQuery(cmd);


        }

        public void BLUpdateDeathDate(int OrderNumber, int Mosad,DateTime DeathDate,string UserName)
        {

            SqlCommand cmd = new SqlCommand("spBLUpdateDeathDate", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("@DeathDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DeathDate;
            cmd.Parameters.Add("@UserName", SqlDbType.VarChar,30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;


            objConnect.ExecuteNonQuery(cmd);


        }

        public DataSet GetBLOrderPatientProps( int  OrderNumber)
        {

            SqlCommand cmd = new SqlCommand("spGetBLOrderPatientProps", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
         
            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;

            return objConnect.Execute(cmd);


        }

        public void UpdateOrderPatientTZClalit(int OrderNumber, long TZNumberClalit,int CheckDigitClalit, DateTime DeathDateClalit)
        {


            SqlCommand cmd = new SqlCommand("spBLUpdateOrderPatientTZClalit", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@OrderNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderNumber;
            cmd.Parameters.Add("@TZNumberClalit", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = TZNumberClalit;
            cmd.Parameters.Add("@SifratBikoretClalit", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = CheckDigitClalit;
            if (DeathDateClalit > DateTime.MinValue)
            {
                cmd.Parameters.Add("@DeathDateClalit", SqlDbType.DateTime);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = DeathDateClalit;
            }
           


            objConnect.ExecuteNonQuery(cmd);


        }
        public DataSet GetBLOrdersSharedData(int OrderBLNumber)
        {
            SqlCommand cmd = new SqlCommand("spGetBLOrdersSharedData", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@OrderBLNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderBLNumber;
         
            return objConnect.Execute(cmd);
        }
        public DataSet GetVasarFilesForCheckSum(long LogFileID)
        {
            SqlCommand cmd = new SqlCommand("spGetVasarFilesForCheckSum", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@LogFileID", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = LogFileID;

            return objConnect.Execute(cmd);
        }
        public void UpdateBLVasarCheckSumValue(dsBLOrdersForSearch.OrdersVasarListDataTable tblOrdersVasarList)
        {
            SqlCommand cmd = new SqlCommand("spBLUpdateVasarCheckSumValue", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@OrdersVasarList", SqlDbType.Structured);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tblOrdersVasarList;

             objConnect.ExecuteNonQuery(cmd);
        }

    }
}
