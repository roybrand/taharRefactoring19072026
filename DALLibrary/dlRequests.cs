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
    public class dlRequests
    {
        protected DBConnect objConnect;
        protected DBOracleConnect objOracleConnect;

        protected string SQLComm = "";
        public dlRequests()
        {
            objConnect = new DBConnect();
            objOracleConnect = new DBOracleConnect();
        }

        public bool SetOnlineFormType(long RequestID, string FormType)
        {
            try
            {
                string updateSqlComm = "UPDATE Requests " +
                         "SET OnlineFormType = '" + FormType.Replace("'", "''") + "'" +  // Enclose FormType in single quotes and escape single quotes within it
                         " WHERE RequestID = " + RequestID + ";";

                objConnect.NonQuery(updateSqlComm);
                return true;

            }
            catch (Exception ex)
            {
                return false;
            }
        }


       public DataSet GetOnlineFormType(long RequestID)
        {
            try
            {
                string selectSqlComm = "select  OnlineFormType from Requests where RequestID =" + RequestID;
                DataSet dsResult = objConnect.GetProps(selectSqlComm);
                return dsResult;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public bool AddRequestToRequestFormTypes(long RequestId,string SessionId)
        {
            try
            {
                string insertFormTypeSqlComm = "INSERT INTO RequestFormTypes (RequestID, SessionId, FormType, FormStatus) " +
                                                           "VALUES (" + RequestId + ", '" + SessionId + "', 10, 1);";
                objConnect.NonQuery(insertFormTypeSqlComm);
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        // create new request 
        public long CreateRequest(dsRequests.RequestsRow tmpRow)
        {
            try
            {

                string ReceiveDate;
                string EventDate;
                string OnlineOrderNumber;
                DataSet dsResult; // Declare the variable here

                if (tmpRow.ReceiveDate == DateTime.MinValue)
                    ReceiveDate = "NULL";
                else
                    ReceiveDate = "'" + tmpRow.ReceiveDate.ToString("MM/dd/yyyy") + "'";

                if (tmpRow.EventDate == DateTime.MinValue)
                    EventDate = "NULL";
                else
                    EventDate = "'" + tmpRow.EventDate.ToString("MM/dd/yyyy") + "'";

                // Check if tmpRow.ItemArray[49] is null or empty
                if (tmpRow.ItemArray[49] == null || tmpRow.ItemArray[49].ToString() == string.Empty)
                    OnlineOrderNumber = "NULL";
                else
                    OnlineOrderNumber = tmpRow.ItemArray[49].ToString(); // Assuming OnlineOrderNumber is already in numeric format
                string insertSqlComm = "";
                // Check if OnlineOrderNumber already exists in the Requests table
                if (OnlineOrderNumber != "NULL")
                {
                    string orderYear = OnlineOrderNumber.Substring(OnlineOrderNumber.Length - 4);
                    string orderNumber = OnlineOrderNumber.Substring(0, OnlineOrderNumber.Length - orderYear.Length);
                    string checkSqlComm = "SELECT R.RequestID, RH.StatusCode " +
                              "FROM Requests R " +
                              "JOIN RequestStatusHistory RH ON R.RequestID = RH.RequestID " +
                              "WHERE R.OnlineOrderNumber = " + orderNumber + " " +
                              "ORDER BY RH.StatusDateTime DESC"; // Get the latest status

                    dsResult = objConnect.GetProps(checkSqlComm);
                    if (dsResult.Tables[0].Rows.Count > 0)
                    {
                        int statusCode = Convert.ToInt32(dsResult.Tables[0].Rows[0]["StatusCode"]);
                        if (statusCode == 1)
                        {
                            return 0; // Indicate that the request is already open
                        }
                    }

                    // Insert the new request into the Requests table
                    insertSqlComm = "insert into Requests (RequestNumber, RequestYear, Mosad, WriteDate, WriteTime, " +
                                    "ReceiveDate, RequesterRowID, TZnumber, UpdateUser, AgeAtRequest, " +
                                    "Comments, Target4Copy, isNalan, isAutoLetterDevelope, DeliveryTypeSend, DeliveryTypeReceive, " +
                                    "RequesterSimuhin, TyperName, isPrePaidRequired, PayRequesterRowID, ManualZakautCode, " +
                                    "MainContactPerson, DiscountPersonal, EventDate, UrgenTaarifType, RequestReason, BLOrderNumber, OnlineOrderNumber, FormType, FormStatus) " +
                                    "values ((select ISNULL(max(RequestNumber),0)+1 from dbo.Requests where Mosad=" + tmpRow.Mosad +
                                    " and RequestYear=" + tmpRow.RequestYear + ")," + tmpRow.RequestYear + "," + tmpRow.Mosad + ",'" +
                                    tmpRow.WriteDate.ToString("MM/dd/yyyy") + "','" + tmpRow.WriteTime.ToString() + "'," + ReceiveDate + "," +
                                    tmpRow.RequesterRowID + "," + tmpRow.TZnumber + ",'" + tmpRow.UpdateUser.Replace("'", "''") + "'," +
                                    tmpRow.AgeAtRequest + ",'" + tmpRow.Comments.Replace("'", "''") + "'," +
                                    tmpRow.Target4Copy + "," + tmpRow.isNalan + "," + tmpRow.isAutoLetterDevelope + ", 40 ," + tmpRow.DeliveryTypeReceive + ",'" +
                                    tmpRow.RequesterSimuhin.Replace("'", "''") + "','" + tmpRow.UpdateUser.Replace("'", "''") +
                                    "'," + tmpRow.isPrePaidRequired + "," + tmpRow.PayRequesterRowID + "," + tmpRow.ManualZakautCode + ",'" +
                                    tmpRow.MainContactPerson.Replace("'", "''") + "'," + tmpRow.DiscountPersonal + "," + EventDate + "," +
                                    tmpRow.UrgenTaarifType + "," + tmpRow.RequestReason + ",0," + OnlineOrderNumber + ", 10, 5) ; " +
                                    "select @@IDENTITY as RequestID; " +
                                    "exec spCheckIfRequestisPrivate @RequestID=@@IDENTITY";

                    dsResult = objConnect.GetProps(insertSqlComm);




                    // Open the connection once for all operations within the transaction


                    if (dsResult.Tables[0].Rows.Count > 0)
                    {
                        long RequestId = long.Parse(dsResult.Tables[0].Rows[0]["RequestID"].ToString());

                        // First, prepare and execute the UPDATE statement

                        string updateSqlComm = "UPDATE RequestsOnLineOrdersList " +
                                               "SET OnLineStatusCode = 2 " +
                                               "WHERE OnLineOrderNumber = " + orderNumber + " " +
                                               "AND OnLineOrderyear = " + orderYear;

                        // Execute the update command
                        objConnect.NonQuery(updateSqlComm);





                        

                        // Commit the transaction



                        return RequestId;
                    }
                    else
                    {
                        // No records found, return -1
                        return -1;
                    }




                }
                else
                {
                    insertSqlComm = "insert into Requests (RequestNumber, RequestYear, Mosad, WriteDate, WriteTime, " +
                   "ReceiveDate, RequesterRowID, TZnumber, UpdateUser, AgeAtRequest, " +
                   "Comments, Target4Copy, isNalan, isAutoLetterDevelope, DeliveryTypeReceive, " +
                   "RequesterSimuhin, TyperName, isPrePaidRequired, PayRequesterRowID, ManualZakautCode, " +
                   "MainContactPerson, DiscountPersonal, EventDate, UrgenTaarifType, RequestReason, BLOrderNumber, OnlineOrderNumber) " +
                   "values ((select ISNULL(max(RequestNumber),0)+1 from dbo.Requests where Mosad=" + tmpRow.Mosad +
                   " and RequestYear=" + tmpRow.RequestYear + ")," + tmpRow.RequestYear + "," + tmpRow.Mosad + ",'" +
                   tmpRow.WriteDate.ToString("MM/dd/yyyy") + "','" + tmpRow.WriteTime.ToString() + "'," + ReceiveDate + "," +
                   tmpRow.RequesterRowID + "," + tmpRow.TZnumber + ",'" + tmpRow.UpdateUser.Replace("'", "''") + "'," +
                   tmpRow.AgeAtRequest + ",'" + tmpRow.Comments.Replace("'", "''") + "'," +
                   tmpRow.Target4Copy + "," + tmpRow.isNalan + "," + tmpRow.isAutoLetterDevelope + "," + tmpRow.DeliveryTypeReceive + ",'" +
                   tmpRow.RequesterSimuhin.Replace("'", "''") + "','" + tmpRow.UpdateUser.Replace("'", "''") +
                   "'," + tmpRow.isPrePaidRequired + "," + tmpRow.PayRequesterRowID + "," + tmpRow.ManualZakautCode + ",'" +
                   tmpRow.MainContactPerson.Replace("'", "''") + "'," + tmpRow.DiscountPersonal + "," + EventDate + "," +
                   tmpRow.UrgenTaarifType + "," + tmpRow.RequestReason + ",0," + OnlineOrderNumber + ") ; " +
                   "select @@IDENTITY as RequestID; " +
                   "exec spCheckIfRequestisPrivate @RequestID=@@IDENTITY";

                    dsResult = objConnect.GetProps(insertSqlComm);
                    // Commit the transaction
                    if (dsResult.Tables[0].Rows.Count > 0)
                        return long.Parse(dsResult.Tables[0].Rows[0]["RequestID"].ToString());
                    else
                        return -1;

                }

            }
            catch (Exception ex)
            {
                return 0;
            }
            


        }


        //update request properites
        public void UpdateRequest(dsRequests.RequestsRow tmpRow, string SessionId)
        {
            string ReceiveDate;
            string EventDate;
            if (tmpRow.ReceiveDate == DateTime.MinValue)
                ReceiveDate = "NULL";
            else
                ReceiveDate = "'" + tmpRow.ReceiveDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.EventDate == DateTime.MinValue)
                EventDate = "NULL";
            else
                EventDate = "'" + tmpRow.EventDate.ToString("MM/dd/yyyy") + "'";

            SQLComm = "update Requests set DeliveryTypeReceive=" + tmpRow.DeliveryTypeReceive + ",DeliveryTypeSend=" + tmpRow.DeliveryTypeSend + ", WriteDate='" + tmpRow.WriteDate.ToString("MM/dd/yyyy") + "',WriteTime='" + tmpRow.WriteTime.ToString() +
                       "',ReceiveDate=" + ReceiveDate + ", RequesterRowID=" + tmpRow.RequesterRowID +
                       ", RequesterSimuhin='" + tmpRow.RequesterSimuhin.Replace("'", "''") +
                       "',isFormRequired=" + tmpRow.isFormRequired + ", FormType=" + tmpRow.FormType + ", FormStatus=" + tmpRow.FormStatus + ",Comments='" + tmpRow.Comments.Replace("'", "''") + "', Target4Copy=" + tmpRow.Target4Copy +
                       ",isNalan=" + tmpRow.isNalan + ", isAutoLetterDevelope=" + tmpRow.isAutoLetterDevelope + ", UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") + "',isPrePaidRequired=" + tmpRow.isPrePaidRequired + ",MainContactPerson='" + tmpRow.MainContactPerson.Replace("'", "''") + "',EventDate=" + EventDate + ", UrgenTaarifType=" + tmpRow.UrgenTaarifType + ", RequestReason=" + tmpRow.RequestReason + " where RequestID=" + tmpRow.RequestID +
                       " exec spSetRequestIdToFormTypes @RequestID = " + tmpRow.RequestID + ",@SessionId = '" + SessionId + "',@Status=1, @NewRequest=0";
                       //" update RequestsFormTypes set SessionId = '' where RequestId=" + tmpRow.RequestID + " and SessionId = '" + SessionId + "'" +
                       //" update RequestsFormTypeCurrentReasons set SessionId = '' where RequestId=" + tmpRow.RequestID + " and SessionId = '" + SessionId + "'";

            objConnect.NonQuery(SQLComm);
        }
        //get specific request general props 
        public DataSet GetRequestGeneralProperites(long RequestID)
        {
            SQLComm = "exec spGetRequestGeneralProperites @RequestID=" + RequestID;
            //SQLComm = "select * from dbo.vRequestGeneralProperties where RequestID=" + RequestID;
            
            return objConnect.GetProps(SQLComm);
        }

        //get specific request general info tab 
        public DataSet GetRequestGeneralInfo(long RequestID)
        {
            SQLComm = "exec spGetRequestGeneralInfo @RequestID=" + RequestID;
            //SQLComm = "select * from dbo.vRequestGeneralInfo where RequestID=" + RequestID;

            return objConnect.GetProps(SQLComm);
        }
        //get dropdown list tables
        public DataSet GetRequestGeneralDPTTables(int Mosad,int RequesterGroup,long RequestID)
        {
            SQLComm = "exec spGetRequestGeneralDPTTables @Mosad="+Mosad+",@RequesterGroup="+RequesterGroup+",@RequestID="+RequestID;
            DataSet dsResult=objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            dsResult.Tables[1].TableName = "Requester";
            dsResult.Tables[2].TableName = "PayRequester";
            dsResult.Tables[3].TableName = "PopulationType";
           

            return dsResult;
        }
        //get dropdown list tables
        public DataSet GetRequestGeneralInfoDPTTables(int Mosad,int RequesterGroup,long TZNumber,long RequestID, string SessionId)
        {
            SQLComm = "exec spGetRequestGeneralInfoDPTTables @Mosad=" + Mosad+",@RequesterGroup="+RequesterGroup+",@TZNumber="+TZNumber+",@RequestID=" + RequestID + ",@SessionId='" + SessionId + "'";
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "SugPlaceWaitingCopy";
            dsResult.Tables[1].TableName = "SugDeliveryRecieve";
            dsResult.Tables[2].TableName = "SugDeliverySend";
            dsResult.Tables[3].TableName = "DefaultForm";
            dsResult.Tables[4].TableName = "RequestFormStatus";
            dsResult.Tables[5].TableName = "Urgency";
            dsResult.Tables[6].TableName = "RequestReason";
            dsResult.Tables[7].TableName = "RequestedReason";
            dsResult.Tables[8].TableName = "RequestedFormTypes";
            return dsResult;
        }
        //get specific request general props 
        public DataSet GetRequestSearchDPTTables(int Mosad, int RequesterGroup)
        {
            SQLComm = "exec spGetRequestSearchDPTTables @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            dsResult.Tables[1].TableName = "Requester";
            dsResult.Tables[2].TableName = "RequestStatus";
            dsResult.Tables[3].TableName = "Reasons";
            dsResult.Tables[4].TableName = "Clinic";
            dsResult.Tables[5].TableName = "TransferedTo";
            dsResult.Tables[6].TableName = "UserName";
            dsResult.Tables[7].TableName = "RequestFormType";
            dsResult.Tables[8].TableName = "RequestFormStatus";
            dsResult.Tables[9].TableName = "Urgency";
            dsResult.Tables[10].TableName = "RequestReason";            

            return dsResult;
        }
       
        //get specific request treatment steps
        public DataSet GetRequestTreatSteps(long RequestID)
        {
            DataSet dsResult = new DataSet();

            return dsResult;
        }
        
        //get other requests for specific request 
        public DataSet GetOtherRequestsForRequest(long RequestID,long TZNumber,int Mosad)
        {
            SQLComm = "exec spGetOtherRequestsForPerson @CurrentRequestID=" + RequestID + ",@TZNumber=" + TZNumber+",@Mosad="+Mosad;

            return objConnect.GetProps(SQLComm);
        }

        //get other requests for specific request include requirements for print  
        public DataSet GetOtherRequestsWithRequirementsForRequest(long RequestID, long TZNumber)
        {
            SQLComm = "exec spGetOtherRequestsWithRequirementsForPerson @CurrentRequestID=" + RequestID + ",@TZNumber=" + TZNumber;

            return objConnect.GetProps(SQLComm);
        }
        //get specific request status history
        public DataSet GetRequestStatusHistory(long RequestID)
        {
            SQLComm = "exec spGetRequestStatusHistory @RequestID=" + RequestID;
            //SQLComm = "select * from vRequestStatusesAndReasons where RequestID=" + RequestID +
            //            " ; select * from vRequestCurrentReasons where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        public int GetRequesterRowID(int Mosad, int RequesterGroup)
        {
            SQLComm = "SELECT TOP 1 RequesterRowID FROM Tbl_Requesters WHERE Mosad = " + Mosad + " AND RequesterGroup = " + RequesterGroup;

            DataSet ds = objConnect.GetProps(SQLComm);

            if(ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                return Convert.ToInt32(ds.Tables[0].Rows[0]["RequesterRowID"]);
            }

            // Return a default value or handle the case where no rows are found
            throw new Exception("RequesterRowID not found for the given Mosad and RequesterGroup.");
        }


        public void AddRequestStatus(long RequestID, int Status,int ReasonCode,string UpdateUser)
        {
            SQLComm = "exec spAddRequestStatus @RequestID=" + RequestID + ",@StatusCode=" + Status + ",@UpdateUser='" + UpdateUser.Replace("'", "''") + "'";
                //SQLComm = "insert into RequestStatusHistory (RequestID, StatusCode,UpdateUser)" +
                //    "values ("+RequestID+","+Status+",'"+UpdateUser.Replace("'","''")+"')";
            objConnect.NonQuery(SQLComm);
        }
        //get list of request by search parameters
        public DataSet GetRequestsList(dsRequestsForSearch.RequestForSearchParamsRow tmpRow)
        {
            SQLComm = "select * from vRequestsForManage where Mosad=" + tmpRow.Mosad;

            if (tmpRow.RequestNumber.Trim().Length>0)  //search by request number
            {
                SQLComm += " and FullRequestNumber='"+tmpRow.RequestNumber.Replace("'","")+"'";
            }
            else  // other options 
            {
                if (tmpRow.DateType == 1)
                    SQLComm += " and CreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                                   "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";                    
                else                    
                    SQLComm += " and exists (select 1 from RequestStatusHistory " +
                    " where RequestID = vRequests.RequestID and StatusCode = 5 and " +
                    "RequestStatusHistory.StatusDateTime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                    "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "'))";
                
                if (tmpRow.RequesterGroup > 0)
                    SQLComm += " and RequesterGroup="+tmpRow.RequesterGroup;
                if (tmpRow.Requester > 0)
                    SQLComm += " and RequesterRowID=" + tmpRow.Requester;
                if (tmpRow.TZNumber > 0)
                    SQLComm += " and cast(TZnumber as varchar(20))like '"+tmpRow.TZNumber+"%'";
                if (tmpRow.LastName.Trim().Length > 0)
                    SQLComm += " and LastName like '"+tmpRow.LastName.Replace("'","''")+"%'";
                if (tmpRow.FirstName.Trim().Length > 0)
                    SQLComm += " and FirstName like '" + tmpRow.FirstName.Replace("'", "''") + "%'";
                if (tmpRow.RequestStatus > 0)
                    SQLComm += " and RequestStatus="+tmpRow.RequestStatus;
                if (tmpRow.RequestReason > 0)
                {
                    if (tmpRow.RequestStatus != 5)
                    {
                        SQLComm += " and RequestID in (select RequestID from RequestCurrentReasons where ReasonCode=" +
                                    tmpRow.RequestReason + " and ItemType = 1 and RequestCurrentReasons.HistoryRowID= (select top 1 HistoryRowID from RequestStatusHistory where RequestID = RequestCurrentReasons.RequestID order by RequestID, HistoryRowID desc))";
                    }
                    else
                    {
                        SQLComm += " and DeleteReasonCode = " + tmpRow.RequestReason;
                    }
                }

                if (tmpRow.isDept > 0)
                    SQLComm += " and RequestID in (select RequestID from vRequesterDebts where vRequesterDebts.Mosad=" + tmpRow.Mosad+ " )";
                if (tmpRow.Unit > 0)
                    SQLComm += " and MainClinicCode="+tmpRow.Unit;
                if (tmpRow.UserName.Length > 1)
                    SQLComm += " and UpdateUser='" + tmpRow.UserName+"'";
                if (tmpRow.TransferTo > 0)
                    SQLComm += " and RequestID in (select RequestID from RequestsTransferTo where TransferToType="+tmpRow.TransferTo+")";
                if(tmpRow.RequesterSimuhin.Trim().Length > 0)
                    SQLComm += " and RequesterSimuhin like '" + tmpRow.RequesterSimuhin.Replace("'", "''") + "%'";
                if(tmpRow.Urgency > 0)
                    SQLComm += " and UrgenTaarifType=" + tmpRow.Urgency;
                if (tmpRow.RequestFormType > 0)
                    SQLComm += " and RequestID IN (select RequestID from RequestFormTypes where FormType = " + tmpRow.RequestFormType + ")";
                    //SQLComm += " and FormType=" + tmpRow.RequestFormType;
                if (tmpRow.RequestFormStatus > 0)
                    SQLComm += " and RequestID IN (select RequestID from RequestFormTypes where FormStatus = " + tmpRow.RequestFormStatus + ")";



                    //SQLComm += " and FormStatus=" + tmpRow.RequestFormStatus;                
            }
          
            return objConnect.GetProps(SQLComm);
        }
        // prepare data for excel report
        public void GetRequestsListExcel(dsRequestsForSearch.RequestForSearchParamsRow tmpRow,string UserName)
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
         
            if (tmpRow.RequestNumber.Trim().Length > 0)  //search by request number
            {
                SQLComm += " and FullRequestNumber='" + tmpRow.RequestNumber.Replace("'", "") + "'";
            }
            else  // other options 
            {
                if (tmpRow.DateType == 1)
                    SQLComm += " and CreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                                   "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                else
                    SQLComm += " and exists (select 1 from RequestStatusHistory " +
                    " where RequestID = vRequests.RequestID and StatusCode = 5 and " +
                    "RequestStatusHistory.StatusDateTime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                    "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "'))";

                if (tmpRow.RequesterGroup > 0)
                    SQLComm += " and RequesterGroup=" + tmpRow.RequesterGroup;
                if (tmpRow.Requester > 0)
                    SQLComm += " and RequesterRowID=" + tmpRow.Requester;
                if (tmpRow.TZNumber > 0)
                    SQLComm += " and cast(TZnumber as varchar(20))like '" + tmpRow.TZNumber + "%'";
                if (tmpRow.LastName.Trim().Length > 0)
                    SQLComm += " and LastName like '" + tmpRow.LastName.Replace("'", "''") + "%'";
                if (tmpRow.FirstName.Trim().Length > 0)
                    SQLComm += " and FirstName like '" + tmpRow.FirstName.Replace("'", "''") + "%'";
                if (tmpRow.RequestStatus > 0)
                    SQLComm += " and RequestStatus=" + tmpRow.RequestStatus;
                if (tmpRow.RequestReason > 0)
                {
                    if (tmpRow.RequestStatus != 5)
                    {
                        SQLComm += " and RequestID in (select RequestID from RequestCurrentReasons where ReasonCode=" +
                                    tmpRow.RequestReason + " and ItemType = 1 and RequestCurrentReasons.HistoryRowID= (select top 1 HistoryRowID from RequestStatusHistory where RequestID = RequestCurrentReasons.RequestID order by RequestID, HistoryRowID desc))";
                    }
                    else
                    {
                        SQLComm += " and DeleteReasonCode = " + tmpRow.RequestReason;
                    }
                }

                if (tmpRow.isDept > 0)
                    SQLComm += " and RequestID in (select RequestID from vRequesterDebts where vRequesterDebts.Mosad=" + tmpRow.Mosad + " )";
                if (tmpRow.Unit > 0)
                    SQLComm += " and MainClinicCode=" + tmpRow.Unit;
                if (tmpRow.UserName.Length > 1)
                    SQLComm += " and UpdateUser='" + tmpRow.UserName + "'";
                if (tmpRow.TransferTo > 0)
                    SQLComm += " and RequestID in (select RequestID from RequestsTransferTo where TransferToType=" + tmpRow.TransferTo + ")";
                if (tmpRow.RequesterSimuhin.Trim().Length > 0)
                    SQLComm += " and RequesterSimuhin like '" + tmpRow.RequesterSimuhin.Replace("'", "''") + "%'";
                if (tmpRow.Urgency > 0)
                    SQLComm += " and UrgenTaarifType=" + tmpRow.Urgency;
                if (tmpRow.RequestFormType > 0)
                    SQLComm += " and RequestID IN (select RequestID from RequestFormTypes where FormType = " + tmpRow.RequestFormType + ")";
                //SQLComm += " and FormType=" + tmpRow.RequestFormType;
                if (tmpRow.RequestFormStatus > 0)
                    SQLComm += " and RequestID IN (select RequestID from RequestFormTypes where FormStatus = " + tmpRow.RequestFormStatus + ")";
                //SQLComm += " and FormStatus=" + tmpRow.RequestFormStatus;                
            }

           objConnect.NonQuery(SQLComm);
        }

        //Get Request Form Type current reasons
        public DataSet GetRequestFormTypeCurrentReasons(long RequestID, string SessionID, int FormTypeID)
        {
            SqlCommand cmd = new SqlCommand("spGetReasonsForRequestFormType", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionId", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("ItemType", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = 3;
            return objConnect.Execute(cmd);
        }

        // Set Request Form Type
        public void SetRequestFormType(long RequestID, string SessionID, short FormTypeID, short FormStatusID, byte Status)
        {
            SqlCommand cmd = new SqlCommand("spSetRequestFormType", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionId", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("FormStatusID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormStatusID;            
            cmd.Parameters.Add("Status", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Status;
            objConnect.ExecuteNonQuery(cmd);
        }

        // Set Request Form Type Status
        public void SetRequestFormTypeStatus(long RequestID, string SessionID, short FormTypeID, short FormStatusID)
        {
            SqlCommand cmd = new SqlCommand("spSetRequestFormTypeStatus", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionId", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;
            cmd.Parameters.Add("FormStatusID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormStatusID;            
            
            objConnect.ExecuteNonQuery(cmd);
        }
        
        //Set Request Form Type current reasons
        public void SetRequestFormTypeCurrentReasons(long RequestID, string SessionID, short FormTypeID, string ReasonCodes, string Delimiter, byte Status)
        {
            SqlCommand cmd = new SqlCommand("spSetRequestFormTypeReasons", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionId", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            cmd.Parameters.Add("FormTypeID", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FormTypeID;            
            cmd.Parameters.Add("SelectedReasons", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReasonCodes;
            cmd.Parameters.Add("Delimiter", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Delimiter;
            cmd.Parameters.Add("Status", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Status; // 0 =  takin , 1 = lo takin (need reasons)
            objConnect.ExecuteNonQuery(cmd);
        }
        public void DeleteAllRequestFormType(string SessionID)
        {
            SqlCommand cmd = new SqlCommand("spDeleteAllRequestFormType", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("SessionId", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
           
            objConnect.ExecuteNonQuery(cmd);
        }
        //Check if at least one form type has been selected for the request
        public int IsRequestWithFormTypes(long RequestID, string SessionID)
        {
            SqlCommand cmd = new SqlCommand("spIsRequestWithFormTypes", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionID", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            SqlParameter parameter = cmd.Parameters.Add("Counter", SqlDbType.Int);
            parameter.Direction = ParameterDirection.ReturnValue;

            return objConnect.GetIntValueFromQuery(cmd);             
        }

        //Check if at least one form type has been selected for the request and has no status
        public int IsRequestFormTypeWithoutStatus(long RequestID, string SessionID)
        {
            SqlCommand cmd = new SqlCommand("spIsRequestFormTypeWithoutStatus", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionID", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            SqlParameter parameter = cmd.Parameters.Add("Counter", SqlDbType.Int);
            parameter.Direction = ParameterDirection.ReturnValue;

            return objConnect.GetIntValueFromQuery(cmd);
        }

        //Check if at least one form type has been selected for the request and has a status that needs Reasons
        public int IsRequestFormTypeWithoutReasons(long RequestID, string SessionID)
        {
            SqlCommand cmd = new SqlCommand("spIsRequestFormTypeWithoutReasons", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionID", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            SqlParameter parameter = cmd.Parameters.Add("Counter", SqlDbType.Int);
            parameter.Direction = ParameterDirection.ReturnValue;

            return objConnect.GetIntValueFromQuery(cmd);
        }

        //Save requests current reasons
        public void SetRequestIdToFormTypes(long RequestID, string SessionID, byte Status, byte NewRequest)
        {
            SqlCommand cmd = new SqlCommand("spSetRequestIdToFormTypes", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("SessionID", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SessionID;
            cmd.Parameters.Add("Status", SqlDbType.Bit);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Status;
            cmd.Parameters.Add("NewRequest", SqlDbType.Bit);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = NewRequest;

            objConnect.ExecuteNonQuery(cmd);
        }

        //Save requests current reasons
        public void SetRequestCurrentReasons(long requestID, string selectedReasons, string delimiter, short itemType, long historyRowID)
        {
            SqlCommand cmd = new SqlCommand("spSetRequestCurrentReasons", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = requestID;
            cmd.Parameters.Add("SelectedReasons", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = selectedReasons;
            cmd.Parameters.Add("Delimiter", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = delimiter;
            cmd.Parameters.Add("ItemType", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = itemType;
            cmd.Parameters.Add("HistoryRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = historyRowID;

            objConnect.ExecuteNonQuery(cmd);
        }

        // create recieve address request 
        public void CreateAddressToReceiveForRequest(dsRequestAddress4Answers.RequestAddress4AnswersRow tmpRow)
        {
            string SQLComm = "insert into RequestAddress4Answers (RequestID) " +
                             "select " + tmpRow.RequestID + " where not exists " +
                             "(select * from RequestAddress4Answers where RequestID=" + tmpRow.RequestID + "); ";

            SQLComm += "update RequestAddress4Answers set TZNumber='" +
                       (tmpRow.IsTZNumberNull() ? "" : tmpRow.TZNumber.Replace("'", "''")) +"', FullName='" +
                       (tmpRow.IsFullNameNull() ? "" : tmpRow.FullName.Replace("'", "''")) +"', Street='" +
                       (tmpRow.IsStreetNull() ? "" : tmpRow.Street.Replace("'", "''")) +"', House='" +
                       (tmpRow.IsHouseNull() ? "" : tmpRow.House.Replace("'", "''")) +"', CityCode=" +
                       (tmpRow.IsCityCodeNull() ? 0 : tmpRow.CityCode) + ", ZipCode='" +
                       (tmpRow.IsZipCodeNull() ? "" : tmpRow.ZipCode.Replace("'", "''")) +"', Phone='" +
                       (tmpRow.IsPhoneNull() ? "" : tmpRow.Phone.Replace("'", "''")) +"', Mobile='" +
                       (tmpRow.IsMobileNull() ? "" : tmpRow.Mobile.Replace("'", "''")) +"', TaDoar='" +
                       (tmpRow.IsTaDoarNull() ? "" : tmpRow.TaDoar.Replace("'", "''")) +"' " +
                       "where RequestID=" + tmpRow.RequestID;

            objConnect.NonQuery(SQLComm);
        }

        public void UpdateTransferToList(dsRequestsTransferTo.RequestsTransferToDataTable tblResult)
        {
            if (tblResult.Rows.Count > 0)
            {
                SQLComm = "delete from RequestsTransferTo where RequestID=" + tblResult.Rows[0]["RequestID"].ToString() +" ; " ;
                foreach (dsRequestsTransferTo.RequestsTransferToRow myRow in tblResult.Rows)
                {
                    SQLComm += " insert into RequestsTransferTo (RequestID, TransferToType, Comments, UserName,TransferDate, PagesQty) " +
                            " values (" + myRow.RequestID + "," + myRow.TransferToType + ",'" + myRow.Comments.Replace("'", "''") + "','" + myRow.UserName.Replace("'", "''") +
                             "','" + myRow.TransferDate.ToString("MM/dd/yyyy") + "'," + myRow.PagesQty + ") ; ";
                }
              
                objConnect.NonQuery(SQLComm);
            }
        }
        public DataSet GetReasonsForRequest(long RequestID)
        {
            SQLComm = "exec spGetReasonsForRequest @RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        public void UpdateManualReasonsForRequest(long RequestID, List<int> ManualReasons)
        {
            SQLComm = "delete from RequestCurrentReasons where RequestID=" + RequestID + " and ReasonCode in (select ReasonCode from Tbl_SugRequestReason where isManual=1) and HistoryRowID=0 and itemType=1; ";
            for (int i = 0; i < ManualReasons.Count; i++)
            {
                SQLComm += " insert into RequestCurrentReasons(RequestID, ReasonCode,ItemType) values (" + RequestID + "," + ManualReasons[i] + ",1); ";
            }
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRequestStatus(long RequestID, string UserName)
        {
            SQLComm = "exec spChangeRequestStatus @RequestID=" + RequestID + ",@UpdateUser='" + UserName.Trim().Replace("'", "''") + "'";

            objConnect.NonQuery(SQLComm);
        }


        public DataSet GetRequestRequirementsForUrgency(long requestID, short urgency)
        {
            SqlCommand cmd = new SqlCommand("spGetRequestRequirementsListForUrgency", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = requestID;
            cmd.Parameters.Add("Urgency", SqlDbType.TinyInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = urgency;

            return objConnect.Execute(cmd);
        }

        public void UpdateRequestRequirementsUrgency(long RequirementID, int Urgency, DateTime ReceiveDate, int DaysToReceive, decimal UrgenTaarifPref, decimal NewUrgenTaarifPref)
        {
            SqlCommand cmd = new SqlCommand("spUpdateRequestRequirementsUrgency", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequirementID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequirementID;
            cmd.Parameters.Add("Urgency", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Urgency;
            cmd.Parameters.Add("ReceiveDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReceiveDate;
            cmd.Parameters.Add("DaysToReceive", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DaysToReceive;
            cmd.Parameters.Add("UrgenTaarifPref", SqlDbType.Decimal);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UrgenTaarifPref;
            cmd.Parameters.Add("NewUrgenTaarifPref", SqlDbType.Decimal);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = NewUrgenTaarifPref;

            objConnect.ExecuteNonQuery(cmd);
        }


        public void UpdateAccidentWebServiceFlag(long RequestID)
        {
            SQLComm = "exec spUpdateAccidentWebServiceFlag @RequestID=" + RequestID;
            //SQLComm = " update Requests set isWebserviceWorked=1 where RequestID=" + RequestID;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateRejectComment(long RequestID, string Comment)
        {
            SQLComm = " exec spUpdateRejectComment @RejectComments='" + Comment.Replace("'", "''") + "', @RequestID=" + RequestID;
            //SQLComm = " update Requests set RejectComments='"+ Comment.Replace("'","''")+"' where RequestID=" + RequestID;
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteRequest(long RequestID, int DeleteReason, string UserName)
        {
            SQLComm = "exec spRequestDeleteLogical @RequestID=" + RequestID + ",@DeleteReasonCode=" + DeleteReason + ",@UpdateUser='" + UserName.Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetRequestStatusReasons (int RequestStatusCode)       
        {
            SqlCommand cmd = new SqlCommand("spGetRequestStatusReasons", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestStatusCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestStatusCode;            

            return objConnect.Execute(cmd);
        }

        public DataSet CheckRequestHasRequirements(long RequestID)
        {
            SqlCommand cmd = new SqlCommand("spCheckRequestHasRequirements", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;

            return objConnect.Execute(cmd);
        }        

        public void UpdateEndTreatmentComment(long RequestID, string Comment)
        {
            SqlCommand cmd = new SqlCommand("spUpdateEndTreatmentComment", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            
            cmd.Parameters.Add("EndTreatmentComments", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Comment;
            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;

            objConnect.ExecuteNonQuery(cmd);
        }
        public void UpdateReceiveDataConfirm(long RequestID, string Comment,int PagesQty)
        {
            SqlCommand cmd = new SqlCommand("spUpdateReceiveDataConfirm", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("Comments", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Comment;
            cmd.Parameters.Add("RequestID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequestID;
            cmd.Parameters.Add("PagesQty", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = PagesQty;
            

            objConnect.ExecuteNonQuery(cmd);
        }
        //get specific request general props 
        public DataSet GetRequesterListWithDebts(int Mosad, int RequesterGroup)
        {
            SQLComm = "exec spGetRequesterListWithDebts @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);       
            dsResult.Tables[0].TableName = "Requester";

            return dsResult;
        }
       

        #region Request Tarifs manage
        //get additional tarifs for request
        public DataSet GetRequestAdditionalTarifs(long RequestID)
        {
            SQLComm = "exec spGetRequestAdditionalTarifs @RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
         //get requirement cost totals 
        public DataSet GetRequirementTotalCostsForRequest(long RequestID)
        {
            SQLComm = "exec spGetRequirementCostForRequest @RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
        
        //set additional tarifs for request
        public void SetRequestAdditionalTarifs(long RequestID,int TarifCode,decimal TarifPrice)
        {
            SQLComm = "exec spSetRequestAdditionalTarifs @RequestID=" + RequestID + ", @TarifCode=" + TarifCode + ",@TarifPrice=" + TarifPrice;
            //SQLComm = " insert into RequestAdditionalTarifs (RequestID, TarifCode, TarifPrice) select " + RequestID + "," + TarifCode + "," + TarifPrice +
            //          " where not exists (select * from RequestAdditionalTarifs where RequestID=" + RequestID + " and TarifCode="+TarifCode+" ) ; ";
           objConnect.NonQuery(SQLComm);

        }
        //delete additional tarifs for request
        public void DeleteRequestAdditionalTarifs(long RequestID, int TarifCode)
        {
            SQLComm = "exec spDeleteRequestAdditionalTarifs @RequestID=" + RequestID + ",@TarifCode=" + TarifCode;
            //SQLComm = "delete from RequestAdditionalTarifs where RequestID=" + RequestID + " and TarifCode="+TarifCode;
            objConnect.NonQuery(SQLComm);

        }
        //get shipping tarifs 
        public DataSet GetShippingTarifs()
        {
            SQLComm = "exec spGetShippingTarifs";
            return objConnect.GetProps(SQLComm);

        }
        //get shipping tarifs for request
        public DataSet GetRequestShippingTarifs(long RequestID)
        {
            SQLComm = "exec spGetRequestShippingTarifs @RequestID=" + RequestID;
            //SQLComm = "select * from vRequestShippingTarifs where RequestID="+RequestID+" order by CreateDate desc";
            return objConnect.GetProps(SQLComm);

        }
        //set additional tarifs for request
        public void AddShippingToRequest(dsRequestShippingTarifs.RequestShippingTarifsRow rowTemp)
        {
            SQLComm = "exec spAddShippingToRequest @RequestID=" + rowTemp.RequestID + ",@TarifCode=" + rowTemp.TarifCode + ",@TarifPrice=" + rowTemp.TarifPrice + ", @Comments='" + rowTemp.Comments.Replace("'", "''") + "'";
            //SQLComm = " insert into RequestShippingTarifs (RequestID, TarifCode,TarifPrice, Comments) values (" + rowTemp.RequestID + "," + rowTemp.TarifCode + "," + rowTemp.TarifPrice + ",'" + rowTemp.Comments.Replace("'", "''") + "') ; ";
           objConnect.NonQuery(SQLComm);

        }
        //update additional tarifs for request
        public void UpdateShippingToRequest(long RowID,string Comments )
        {
            SQLComm = "exec spUpdateShippingToRequest @Comments='" + Comments.Replace("'", "''") + "', @RowID=" + RowID;
            //SQLComm = " update RequestShippingTarifs set Comments='"+Comments.Replace("'","''")+"' where RowID="+RowID;
            objConnect.NonQuery(SQLComm);

        }
        //update additional tarifs for request
        public int CheckTarifForRequesterGroup(long RequestID,int SystemCode)
        {
            SQLComm = "exec spCheckTarifForRequesterGroup @RequestID=" + RequestID + ",@SystemCode=" + SystemCode;
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["TaarifType"].ToString());
            else
                return 0;

        }

        #endregion
        #region PersonalData Manage

        public DataSet GetPersonDemographyData(long TZNumber)
        {
            SQLComm = "exec spGetPersonDemographyData @TZNumber=" + TZNumber;
            //SQLComm = "select * from vDemographyData where TZNumber=" + TZNumber;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetPersonDemographyDataForRequest(long RequestID)
        {
            SQLComm = "exec spGetPersonDemographyDataForRequest @RequestID=" + RequestID;
            //SQLComm = "select * from vRequestDemographyData where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        public void AddPersonToDemographyData(dsDemographyData.DemographyDataRow tmpRow)
        {
            string DeathDate = "NULL", AccidentDate = "NULL", ZakautSince = "NULL", ImmigrationDate = "NULL", BirthDate="01/01/1900", ClalitJoiningDate="NULL";
            if (tmpRow.DeathDate.ToString().IndexOf("01/01/0001")==-1)
            {
                DeathDate="'"+tmpRow.DeathDate.ToString("yyyy/MM/dd") +"'";
            }
            if (tmpRow.LastAccidentDate.ToString().IndexOf("01/01/0001") == -1)
            {
                AccidentDate="'"+tmpRow.LastAccidentDate.ToString("yyyy/MM/dd") +"'";
            }
            if (tmpRow.ZakautSince.ToString().IndexOf("01/01/0001") == -1)
            {
                ZakautSince = "'" + tmpRow.ZakautSince.ToString("yyyy/MM/dd") + "'";
            }
            if (tmpRow.ImmigrationDate.ToString().IndexOf("01/01/0001") == -1)
            {
                ImmigrationDate = "'" + tmpRow.ImmigrationDate.ToString("yyyy/MM/dd") + "'";
            }
            if (tmpRow.BirthDate.ToString().IndexOf("01/01/0001") == -1)
            {
                BirthDate = "'" + tmpRow.BirthDate.ToString("yyyy/MM/dd") + "'";
            }
            if (tmpRow.ClalitJoiningDate.ToString().IndexOf("01/01/0001") == -1)
            {
                ClalitJoiningDate = "'" + tmpRow.ClalitJoiningDate.ToString("yyyy/MM/dd") + "'";
            }
            SQLComm = "insert into DemographyData (TZNumber,SifratBikoret) " +
                    " select " + tmpRow.TZNumber + ","+ tmpRow.SifratBikoret+" where not exists ( select * from DemographyData where TZNumber=" + tmpRow.TZNumber + ") ; ";
            SQLComm += " update DemographyData set  LastName='" + tmpRow.LastName.Trim().Replace("'", "''") + "', FirstName='" + tmpRow.FirstName.Trim().Replace("'", "''") +
                   "',FatherName='" + tmpRow.FatherName.Trim().Replace("'", "''") + "', Street='" + tmpRow.Street.Trim().Replace("'", "''") + "', House='" + tmpRow.House.Trim().Replace("'", "''") +
                   "',CityCode=" + tmpRow.CityCode + ",ZipCode=" + tmpRow.ZipCode + ", PhoneArea1='" + tmpRow.PhoneArea1.Trim().Replace("'", "''") + "', Phone1='" + tmpRow.Phone1.Trim().Replace("'", "''") +
                   "', FaxArea='" + tmpRow.FaxArea.Trim().Replace("'", "''") + "',Fax='" + tmpRow.Fax.Trim().Replace("'", "''") + "', EMail='" + tmpRow.EMail.Trim().Replace("'", "''") +
                   "', BirthDate=" + BirthDate + ", Sex='" + tmpRow.Sex.Trim().Replace("'", "''") + "', ZakautCode=" + tmpRow.ZakautCode +
                   ",MainClinicCode=" + tmpRow.MainClinicCode + ", DoctorLicenseNumber=" + tmpRow.DoctorLicenseNumber +
                   ",DeathDate=" + DeathDate + ", LastAccidentDate=" + AccidentDate + ",ZakautSince=" +ZakautSince+",ImmigrationDate="+ImmigrationDate+
                   ",MahozCode=(select top 1 Mosad from Tbl_Mosadot where MosadDemogCode=" + tmpRow.MahozCode + "),BirthCountry=" + tmpRow.BirthCountry +
                   ",ClinicExemption=" + tmpRow.ClinicExemption + ",DiscountPercent=" + tmpRow.DiscountPercent + ",JobDoctor=" + tmpRow.JobDoctor + ",PersonalType=" + tmpRow.PersonalType + 
                   ",MainTZNumber=" + tmpRow.MainTZNumber + ",MotherName='" + tmpRow.MotherName.Replace("'", "''") + "',MotherID=" + tmpRow.MotherID + " ,LastNamePrevious='" + tmpRow.LastNamePrevious.Trim().Replace("'", "''") + 
                   "', MobilePhone='"+tmpRow.MobilePhone.Replace("'","''") + "',SifratBikoret="+ tmpRow.SifratBikoret +
                   ",ClalitJoiningDate="+ ClalitJoiningDate + ",FatherID="+tmpRow.FatherID + ",PassportNo='"+ tmpRow.PassportNo+ "',OfekConfident="+ tmpRow.OfekConfident+
                   " where TZNumber=" + tmpRow.TZNumber;

            objConnect.NonQuery(SQLComm);
        }
        public void UpdatePersonDemographyData(dsDemographyData.DemographyDataRow tmpRow)
        {
            string DeathDate = "NULL", AccidentDate = "NULL", ZakautSince = "NULL", ImmigrationDate = "NULL", BirthDate = "NULL";
            if (tmpRow.DeathDate.ToString().IndexOf("01/01/0001") == -1)
            {
                DeathDate = "'" + tmpRow.DeathDate.ToString("MM/dd/yyyy") + "'";
            }
            if (tmpRow.LastAccidentDate.ToString().IndexOf("01/01/0001") == -1)
            {
                AccidentDate = "'" + tmpRow.LastAccidentDate.ToString("MM/dd/yyyy") + "'";
            }
            if (tmpRow.ZakautSince.ToString().IndexOf("01/01/0001") == -1)
            {
                ZakautSince = "'" + tmpRow.ZakautSince.ToString("MM/dd/yyyy") + "'";
            }
            if (tmpRow.ImmigrationDate.ToString().IndexOf("01/01/0001") == -1)
            {
                ImmigrationDate = "'" + tmpRow.ImmigrationDate.ToString("MM/dd/yyyy") + "'";
            }
            if (tmpRow.BirthDate.ToString().IndexOf("01/01/0001") == -1)
            {
                BirthDate = "'" + tmpRow.BirthDate.ToString("MM/dd/yyyy") + "'";
            }
            SQLComm = "update DemographyData set  LastName='" + tmpRow.LastName.Trim().Replace("'", "''") + "', FirstName='" + tmpRow.FirstName.Trim().Replace("'", "''") +
                    "',FatherName='" + tmpRow.FatherName.Trim().Replace("'", "''") + "', Street='" + tmpRow.Street.Trim().Replace("'", "''") + "', House='" + tmpRow.House.Trim().Replace("'", "''") +
                    "',CityCode=" + tmpRow.CityCode + ",ZipCode=" + tmpRow.ZipCode + ", PhoneArea1='" + tmpRow.PhoneArea1.Trim().Replace("'", "''") + "', Phone1='" + tmpRow.Phone1.Trim().Replace("'", "''") +
                    "', FaxArea='" + tmpRow.FaxArea.Trim().Replace("'", "''") + "',Fax='" + tmpRow.Fax.Trim().Replace("'", "''") + "', EMail='" + tmpRow.EMail.Trim().Replace("'", "''") +
                    "', BirthDate='" + BirthDate + "', Sex='" + tmpRow.Sex.Trim().Replace("'", "''") + "', ZakautCode=" + tmpRow.ZakautCode +
                    ",MainClinicCode=" + tmpRow.MainClinicCode + ", DoctorLicenseNumber="+tmpRow.DoctorLicenseNumber+
                    ",DeathDate=" + DeathDate + ", LastAccidentDate='" + AccidentDate +
                    "',ClinicExemption=" + tmpRow.ClinicExemption + ",DiscountPercent=" + tmpRow.DiscountPercent +  ", LastNamePrevious='" + tmpRow.LastNamePrevious.Trim().Replace("'", "''") + "' where TZNumber=" + tmpRow.TZNumber;

            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetPersonAccidents(long TZNumber)
        {
            SQLComm = "exec spGetPersonAccidents @TZNumber=" + TZNumber;
            //SQLComm = "select * from vAccidents where TZNumber=" + TZNumber+" order by AccidentDate desc";
            return objConnect.GetProps(SQLComm);
        }
        public void ResetPersonAccidents(dsAccidents.AccidentsDataTable tblTemp,long TZNumber)
        {
            SQLComm = "delete from Accidents where TZnumber=" + TZNumber+ " ; ";
            foreach (dsAccidents.AccidentsRow tmpRow in tblTemp.Rows)
            {
                 SQLComm += " insert into Accidents (TZnumber, SifratBikoret, AccidentCode, AccidentDate, AccidentStatus,PoliceConfirm, BituahLeumiForm, BituahLeumiConfirm) " +
                    " values (" + tmpRow.TZnumber + "," + tmpRow.SifratBikoret + "," + tmpRow.AccidentCode +
                    ",'" + tmpRow.AccidentDate.ToString("MM/dd/yyyy") + "'," + tmpRow.AccidentStatus + ","+tmpRow.PoliceConfirm+","+tmpRow.BituahLeumiForm+","+tmpRow.BituahLeumiConfirm+") ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        public void AddPersonAccident(dsAccidents.AccidentsRow tmpRow)
        {

            SQLComm = "insert into Accidents (TZnumber, SifratBikoret, AccidentCode, AccidentDate, AccidentStatus,PoliceConfirm, BituahLeumiForm, BituahLeumiConfirm) " +
                    " values (" + tmpRow.TZnumber + "," + tmpRow.SifratBikoret + "," + tmpRow.AccidentCode +
                    ",'" + tmpRow.AccidentDate.ToString("MM/dd/yyyy") + "'," + tmpRow.AccidentStatus + ","+tmpRow.PoliceConfirm+","+tmpRow.BituahLeumiForm+","+tmpRow.BituahLeumiConfirm+")";
                   
                    
            objConnect.NonQuery(SQLComm);
        }
        public void UpdatePersonAccident(dsAccidents.AccidentsRow tmpRow)
        {
            SQLComm = "update Accidents set AccidentCode=" + tmpRow.AccidentCode + ", AccidentDate='" + tmpRow.AccidentDate.ToString("MM/dd/yyyy") + 
                       "', AccidentStatus= " + tmpRow.AccidentStatus + "  where AccidentID=" + tmpRow.AccidentID;

            objConnect.NonQuery(SQLComm);
        }
        public void DeletePersonAccident(int AccidentID)
        {
            SQLComm = "exec spDeletePersonAccident @AccidentID=" + AccidentID;
            //SQLComm = "delete from  Accidents   where AccidentID=" + AccidentID;

            objConnect.NonQuery(SQLComm);
        }
        public void AddToDeathCheckLog(long RequestID,DateTime DeathDate,string UserName)
        {
            string strDeathDate = "NULL";
            if (DeathDate.CompareTo(DateTime.Parse("01/01/0001"))>0)
            {
                strDeathDate = "'" + DeathDate.ToString("MM/dd/yyyy") + "'";
            }
            SQLComm = "exec spAddToDeathCheckLog @RequestID=" + RequestID + ",@DeathDate=" + strDeathDate + ",@UserName='" + UserName.Replace("'", "''") + "'";
           
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetWSOLDPacientClinicHistory(long TZNumber)
        {
            SQLComm = "exec spGetWSOLDPacientClinicHistory @TZnumber='" + TZNumber+"'";
            return objConnect.GetProps(SQLComm);
        }
        
        #endregion
        #region  request Letters Manage

        public DataSet AddLetterToHistory(dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow tmpRow)
        {
            SQLComm = "exec spAddLetterToRequestRequirement @RequestID=" + tmpRow.RequestID + ",@RequirementID=" + tmpRow.RequirementID +
                        ",@LetterCode=" + tmpRow.LetterCode + ",@HTMLBODY=N'" + tmpRow.HTMLBODY.Replace("'", "''") +
                         "',@UserName='" + tmpRow.UserName.Trim().Replace("'", "''") + "',@WorkerID="+tmpRow.WorkerID;

            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetLettersHistoryForRequest(long RequestID)
        {
            SQLComm = "exec spGetLettersHistoryForRequest @RequestID=" + RequestID;
            //SQLComm = "select * from vTbl_SugLettersRequestHistory where RequirementID=0 and RequestID=" + RequestID+ " order by CreateDate desc ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetLettersHistoryForRequirement(long RequirementID)
        {
            SQLComm = "exec spGetLettersHistoryForRequirement @RequirementID=" + RequirementID;
            //SQLComm = "select * from vTbl_SugLettersRequestHistory where RequirementID=" + RequirementID + " order by CreateDate desc ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetHasLettersHistoryForRequirement(long RequirementID)
        {
            SQLComm = "exec spGetHasLettersHistoryForRequirement @RequirementID=" + RequirementID;
            //SQLComm = select 1 from vTbl_SugLettersRequestHistory where RequirementID = @RequirementID ";
            return objConnect.GetProps(SQLComm);
        }
        
        public DataSet GetLettersHistoryForDTM(int DTMNumber)
        {
            SQLComm = "exec spGetLettersHistoryForDTM @DTMNumber=" + DTMNumber;
            //SQLComm = "select * from vTbl_SugLettersRequestHistory where RequirementID=" + RequirementID + " order by CreateDate desc ";
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetLettersHistoryForDTMNumber(int DTMNumber)
        {
            SQLComm = "exec spGetLettersHistoryForDTMNumber @DTMNumber=" + DTMNumber;
            //SQLComm = "select * from vTbl_SugLettersRequestHistory where RequirementID=" + RequirementID + " order by CreateDate desc ";
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetLetterPropsFromHistory(long LetterRowID)
        {
            SQLComm = "exec spGetLetterPropsFromHistory @LetterRowID=" + LetterRowID;
            //SQLComm = "select * from vTbl_SugLettersRequestHistory where RowID=" + LetterRowID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetResonsForLetter(long RequestID)
        {
            SQLComm = "exec spGetResonsForLetter @RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetPaymentTypesForLetter(long RequestID,int Mosad)
        {
            SQLComm = "exec spGetPaymentTypesForLetter @RequestID=" + RequestID+",@MosadCode="+Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetPaymentTypesForLetterDTM(long DTMCode)
        {
            SQLComm = "exec spGetPaymentTypesForLetterDTM @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetPaymentTypesForLetterpayRemind(long PayReminderMerukazid)
        {
            SQLComm = "exec spGetPaymentTypesForLetterPayRemind @PayReminderMerukazid=" + PayReminderMerukazid;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet AddUnitReminderLtterToHistory(int ReminderPackNumber, dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow tmpRow)
        {
            SQLComm = "exec spSaveUnitReminderLetter @ReminderPackNumber=" + ReminderPackNumber + 
                        ",@LetterCode=" + tmpRow.LetterCode + ",@HTMLBODY=N'" + tmpRow.HTMLBODY.Replace("'", "''") +
                         "',@UserName='" + tmpRow.UserName.Trim().Replace("'", "''") + "'";

            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region  Merukaz Letters Manage

        public DataSet AddMerukazLetterToHistory(dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow tmpRow,int ItemType)
        {
            SQLComm = "exec spAddLetterToMerukazim @ItemID=" + tmpRow.RequestID + ",@ItemType=" + ItemType +
                        ",@LetterCode=" + tmpRow.LetterCode + ",@HTMLBODY=N'" + tmpRow.HTMLBODY.Replace("'", "''") +
                         "',@UserName='" + tmpRow.UserName.Trim().Replace("'", "''") + "'";

            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetMerukazLettersHistoryForItem(long ItemID, int ItemType)
        {
            SQLComm = "exec spGetMerukazLettersHistoryForItem @ItemID=" + ItemID + ", @ItemType=" + ItemType;
            //SQLComm = "select * from vTbl_SugLettersMerukazimHistory where ItemID=" + ItemID + " and ItemType=" + ItemType + " order by CreateDate desc ";
            return objConnect.GetProps(SQLComm);
        }
       
        public DataSet GetMerukazLetterPropsFromHistory(long LetterRowID)
        {
            SQLComm = "exec spGetMerukazLetterPropsFromHistory @LetterRowID=" + LetterRowID;
            //SQLComm = "select * from vTbl_SugLettersMerukazimHistory where RowID=" + LetterRowID;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Deleted Vasars Manage
        public DataSet GetPatientDataForVasar(string FullTZNumber)
        {
            SQLComm = "select * from SIEBEL.CL_BLOCK_CONFIDENTIALITY where id_num='" + FullTZNumber.Replace(" ","")+"'";

            return objOracleConnect.GetProps(SQLComm);
        }

        public void DeleteVasarForRequest(long RequestID, string UserName, int isDeleted)
        {
            SQLComm = "exec spDeleteVasarForRequest @RequestID="+RequestID+",@UserName='"+UserName.Replace("'","''")+"',@isDelete=" + isDeleted;

            objConnect.NonQuery(SQLComm);
        }
        public DataSet CheckVasarDeletedForRequest(long RequestID)
        {
            SQLComm = "exec spCheckVasarDeletedForRequest @RequestID=" + RequestID ;

           return objConnect.GetProps(SQLComm);
        }
        #endregion

    }

}
