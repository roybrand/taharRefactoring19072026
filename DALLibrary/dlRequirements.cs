using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using DALLibrary.DataSets;



namespace DALLibrary
{
    public class dlRequirements
    { 
        protected DBConnect objConnect;
        //protected DBConnect objConnectATD;

        protected string SQLComm = "";
        public dlRequirements()
        {
            objConnect = new DBConnect();
           // objConnectATD = new DBConnect(2);
        }
        // create new Requirement 
        public long    CreateRequirement(dsRequirements.RequirementsRow tmpRow,long OrderRowID)
        {            
            string strDate4PaymentLetter, strClientRecievingDate,strFileFromDate,strFileToDate,strClinicReceiveDate;
            if (tmpRow.Date4PaymentLetter == DateTime.MinValue)
                strDate4PaymentLetter = "NULL";
            else
                strDate4PaymentLetter ="'"+ tmpRow.Date4PaymentLetter.ToString("MM/dd/yyyy")+"'";

            if (tmpRow.ClientRecievingDate == DateTime.MinValue)
                strClientRecievingDate = "NULL";
            else
                strClientRecievingDate = "'" + tmpRow.ClientRecievingDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.FileFromDate == DateTime.MinValue)
                strFileFromDate = "NULL";
            else
                strFileFromDate = "'" + tmpRow.FileFromDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.FileToDate == DateTime.MinValue)
                strFileToDate = "NULL";
            else
                strFileToDate = "'" + tmpRow.FileToDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.FromClinicReceiveDate == DateTime.MinValue)
                strClinicReceiveDate = "NULL";
            else
                strClinicReceiveDate = "'" + tmpRow.FromClinicReceiveDate.ToString("MM/dd/yyyy") + "'";

            //if (tmpRow.PaymentType == 51008 || tmpRow.PaymentType == 51022) //  low taarif of pages only taarif 
            //    tmpRow.DiscountPersent = 0;


            SQLComm = "insert into Requirements (RequestID, RequirementNumber,Date4PaymentLetter," +
                    " UnitCode, DoctorLicenseNumber, FileType, DeliveryType, PaymentType, Status, InnerStatus, PrintOptionCode," +
                       " Comments, isAutoLetterDevelope, DaysToClinicRecieve, ClientRecievingDate, UpdateUser, CreateUser,MainTarifCost,CommentToUnit,CommentToRequester,FileFromDate,FileToDate,SystemCode,CopierCode,PDFContactPerson,PageQty,DiscountPersent,UrgenTaarifType,DoctorID,FromClinicReceiveDate,isInternal,SugMirpaaMikumFileGroup,PagesCost,FreePagesQy,Mosad,DiskQty,DiskBasicTaarifCost,OrderRowID) values (" +
                       tmpRow.RequestID + ",(select isnull(max(RequirementNumber),0)+1 from Requirements where RequestID=" + tmpRow.RequestID + "  and RequirementParentID=0)," +
                       strDate4PaymentLetter + "," + tmpRow.UnitCode + "," + tmpRow.DoctorLicenseNumber + "," + tmpRow.FileType +
                       "," + tmpRow.DeliveryType + "," + tmpRow.PaymentType + "," + tmpRow.Status + "," + tmpRow.InnerStatus + "," + tmpRow.PrintOptionCode +
                       ",'" + tmpRow.Comments.Replace("'", "''") + "'," + tmpRow.isAutoLetterDevelope + "," + tmpRow.DaysToClinicRecieve +
                       "," + strClientRecievingDate + ",'" + tmpRow.UpdateUser.Replace("'", "''") + "','" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.MainTarifCost +
                       ",'" + tmpRow.CommentToUnit.Replace("'", "''") + "','" + tmpRow.CommentToRequester.Replace("'", "''") + "'," + strFileFromDate + "," + strFileToDate + "," + tmpRow.SystemCode + "," + tmpRow.CopierCode + ",'" + tmpRow.PDFContactPerson.Replace("'", "''") + "'," + tmpRow.PageQty + "," + tmpRow.DiscountPersent + "," + tmpRow.UrgenTaarifType + "," + tmpRow.DoctorID + "," + strClinicReceiveDate + "," + tmpRow.isInternal + "," + tmpRow.SugMirpaaMikumFileGroup + "," + tmpRow.PagesCost + "," + tmpRow.FreePagesQy + "," + tmpRow.MosadCode + "," + tmpRow.DiskQty + "," + tmpRow.DiskBasicTaarifCost + ","+ OrderRowID+") ; " +
                       " select @@IDENTITY as NewID";
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                SQLComm = "exec spChangeRequirementStatus @RequirementID=" + tblResult.Rows[0]["NewID"].ToString() +
                                ",@InnerStatus=" + tmpRow.InnerStatus + ",@UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") + "'";
                objConnect.NonQuery(SQLComm);
                return long.Parse(tblResult.Rows[0]["NewID"].ToString());
            }
            else
                return 0;
          
        }

        private int GetInnerStatus(long RequirementID)
        {
            DBConnect objConnect = new DBConnect();
            SqlCommand cmd = new SqlCommand("SELECT InnerStatus FROM Requirements WHERE RequirementID = @RequirementID");
            cmd.Parameters.AddWithValue("@RequirementID", RequirementID);
            return Convert.ToInt32(objConnect.ExecuteScalar(cmd));
        }
        public bool ChangeRequirmentInnerstatusByRequirmentId(long RequirementID)
        {
            try
            {
                
                
                
                
                DBConnect objConnect = new DBConnect();

                // Fetch RequestID
                SqlCommand cmd = new SqlCommand("SELECT RequestID FROM Requirements WHERE RequirementID = @RequirementID");
                cmd.Parameters.AddWithValue("@RequirementID", RequirementID);
                long RequestID = Convert.ToInt64(objConnect.ExecuteScalar(cmd));

                // Fetch RequesterRowID
                cmd = new SqlCommand("SELECT RequesterRowID FROM Requests WHERE RequestID = @RequestID");
                cmd.Parameters.AddWithValue("@RequestID", RequestID);
                int RequesterRowID = Convert.ToInt32(objConnect.ExecuteScalar(cmd));

                // Fetch RequesterGroup
                cmd = new SqlCommand("SELECT RequesterGroup FROM Tbl_Requesters WHERE RequesterRowID = @RequesterRowID");
                cmd.Parameters.AddWithValue("@RequesterRowID", RequesterRowID);
                int RequesterGroup = Convert.ToInt32(objConnect.ExecuteScalar(cmd));

                // Determine PDFStatus
                byte PDFStatusGeneric = 0;
                int InnerStatus = GetInnerStatus(RequirementID); // Assume this method fetches InnerStatus

                switch (RequesterGroup)
                {
                    case 4:
                        PDFStatusGeneric = (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110) ? (byte)6 : (byte)105;
                        break;
                    case 5:
                        PDFStatusGeneric = (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110) ? (byte)7 : (byte)105;
                        break;
                    case 7:
                        PDFStatusGeneric = (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110) ? (byte)10 : (byte)105;
                        break;
                    case 22:
                        PDFStatusGeneric = (InnerStatus == 25 || InnerStatus == 8 || InnerStatus == 5 || InnerStatus == 13 || InnerStatus == 4 || InnerStatus == 7 || InnerStatus == 110) ? (byte)14 : (byte)105;
                        break;
                    case 9:
                        PDFStatusGeneric = (InnerStatus == 5) ? (byte)8 : (byte)105;
                        break;
                    case 2:
                        PDFStatusGeneric = (InnerStatus == 2 || InnerStatus == 99 || InnerStatus == 91 || InnerStatus == 3 || InnerStatus == 110 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8) ? (byte)105 : (InnerStatus == 109 ? (byte)9 : PDFStatusGeneric);
                        break;
                    case 10:
                        PDFStatusGeneric = (InnerStatus == 2 || InnerStatus == 99 || InnerStatus == 91 || InnerStatus == 3 || InnerStatus == 110 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8 || InnerStatus == 110) ? (byte)105 : (InnerStatus == 109 ? (byte)12 : PDFStatusGeneric);
                        break;
                    case 1:
                    case 20:
                        PDFStatusGeneric = (InnerStatus == 99 || InnerStatus == 110 || InnerStatus == 3 || InnerStatus == 91 || InnerStatus == 2 || InnerStatus == 25 || InnerStatus == 7 || InnerStatus == 13 || InnerStatus == 5 || InnerStatus == 8) ? (byte)105 : (InnerStatus == 109 ? (byte)1 : PDFStatusGeneric);
                        break;
                }

                // Update PDFStatus
                return UpdatePdfStatusByRequirmentid(RequirementID, PDFStatusGeneric);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
                return false;
            }
        }

        public bool UpdatePdfStatusByRequirmentid(long RequirementID, byte PDFStatus)
        {
            try
            {
                // Initialize the DBConnect instance
                DBConnect objConnect = new DBConnect();

                // Create the SQL command
                SqlCommand cmd = new SqlCommand();
                cmd.CommandText = "UPDATE Tbl_PDFlist " +
                                  "SET PDFStatus = @PDFStatus, " +
                                  "PDFStatusUpdateDateTime = GETDATE() " +
                                  "WHERE RequirementID = @RequirementID";

                // Add parameters to prevent SQL injection
                cmd.Parameters.AddWithValue("@PDFStatus", PDFStatus);
                cmd.Parameters.AddWithValue("@RequirementID", RequirementID);

                // Execute the command using the DBConnect class
                objConnect.ExecuteNonQuery(cmd);

                return true; // Return true if no exceptions occurred
            }
            catch (Exception ex)
            {
                // Log or handle the exception as needed
                Console.WriteLine("Error updating PDFStatus: " + ex.Message);
                return false;
            }
        }




        public void CreateRequirementAdditionalFields(dsRequirements.RequirementsAdditionalFieldsRow tmpRow)
        {
            //SQLComm = "insert into RequirementsAdditionalFields (RequirementId, AdministrationCode, IsOriginalFile, DeleteReasonCode) values (" 
            //            + tmpRow.RequirementId + "," + tmpRow.AdministrationCode + "," + tmpRow.IsOriginalFile + "," + tmpRow.DeleteReasonCode + ") ;  
            //objConnect.NonQuery(SQLComm);


            SqlCommand cmd = new SqlCommand("spCreateRequirementAdditionalFields", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequirementId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequirementId;
            cmd.Parameters.Add("AdministrationCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.AdministrationCode;
            cmd.Parameters.Add("IsOriginalFile", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.IsOriginalFile;
            cmd.Parameters.Add("DeleteReasonCode", SqlDbType.SmallInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.DeleteReasonCode;

            objConnect.ExecuteNonQuery(cmd);
        }        

        //update Requirement properites
        public void UpdateRequirement(dsRequirements.RequirementsRow tmpRow)
        {
            string strDate4PaymentLetter, strClientRecievingDate, strFileFromDate, strFileToDate, strClinicReceiveDate; ;
            if (tmpRow.Date4PaymentLetter == DateTime.MinValue)
                strDate4PaymentLetter = "NULL";
            else
                strDate4PaymentLetter = "'" + tmpRow.Date4PaymentLetter.ToString("MM/dd/yyyy") + "'";
            if (tmpRow.ClientRecievingDate == DateTime.MinValue)
                strClientRecievingDate = "NULL";
            else
                strClientRecievingDate = "'" + tmpRow.ClientRecievingDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.FileFromDate == DateTime.MinValue)
                strFileFromDate = "NULL";
            else
                strFileFromDate = "'" + tmpRow.FileFromDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.FileToDate == DateTime.MinValue)
                strFileToDate = "NULL";
            else
                strFileToDate = "'" + tmpRow.FileToDate.ToString("MM/dd/yyyy") + "'";

            if (tmpRow.FromClinicReceiveDate == DateTime.MinValue)
                strClinicReceiveDate = "NULL";
            else
                strClinicReceiveDate = "'" + tmpRow.FromClinicReceiveDate.ToString("MM/dd/yyyy") + "'";
        

            SQLComm = "update Requirements set Date4PaymentLetter=" + strDate4PaymentLetter +
                    ",UnitCode=" + tmpRow.UnitCode + ",DoctorLicenseNumber=" + tmpRow.DoctorLicenseNumber +
                    ", FileType=" + tmpRow.FileType + ", DeliveryType=" + tmpRow.DeliveryType + ", PaymentType=" + tmpRow.PaymentType +
                    ",PrintOptionCode=" + tmpRow.PrintOptionCode + ",Comments='" + tmpRow.Comments.Replace("'", "''") +
                    "', isAutoLetterDevelope=" + tmpRow.isAutoLetterDevelope + ", DaysToClinicRecieve=" + tmpRow.DaysToClinicRecieve +
                    ", ClientRecievingDate=" + strClientRecievingDate +
                    ", UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") +
                    "',MainTarifCost=" + tmpRow.MainTarifCost +
                    ",CommentToUnit='" + tmpRow.CommentToUnit.Replace("'", "''") + "',CommentToRequester='" + tmpRow.CommentToRequester.Replace("'", "''") +
                    "',FileFromDate=" + strFileFromDate + ",FileToDate=" + strFileToDate + ", SystemCode=" + tmpRow.SystemCode + ",CopierCode=" + tmpRow.CopierCode +
                    ",PDFContactPerson='" + tmpRow.PDFContactPerson.Replace("'", "''") + "',PageQty=" + tmpRow.PageQty + ",UrgenTaarifType=" + tmpRow.UrgenTaarifType + ",DoctorID=" + tmpRow.DoctorID +
                    ",FromClinicReceiveDate=" + strClinicReceiveDate + ",SugMirpaaMikumFileGroup=" + tmpRow.SugMirpaaMikumFileGroup +
                    ",PagesCost=" + tmpRow.PagesCost + ",FreePagesQy=" + tmpRow.FreePagesQy + ",Mosad=" + tmpRow.MosadCode + ",DiskQty=" + tmpRow.DiskQty + ",DiskBasicTaarifCost=" + tmpRow.DiskBasicTaarifCost + " where RequirementID=" + tmpRow.RequirementID + " ; " +
                    " exec spChangeRequirementStatus @RequirementID=" + tmpRow.RequirementID +
                                ",@InnerStatus=" + tmpRow.InnerStatus + ",@UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }

        public void UpdateRequirementAdditionalFields(dsRequirements.RequirementsAdditionalFieldsRow tmpRow)
        {
            SQLComm = "update RequirementsAdditionalFields set " +
                      "AdministrationCode = " + tmpRow.AdministrationCode +
                      ", IsOriginalFile = " + tmpRow.IsOriginalFile +
                      ", DeleteReasonCode = " + tmpRow.DeleteReasonCode +
                      " where RequirementId = " + tmpRow.RequirementId +";  exec spUpdateRequirementDataForReports "+tmpRow.RequirementId ;

            objConnect.NonQuery(SQLComm);
        }

        public void LogicalDeleteRequirementAdditionalFields(dsRequirements.RequirementsAdditionalFieldsRow tmpRow, string UpdateUser)
        {
            SQLComm = "update RequirementsAdditionalFields set " +
                      "AdministrationCode = " + tmpRow.AdministrationCode +
                      ", IsOriginalFile = " + tmpRow.IsOriginalFile +
                      ", DeleteReasonCode = " + tmpRow.DeleteReasonCode +
                      " where RequirementId = " + tmpRow.RequirementId + ";" +
                      " exec spChangeRequirementStatus @RequirementID=" + tmpRow.RequirementId +
                                ",@InnerStatus=30, @UpdateUser='" + UpdateUser.Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }

        //update Requirement TAARIF properites
        public void UpdateRequirementTaarif(dsRequirements.RequirementsRow tmpRow)
        {
            SQLComm = "exec spUpdateRequirementTaarif " +
                      "@PaymentType=" + tmpRow.PaymentType +
                      ",@UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") +
                      "',@MainTarifCost=" + tmpRow.MainTarifCost +
                      ",@PageQty=" + tmpRow.PageQty +
                      ",@UrgenTaarifType=" + tmpRow.UrgenTaarifType +
                      ",@RequirementID=" + tmpRow.RequirementID +
                      ",@PageCost=" + tmpRow.PagesCost;

            if (tmpRow.PaymentType == 51014)
                SQLComm += "; update Requirements set DiskQty=" + tmpRow.DiskQty +
                         ", DiskBasicTaarifCost=" + tmpRow.DiskBasicTaarifCost +
                         ",MainTarifCost=" + tmpRow.MainTarifCost+
                     " where RequirementID=" + tmpRow.RequirementID;
            objConnect.NonQuery(SQLComm);

        }
     
       
        //get specific Requirement general props 
        public DataSet GetRequirementGeneralProperites(long RequirementID,long RequestID)
        {
            SQLComm = "exec spGetRequirementGeneralProperites @RequirementID=" + RequirementID + ",@RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        
        //get specific Requirement status history
        public DataSet GetRequirementStatusHistory(long RequirementID)
        {
            DataSet dsResult = new DataSet();

            return dsResult;
        }
        //get list of Requirement by search parameters
        public DataSet GetRequirementsListForRequest(long RequestID)
        {
            SQLComm = "exec spGetRequirementsListForRequest @RequestID=" + RequestID;
            //SQLComm = "select * from vRequirementsShort where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
            
        }
        //build list of Requirements for Excel
        public void BuildRequirementsListForRequestExcel(long RequestID,string UserName)
        {
            SQLComm = "exec spBuildRequirementsListForRequestExcel @RequestID=" + RequestID+",@UserName='"+UserName.Replace("'","''")+"'";
     
             objConnect.NonQuery(SQLComm);

        }
        //get list of Requirement for threatment steps
        public DataSet GetRequirementsListForRequestSteps(long RequestID)
        {
            SQLComm = "exec spGetRequirementsListForRequestSteps @RequestID=" + RequestID;
            //SQLComm = "select 0 as RequirementID ,'כללי' as RequirementNumber union all  select RequirementID,cast(RequirementNumber as varchar(10)) as RequirementNumber from vRequirementsShort where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
        //get dropdown list tables
        public DataSet GetRequirementGeneralDPTTables(int Mosad, int ZakautCode, long RequestID, long RequirementID)
        {

            SQLComm = "exec spGetRequirementGeneralDPTTables @Mosad=" + Mosad + ",@ZakautCode=" + ZakautCode + ",@RequestID=" + RequestID + ",@RequirementID=" + RequirementID;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "FileType";
            dsResult.Tables[1].TableName = "DeliveryTypes";
            dsResult.Tables[2].TableName = "PrintOptions";
            dsResult.Tables[3].TableName = "Tarifim";
            dsResult.Tables[4].TableName = "SystemType";
            dsResult.Tables[5].TableName = "Copier";
            dsResult.Tables[6].TableName = "StepTypes";
            dsResult.Tables[7].TableName = "PaymentType";
            dsResult.Tables[8].TableName = "CardTypes";
            dsResult.Tables[9].TableName = "Urgency";
            dsResult.Tables[10].TableName = "RequestedFileType";
            dsResult.Tables[11].TableName = "SugMirpaaMikumFileGroup";
            //dsResult.Tables[12].TableName = "SugMirpaaMikumFileGroup";
            dsResult.Tables[13].TableName = "DiscountReason";
            dsResult.Tables[14].TableName = "MahozotForExSupplier";

            return dsResult;
        }
        //get list of Requirement by search parameters
        public DataSet GetRequirementsStatusHistoryForRequest(long RequestID)
        {
            SQLComm = "exec spGetRequirementsStatusHistoryForRequest @RequestID=" + RequestID;
            //SQLComm = "select * from vRequirementStatusHistory where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
        //get list of Requirement sons by search parameters
        public DataSet GetRequirementsSonsStatusHistory(long RequirementFatherID)
        {
            SQLComm = "exec spGetRequirementsSonsStatusHistory @RequirementFatherID=" + RequirementFatherID;
            //SQLComm = "select * from vRequirementStatusHistory where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
        //update inner status for requirement
        public void UpdateRequirementInnerStatus(long RequirementID, int InnerStatus, string Username)
        {
            SQLComm = "exec spChangeRequirementStatus @RequirementID=" + RequirementID +
                                ",@InnerStatus=" + InnerStatus + ",@UpdateUser='" + Username.Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
        //get additional tarifs for requirement
        public DataSet GetRequirementAddiotnalTarifs(long RequirementID,long RequestID)
        {
            SQLComm = "exec spGetRequirementAdditionalTarifs @RequirementID=" + RequirementID + ",@RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
          //set additional tarifs for requirement
        public DataSet SetRequirementAddiotnalTarifs(long RequirementID,dsRequirementAdditionalTarifs.RequirementAdditionalTarifsDataTable tblTemp)
        {
            SQLComm = "delete from RequirementAdditionalTarifs where RequirementID=" + RequirementID + " ; ";
            foreach (dsRequirementAdditionalTarifs.RequirementAdditionalTarifsRow myRow in tblTemp.Rows)
            {
                SQLComm += " insert into RequirementAdditionalTarifs (RequirementID, TarifCode, TarifPrice) values ("+myRow.RequirementID+","+myRow.TarifCode+","+myRow.TarifPrice+") ; ";
            }

            return objConnect.GetProps(SQLComm);

        }

        public void UpdateRequestedFileTypes(long RequirementID, string[] FileList, bool isBLOrder)
        {
            string TaharFileType = "isnull((select top 1 FileType from Tbl_SugFilePerMiktzoaDoctors " +
                                 " where SystemCode = 99 and MiktzoaCode = " + FileList[0] + "),28) ";

            SQLComm = "delete from RequirementRequestedFileTypes where RequirementID=" + RequirementID+" ; ";
            if (isBLOrder)
                SQLComm += "insert into RequirementRequestedFileTypes (RequirementID, FileType) values (" + RequirementID + "," + TaharFileType + ") ; ";
            else
                for (int i = 0; i < FileList.Length; i++)
                {
                    SQLComm += "insert into RequirementRequestedFileTypes (RequirementID, FileType) values (" + RequirementID + "," + FileList[i] + ") ; ";
                }
            SQLComm += " exec spUpdateRequirementDataForReports @RequirementID=" + RequirementID;
            objConnect.NonQuery(SQLComm);
        }
        public void CreateRequirementsFromPhysioTherapy(long RequestID, string[] Units, string UserName, string FromDate, string Todate, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType, string[] Mosdot,long CurrentOrderRowID)
        {
            if(FromDate.Trim().Length==0)
                FromDate="NULL";
            else
                FromDate="'"+DateTime.Parse(FromDate).ToString("MM/dd/yyyy")+"'";

            if (Todate.Trim().Length == 0)
            {
                if(Todate.Trim().Length >0)
                    Todate = "'" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                else
                    Todate = "NULL";
            }
            else
                Todate = "'" + DateTime.Parse(Todate).ToString("MM/dd/yyyy") + "'";

            string strRecieveDate;
            if (RecieveDate == DateTime.MinValue)
                strRecieveDate = "NULL";
            else
                strRecieveDate = "'" + RecieveDate.ToString("MM/dd/yyyy") + "'";

            for (int i = 0; i < Units.Length; i++)
            {
                SQLComm = "exec spCreateRequirementsFromPhysioTherapy @RequestID=" + RequestID + ", @UnitCode=" + Units[i] + ",@FromDate="+FromDate+",@ToDate="+Todate+",@UserName='" + UserName.Replace("'","''") +
                    "' ,@RecieveDate=" + strRecieveDate + ", @DaysToRecieve=" + DaysToRecieve + ",@UrgenTaarifPref=" + UrgenTaarifPref + ",@UrgenTaarifType=" + UrgenType+",@MosadSource="+Mosdot[i]+ ",@OrderRowID="+CurrentOrderRowID; 
                objConnect.NonQuery(SQLComm);
            }

           
        }

        public int [] CreateRequirementsFromFileLOcations(long RequestID, DataTable FileLocations, string UserName,int Mosad)
        {
            int[] RequirementsIDs = new int[FileLocations.Rows.Count];
            for (int i = 0; i < FileLocations.Rows.Count; i++)
            {
                SQLComm = "exec spCreateRequirementsFromFileLocations @RequestID="+RequestID+",@MosadMF="+Mosad+
                          ",@ArchiveCode=" + FileLocations.Rows[i]["ArchiveCode"].ToString() + ",@FileType=" + FileLocations.Rows[i]["FileType"].ToString() + ",@UserName='" + UserName.Replace("'", "''") + "' ; ";
                DataTable tblResult= objConnect.GetProps(SQLComm).Tables[0];
                if (tblResult.Rows.Count > 0)
                    RequirementsIDs[i] = int.Parse(tblResult.Rows[0]["RequirementID"].ToString());
                else
                    RequirementsIDs[i] = 0;
            }

            return RequirementsIDs;
        }

        public void CreateRequirementsFromCommunityVisits(long RequestID, DataTable UnitVisits, string UserName, string FromDate, string Todate, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType, int RowIndex,long OrderRowID)
        {
            if (FromDate.Trim().Length == 0)
                FromDate = "NULL";
            else
                FromDate = "'" + DateTime.Parse(FromDate).ToString("MM/dd/yyyy") + "'";

            if (Todate.Trim().Length == 0)
            {
                if (Todate.Trim().Length > 0)
                    Todate = "'" + DateTime.Today.ToString("MM/dd/yyyy") + "'";
                else
                    Todate = "NULL";
            }
            else
                Todate = "'" + DateTime.Parse(Todate).ToString("MM/dd/yyyy") + "'";

            string strRecieveDate;
            if (RecieveDate == DateTime.MinValue)
                strRecieveDate = "NULL";
            else
                strRecieveDate = "'" + RecieveDate.ToString("MM/dd/yyyy") + "'";

            
                SQLComm = "exec spCreateRequirementsFromCommunityVisits @RequestID=" + RequestID + ", @UnitCode=" + UnitVisits.Rows[RowIndex]["UnitCode"].ToString() + ",@DoctorName='" + UnitVisits.Rows[RowIndex]["DoctorName"].ToString().Replace("'", "''") +
                                  "',@DoctorProfesion='" + UnitVisits.Rows[RowIndex]["DoctorProfesion"].ToString().Replace("'", "''") + "',@FromDate=" + FromDate + ",@ToDate=" + Todate + ",@UserName='" + UserName.Replace("'", "''") + "',@DoctorLicense=" + UnitVisits.Rows[RowIndex]["DoctorLicense"].ToString() + ",@DoctorProfesionCode=" + UnitVisits.Rows[RowIndex]["DoctorProfesionCode"].ToString() +
                                  ",@RecieveDate=" + strRecieveDate + ", @DaysToRecieve=" + DaysToRecieve + ",@UrgenTaarifPref=" + UrgenTaarifPref + ",@UrgenTaarifType=" + UrgenType + ",@MosadSource=" + UnitVisits.Rows[RowIndex]["Mosad"].ToString() + ",@OrderRowID=" + OrderRowID; 
               
            
            if (SQLComm.Length>0)
                 objConnect.NonQuery(SQLComm);


        }
        public int GetStatusByInnerStatus(byte InnerStatus)
        {
            SQLComm = "exec spGetStatusByInnerStatus @InnerStatusCode=" + InnerStatus;
            //SQLComm = "select StatusRequirement from Tbl_StatusRequirementInner where InnerStatusCode=" + InnerStatus;
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["StatusRequirement"].ToString());
            else
                return 0;
        }
        public long RequirementCopyExist(long RequirementID, string UpdateUser)
        {
            SQLComm = "exec spRequirementCopyExist @RequirementID=" + RequirementID + ", @UpdateUser='" + UpdateUser.Replace("'","''") + "'";
            //SQLComm = "select StatusRequirement from Tbl_StatusRequirementInner where InnerStatusCode=" + InnerStatus;
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return long.Parse(tblResult.Rows[0]["RequirementID"].ToString());
            else
                return 0;
        }


        
        #region Requirement Steps
        //get list of steps for Requirement 
        public DataSet GetRequirementsSteps(long RequirementID, long RequestID)
        {
            SQLComm = "exec spGetRequirementsSteps @RequirementID=" + RequirementID + ",@RequestID=" + RequestID;
            //SQLComm = "select * from vRequirementSteps where RequirementID=" + RequirementID+" and RequestID="+RequestID ;
            return objConnect.GetProps(SQLComm);

        }
        //get list of steps for all Requirements for request
        public DataSet GetRequirementsStepsForRequest(long RequestID)
        {
            SQLComm = "exec spGetRequirementsStepsForRequest @RequestID=" + RequestID;
            //SQLComm = "select * from vRequirementSteps where RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);

        }
        //delete step in requirement
        public void DeleteRequirementsStep(long StepID)
        {
            SQLComm = "exec spDeleteRequirementsStep @StepID=" + StepID;
            //SQLComm = "delete from RequirementSteps where StepID=" + StepID;
            objConnect.NonQuery(SQLComm);

        }
        //add new  step in requirement
        public void AddRequirementsStep(dsRequirementSteps.RequirementStepsRow tmpRow, long RequestID)
        {
            SQLComm = "exec spAddRequirementsStep @RequestID=" + RequestID + ",@RequirementID=" + tmpRow.RequirementID + ",@UserName='" +
                        tmpRow.UserName.Replace("'", "''") + "',@RecieverNameManual='" + tmpRow.RecieverNameManual.Replace("'", "''") +
                        "',@DeliveryType=" + tmpRow.DeliveryType + ",@Subject=" + tmpRow.Subject + ",@Proccess=" + tmpRow.Proccess + 
                        ",@Comments='" + tmpRow.Comments.Replace("'", "''") + "'";
            
            //SQLComm = "insert into RequirementSteps (RequestID,RequirementID,UserName, RecieverNameManual, DeliveryType, Subject, Proccess, Comments) " +
            //            " values ("+RequestID+"," + tmpRow.RequirementID + ",'" + tmpRow.UserName.Replace("'", "''") + "','" + tmpRow.RecieverNameManual.Replace("'", "''") + "'," + tmpRow.DeliveryType + "," + tmpRow.Subject + "," + tmpRow.Proccess + ",'" + tmpRow.Comments.Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);

        }
        //update   step in requirement
        public void UpdateRequirementsStep(dsRequirementSteps.RequirementStepsRow tmpRow)
        {
            SQLComm = "exec spUpdateRequirementsStep @StepID=" + tmpRow.StepID + ",@RecieverNameManual='" + tmpRow.RecieverNameManual.Replace("'", "''") +
                      "', @DeliveryType=" + tmpRow.DeliveryType + ", @Subject=" + tmpRow.Subject + ", @Proccess=" + tmpRow.Proccess +
                      ", @Comments='" + tmpRow.Comments.Replace("'", "''") + "'";
            
            //SQLComm = "update RequirementSteps set RecieverNameManual='" + tmpRow.RecieverNameManual.Replace("'", "''") + 
            //            "', DeliveryType=" + tmpRow.DeliveryType + ", Subject=" + tmpRow.Subject + ", Proccess=" + tmpRow.Proccess + 
            //            ", Comments='" + tmpRow.Comments.Replace("'", "''") + "' where StepID=" + tmpRow.StepID;
                   
            objConnect.NonQuery(SQLComm);

        }
        #endregion

        public DataSet GetInnerStatusesForRequirement(long RequirementID,string HospitalOrMahoz)
        {
            SQLComm = "exec spGetRequirementInnerStatusesForChange @RequirementID=" + RequirementID+",@MahozOrBeitHolim='"+HospitalOrMahoz+"'";
            return objConnect.GetProps(SQLComm);
        }

       
        public DataSet GetRequirementsSearchDPTTables(int Mosad,int InnerStatus )
        {
            SQLComm = "exec spGetRequirementsSearchDPTTables @Mosad=" + Mosad+", @InnerStatus="+InnerStatus;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "Clinic";
            dsResult.Tables[1].TableName = "DeliveryType";

            return dsResult;
        }
        public void UpdateRejectComment(long RequirementID, string Comment)
        {
            SQLComm = "exec spUpdateRejectCommentForRequirement @RequirementID=" + RequirementID + ",@RequirementRejectComments='" + Comment.Replace("'", "''") + "'";

            //SQLComm = " update Requirements set RequirementRejectComments='" + Comment.Replace("'", "''") + "' where RequirementID=" + RequirementID;
            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetRequirementDefaultValues(int Mosad, int SystemCode)
        {
            SQLComm = "exec spGetRequirementDefaultValues @Mosad=" + Mosad + ",@SystemCode=" + SystemCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementInnerStatAutoChange( string HospitalOrMahoz)
        {
            SQLComm = "exec spGetRequirementInnerStatAutoChange @MahozOrBeitHolim='" + HospitalOrMahoz + "'";
            return objConnect.GetProps(SQLComm);
        }

        public int GetLastDTMNumberForRequest(long RequestID)
        {
            DataTable tblResult;
            SQLComm = "exec spGetLastDTMNumberForRequest @RequestID=" + RequestID ;
            tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if(tblResult.Rows.Count>0)
                return int.Parse(tblResult.Rows[0]["DTMNumber"].ToString());
            return 0;
        }
      
        
        #region Nipuk Merukaz 
        public DataSet GetRequirementsForNipukMerukaz(int UnitCode, int InnerStatus)
        {
            SQLComm = "exec spGetRequirementsForNipukMerukaz @UnitCode=" + UnitCode + ",@InnerStatus=" + InnerStatus;
            //SQLComm = "select * from vRequirements where UnitCode=" + UnitCode +" and InnerStatus=" + InnerStatus;
            return objConnect.GetProps(SQLComm);
        }
        public void BuildRequirementsForNipukMerukazExcel(int UnitCode, int InnerStatus,string UserName)
        {
            SQLComm = "exec spBuildRequirementsForNipukMerukazExcel @UnitCode=" + UnitCode + ",@InnerStatus=" + InnerStatus+",@UserName='"+UserName.Replace("'","''")+"'";

            objConnect.NonQuery(SQLComm);
        }
        public long  CreateRequirementsNipukMerukaz(int MosadCode, string UserName, string RequirementsIncludedXML,string RequirementsExcludedXML,int UnitCode,int DeliveryType)
        {
            SQLComm = "exec spCreateRequrementMerukazOrder @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") +
                        "',@RequirementsExcludedXML =N'" + RequirementsExcludedXML.Replace("'", "''") +
                        "',@UnitCode=" + UnitCode + ",@DeliveryType=" + DeliveryType;
            DataTable tblResult= objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return long.Parse(tblResult.Rows[0]["NewRequirementMerukazID"].ToString());
            else
                return 0;
        }
        public DataSet GetRequirementsFromNipukMerukaz(long RequirementMerukazID)
        {
            SQLComm = "exec spGetRequirementsFromNipukMerukaz @RequirementMerukazID=" + RequirementMerukazID;
            //SQLComm = "select * from vRequirementsMerukaz where RequirementMerukazID=" + RequirementMerukazID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetUnitsNipukMerukaz(int MosadCode)
        {
            SQLComm = "exec spGetUnitsNipukMerukaz @Mosad=" + MosadCode;
            //SQLComm = "select distinct UnitCode,UnitDesc from vRequirementsMerukaz where Mosad ="+MosadCode+" order by UnitDesc";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetNipukMerukazOrdersForUnit(int UnitCode)
        {
            SQLComm = "exec spGetNipukMerukazOrdersForUnit @UnitCode=" + UnitCode;
            //SQLComm = "select distinct RequirementMerukazID,RequirementMerukazNumberPerMosad from vRequirementsMerukaz where UnitCode =" + UnitCode + " order by RequirementMerukazNumberPerMosad desc";
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Reminders for requirements
        public DataSet GetRemindersForRequestandUnit(long RequestID,int UnitCode)
        {
            SQLComm = "exec spGetRemindersForRequestandUnit @UnitCode=" + UnitCode + ",@RequestID=" + RequestID;
            //SQLComm = "select * from vRequirementsReminders where UnitCode=" + UnitCode + " and RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsForReminder(long RequestID, int UnitCode)
        {
            SQLComm = "exec spGetRequirementsForReminder @UnitCode=" + UnitCode + ",@RequestID=" + RequestID;
            //SQLComm = "select * from vRequirementsForReminders where UnitCode=" + UnitCode + " and RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDeliveryTypesForReminder()
        {
            SQLComm = "exec spGetDeliveryTypesForReminder";
            //SQLComm = "select DeliveryType, DeliveryDesc,0 as isChoice from dbo.vTbl_SugDeliveriesForActivities where ActivityCode=4 order by DeliveryType ";
            return objConnect.GetProps(SQLComm);
        }
        public int CreateReminders(string UserName, string RequirementsIncludedXML)
        {
            SQLComm = "exec spCreateRequrementReminders @UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") + "'";
                       
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["ReminderPackCode"].ToString());
            else
                return 0;
        }
        public DataSet GetRequirementsFromRequirementReminders(int ReminderPackNumber)
        {
            SQLComm = "exec spGetRequirementsFromRequirementReminders @ReminderPackNumber=" + ReminderPackNumber;
            //SQLComm = "select * from vLetter_RequirementReminders where ReminderPackNumber=" + ReminderPackNumber;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsRemindersDPTTables(int Mosad,byte isForMerukazOrder)
        {
            SQLComm = "exec spGetRequirementsRemindersDPTTables @Mosad=" + Mosad + ",@isForMerukazOrder=" + isForMerukazOrder;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "Clinic";
            dsResult.Tables[1].TableName = "DeliveryType";

            return dsResult;
        }
        public DataSet GetRequirementsForReminderMerukaz(int UnitCode,bool isForMerukazOrders)
        {
            SQLComm = "exec spGetRequirementsForReminderMerukaz @UnitCode=" + UnitCode;
            //SQLComm = "select * from vRequirements where UnitCode=" + UnitCode + " and InnerStatus=91";
            //if (isForMerukazOrders)
            //    SQLComm += " and RequirementMerukazID >0 ";
            return objConnect.GetProps(SQLComm);
        }
        public long CreateRequirementsReminderMerukaz(int MosadCode, string UserName, string RequirementsIncludedXML, int UnitCode, int DeliveryType,string Comments)
        {
            SQLComm = "exec spCreateRequrementMerukazReminder @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") +
                        "',@UnitCode=" + UnitCode + ",@DeliveryType=" + DeliveryType + ",@Comment='" + Comments.Replace("'","''") + "'";
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return long.Parse(tblResult.Rows[0]["NewRequirementMerukazID"].ToString());
            else
                return 0;
        }
        public DataSet GetRequirementsFromRequirementReminderMerukaz(int ReminderID)
        {
            SQLComm = "exec spGetRequirementsFromRequirementReminderMerukaz @ReminderID=" + ReminderID;
            //SQLComm = "select * from vLetter_RequirementRemindersMerukaz where ReminderID=" + ReminderID;
            return objConnect.GetProps(SQLComm);
        }
         public DataSet GetRequirementsForOrder(long RequestID)
        {
            SQLComm = "exec spGetRequirementsForOrder @RequirementID=" + RequestID;
            //SQLComm = "select * from vLetter_RequirementOrders where RequirementID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }

         public DataSet GetRequestersForPaymentReminder(int MosadCode,byte isDTMs,int RequesterGroup)
         {
             SQLComm = "exec spGetRequestersForPaymentReminder  @Mosad=" + MosadCode+",@isDTMs="+isDTMs+",@RequesterGroup="+RequesterGroup;
             return objConnect.GetProps(SQLComm);

         }
         public DataSet GetPacientsForPrivetRequesterPaymentReminder(int MosadCode,int RequesterRowID)
          {
             SQLComm = "exec spGetPacientsForPrivetRequesterPaymentReminder  @Mosad=" + MosadCode + ",@RequesterRowID=" + RequesterRowID;
             return objConnect.GetProps(SQLComm);

         }
         public DataSet GetRequesterREquirementsForPaymentReminder(int RequesterRowID, int MosadCode, long TZNumber, byte isDTMs, int PayRequesterID, int RequesterGroup)
         {

             SQLComm = "exec spGetRequesterREquirementsForPaymentReminder @RequesterRowID=" + RequesterRowID + ", @Mosad=" + MosadCode + ",@TZNumber=" + TZNumber + ",@isDTMs=" + isDTMs + ",@PayRequesterID=" + PayRequesterID + ",@RequesterGroup=" + RequesterGroup;
             return objConnect.GetProps(SQLComm);

         }
         public DataSet GetPayRequestersForMainRequesterPaymentReminder(int MosadCode, int RequesterRowID)
         {
             SQLComm = "exec spGetPayRequestersForMainRequesterPaymentReminder  @Mosad=" + MosadCode + ",@RequesterRowID=" + RequesterRowID;
             return objConnect.GetProps(SQLComm);

         }
        #endregion


        #region PaymentRequirements

        public DataSet GetRequirementsForPaymentSingle(long RequestID,int Mosad,string UserName)
        {
            SQLComm = "exec spGetRequirementsForSinglePayment @RequestID=" + RequestID + ",@Mosad=" + Mosad + ",@UserCode='" + UserName.Replace("'","''") + "'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsForPaymentSingleHosp(long RequestID, int Mosad, string UserName)
        {
            SQLComm = "exec spGetRequirementsForSinglePaymentHosp @RequestID=" + RequestID + ",@Mosad=" + Mosad + ",@UserCode='" + UserName.Replace("'", "''") + "'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsForDTMPaymentHosp(long RequestID, int Mosad, string UserName)
        {
            SQLComm = "exec spGetRequirementsForDTMPaymentHosp @RequestID=" + RequestID + ",@Mosad=" + Mosad + ",@UserCode='" + UserName.Replace("'", "''") + "'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsForPaymentRequester(int RequesterRowID, int Mosad)
        {
            SQLComm = "exec spGetRequirementsForRequester @RequesterRowID=" + RequesterRowID + ",@Mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public void AddPayment(dsRequirementsPayments.RequirementsPaymentsRow tmpRow, bool isFinish,int NewInnerStatus)
        {
            switch (tmpRow.PaymentType)
            {
                case 1: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType,CheckDate) " +
                                  " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 2: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, BankNumber, BranchNumber, AccountNumber, CheckNumber, CheckDate, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.BankNumber + "," + tmpRow.BranchNumber + "," + tmpRow.AccountNumber + "," + tmpRow.CheckNumber + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 3: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, CardType, CardNumber, CardValidTo, CardHolderTZ, CardHolderName, Sum, CreateUser,  PaymentStepType,ClinicBill,CheckDate) " +
                    " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.CardType + "," + tmpRow.CardNumber + ",'" + tmpRow.CardValidTo.Replace("'", "''") + "'," + tmpRow.CardHolderTZ + ",'" + tmpRow.CardHolderName.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "','" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 4: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill,CheckDate) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "','" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 5: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, PostBank,  Sum, CreateUser,  PaymentStepType,ClinicBill,CheckDate) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.PostBank.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "','" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 6: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType,CheckDate) " +
                                " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 7: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill,CheckDate) " +
                   " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "','" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 10: break;
                default: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType,CheckDate) " +
                                  " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "')";
                    break;
            }

            if (SQLComm.Length > 0)
            {
                if (isFinish)
                    SQLComm += " ; exec spChangeRequirementStatus @RequirementID=" + tmpRow.RequirementID + ", @InnerStatus=" + NewInnerStatus + ", @UpdateUser='" + tmpRow.CreateUser.Replace("'", "''") + "'";
                objConnect.NonQuery(SQLComm);
            }
               
        }
        public DataSet GetPaymentsForRequirement(long RequirementID)
        {
            SQLComm += "exec spGetPaymentsForRequirement @RequirementID=" + RequirementID;
            //SQLComm += "select * from vRequirementsPayments where RequirementID=" + RequirementID;
            return objConnect.GetProps(SQLComm);
        }
        //get list of Requirement for discount managemnent
        public DataSet GetRequirementsListForDiscount(long RequestID, int isChangeCheckedRequirements)
        {
            SQLComm = "exec spGetRequirementsForDiscountManage @RequestID=" + RequestID + ",@isChangeCheckedRequirements=" + isChangeCheckedRequirements;
            return objConnect.GetProps(SQLComm);

        }
        //set Requirement for discount payment
        public void SetRequirementDiscountPayment(long RequirementID,int isChecked)
        {
            SQLComm = "exec spSetRequirementDiscountPayment @IsCheckedForPayment=" + isChecked + ",@RequirementID=" + RequirementID;
            //SQLComm = "update Requirements set dbo.Requirements.isCheckedForPayment=" + isChecked + " where RequirementID =" + RequirementID;
            objConnect.NonQuery(SQLComm);

        }
        //update Requirement for discount payment
        public void UpdateRequirementsTaarifForRequest(long RequestID)
        {
            SQLComm = "exec spUpdateRequirementsTaarifForRequest @RequestID =" + RequestID;
            objConnect.NonQuery(SQLComm);

        }

        public void AddPaymentbyRequestLevel(dsRequirementsPayments.RequirementsPaymentsRow tmpRow)
        {
            switch (tmpRow.PaymentType)
            {
                case 1: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) " +
                                  " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ")";
                    break;
                case 2: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, BankNumber, BranchNumber, AccountNumber, CheckNumber, CheckDate, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.BankNumber + "," + tmpRow.BranchNumber + "," + tmpRow.AccountNumber + "," + tmpRow.CheckNumber + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 3: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, CardType, CardNumber, CardValidTo, CardHolderTZ, CardHolderName, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                    " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.CardType + "," + tmpRow.CardNumber + ",'" + tmpRow.CardValidTo.Replace("'", "''") + "','" + tmpRow.CardHolderName + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 4: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 5: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, PostBank,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.PostBank.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 10: break;
                default: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) " +
                                  " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ")"; 
                        break;
            }

            if (SQLComm.Length > 0) objConnect.NonQuery(SQLComm);
        }

        public DataSet GetRequirementsListForPaymentByRequestID(long RequestID)
        {
            SQLComm = "exec spGetRequirementsListForPaymentByRequestID @RequestID=" + RequestID;
            return objConnect.GetProps(SQLComm);
        }

        public void CreatePaymentForRequest(int MosadCode, string UserName, string RequirementIncludedXML, long RequestID)
        {
            SQLComm = "exec spCreatePaymentForRequest @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequrementIncludedXML =N'" + RequirementIncludedXML.Replace("'", "''") + "',@RequestID=" + RequestID;
            objConnect.NonQuery(SQLComm);

        }

        public DataSet GetRequirementsForPaymentReminder(int PayReminderMerukazID,int Mosad)
        {
            SQLComm = "exec spGetRequirementsForPaymentReminder @PayReminderMerukazID=" + PayReminderMerukazID+",@Mosad="+Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public void UpdatePaymentKabala(int PaymentRowID, string ClinicBill,string UserName)
        {
            SQLComm = "exec spUpdatePaymentKabala @PaymentRowID=" + PaymentRowID + ",@ClinicBill='" + ClinicBill.Replace("'","''") + "', @UserName='"+UserName.Replace("'","''")+"'";
            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetRequirementsForPaymentReminderHosp(int PayReminderMerukazID, int Mosad)
        {
            SQLComm = "exec spGetRequirementsForPayReminderHosp @PayReminderMerukazID=" + PayReminderMerukazID + ",@Mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetRequirementsWaitgForFiles(long RequestID)
        {
            SQLComm = "exec spGetRequirementsWaitingForFiles @RequestID=" + RequestID ;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsForPaymentID( int Mosad, long PaymentID)
        {
            SQLComm = "exec spGetRequirementsForPaymentID @Mosad=" + Mosad + ",@PaymentID=" + PaymentID;
            return objConnect.GetProps(SQLComm);
        }

        public void UpdateClinicBillInDTMPayments(int DTMNumber, string ClinicBill, string UserName)
        {
            SqlCommand cmd = new SqlCommand("spUpdateClinicBillInDTMPayments", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("DTMNumber", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DTMNumber;
            cmd.Parameters.Add("NewClinicBill", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ClinicBill;
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;

            objConnect.ExecuteNonQuery(cmd);
        }
        
        #endregion

        #region DTM Managment
        //get list of Requirement by DTM
        public DataSet GetRequirementsListForDTM(long DTMCode)
        {
            SQLComm = "exec spGetRequirementsListForDTM @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsListLogForDTM(long DTMCode)
        {
            SQLComm = "exec spGetRequirementsListLogForDTM @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsListForDTMHosp(long DTMCode)
        {
            SQLComm = "exec spGetRequirementsListForDTMHosp @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDTMForRequester(int RequesterRowID, int Status, string SearchValue, int SearchType, int MosadCode, int DateType, DateTime FromDate, DateTime ToDate, int SumType, decimal SumFrom, decimal SumTo, int PaymentSug, int RequesterGroup,int ReportType)
        {
            if(ReportType!=2)
                //SQLComm = "select * from vDTM4RequirementsMerukaz where Mosad=" + MosadCode;
                SQLComm = "select * from vDTM4RequirementsMerukazShort where Mosad=" + MosadCode;
            else
                SQLComm = "select * from vDTM4RequirementsMerukazPirut where Mosad=" + MosadCode;
            if(PaymentSug>0)
               SQLComm+= " and DTMType=" + PaymentSug;  //DTMNumberMosad
            if (SearchValue.Trim().Length > 0)
            {
                switch (SearchType)
                {
                    case 1: SQLComm += " and DTMCode=" + SearchValue.Replace("'", "''") ;
                        break;
                    case 2: SQLComm += " and ClinicBill='" + SearchValue.Replace("'", "''") + "'";
                        break;
                    case 3: SQLComm += " and ( DTMCode in (select A.DTMNumber from Requirements A inner join Requests on Requests.RequestID=A.RequestID where Requests.RequesterSimuhin='"+SearchValue.Replace("'","''")+"') "+
                                       " or  DTMCode in (select B.DTMCode from [dbo].[DTM4RequirementsCancelLog] B inner join Requirements A on B.RequrementID=A.RequirementID  inner join Requests on Requests.RequestID=A.RequestID where Requests.RequesterSimuhin='"+SearchValue.Replace("'","''")+"' ) )"  ;   //  asmachta
                        break;
                    case 4: SQLComm += " and ( DTMCode in (select A.DTMNumber from Requirements A inner join Requests on Requests.RequestID=A.RequestID where Requests.TZnumber="+SearchValue.Replace("'","''")+
                                         ") or DTMCode in (select B.DTMCode from [dbo].[DTM4RequirementsCancelLog] B inner join Requirements A on B.RequrementID=A.RequirementID  inner join Requests on Requests.RequestID=A.RequestID where Requests.TZnumber="+SearchValue.Replace("'","''")+"))";   // by TZ
                        break;
                    default: break;
                }


            }
            if (DateType > 0)
            {
                switch (DateType)
                {
                    case 1: SQLComm += " and cast(DTMDevelopeDate as date) between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + ToDate.ToString("MM/dd/yyyy") + "'";   //dtmDate
                        break;
                    case 2: SQLComm += " and  DTMCode in (select A.DTMNumber from Requirements A inner join RequirementsPayments B on B.RequirementID=A.RequirementID where PaymentStepType in (1,2,3) and cast(B.CreateDate as Date) between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + ToDate.ToString("MM/dd/yyyy") + "' )";  // paymentdate
                        break;
                    case 3: SQLComm += " and  DTMCode in (select A.DTMCode from DTM4RequirementsCancelLog A where  cast(A.CancelDate as Date) between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + ToDate.ToString("MM/dd/yyyy") + "' )";   //  cancel date
                        break;
                    default: break;
                }

            }
             if (SumType > 0)
            {
                SQLComm += " and DTMCode in (select DTMNumber from ( select A.DTMNumber, sum(B.SUM) as DTMSum from RequirementsPayments B " +
                                                " inner join Requirements A on A.RequirementID=B.RequirementID " +
                                                 " where A.DTMNumber>0 and PaymentStepType=" + SumType + " group by A.DTMNumber ) Result  where 1=1 ";
                if (SumFrom > 0)
                    SQLComm += " and DTMSum>=" + SumFrom;
                if (SumTo > 0)
                    SQLComm += " and DTMSum<=" + SumTo;
                
                SQLComm +=")";
            }
            if (RequesterRowID>0)
            {
                if (RequesterGroup == 2)  // law offices
                    SQLComm += " and (RequesterRowID=" + RequesterRowID + " or PayRequesterRowID=" + RequesterRowID+")";
                else 
                    if (RequesterGroup == 5  )
                        SQLComm += " and PayRequesterRowID=" + RequesterRowID; //  law court
                else
                     SQLComm += " and RequesterRowID=" + RequesterRowID ;
                
            }
            if (RequesterGroup > 0)
            {
                if(RequesterGroup==2 )  // law offices
                   SQLComm += " and RequesterGroup in (2,5)";    // includes law courts group 
                else if (RequesterGroup == 5  )
                    SQLComm += " and RequesterGroup=5  and RequesterRowID=PayRequesterRowID";
                else
                    SQLComm += " and RequesterGroup=" + RequesterGroup;

            }
            if (Status > 0)
            { 
                if(  Status!=99)
                     SQLComm += " and DTMStatus=" + Status;
                else
                    SQLComm += " and DTMStatus not in  (3,5)";
            }
            return objConnect.GetProps(SQLComm);
        }
       
        //public void CreatePaymentForDTMMerukaz(int MosadCode, string UserName, string DTMIncludedXML,long DTMIDForPayment)
        //{
        //    SQLComm = "exec spCreateDTMPayment @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
        //                "',@DTMIncludedXML =N'" + DTMIncludedXML.Replace("'", "''") + "',@DTMIDForPayment=" + DTMIDForPayment;
        //    objConnect.NonQuery(SQLComm);
           
        //}

        public DataSet GetDTMForRequesterForExcel(int RequesterRowID, int Status, string SearchValue, int SearchType, int MosadCode, int DateType, DateTime FromDate, DateTime ToDate, int SumType, decimal SumFrom, decimal SumTo, int PaymentSug, int RequesterGroup, int ReportType,string UserName)
        {

              SQLComm = " delete from ExcelReportsTempTable where userName='" + UserName.Replace("'", "''") + "' ; ";

                    // insert 
                  
            if (ReportType == 1)
                SQLComm += " insert into dbo.ExcelReportsTempTable (UserName, RowID, " +
                    " Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9, Field10, Field11, Field12, Field13," +
                    " Field14, Field15, Field16, Field17, Field18, Field19, Field20, Field21,Field22) " +
                    " select '" + UserName.Replace("'", "''") + "',row_number() OVER(ORDER BY DTMNumberMosad) , " +
                    "DTMNumberMosad,PaymentSug,GroupDesc,RequesterName,ContactPersonName," +
                    "RequesterSimuhin,RequesterAddress,RequesterPhone,RequesterFax,convert(varchar(12),DTMDevelopeDate,103)," +
                    "cast(RequestedFilesQty as int),cast(TotalSumToPay as decimal(12,2)),cast(TotalSumPayed as decimal(12,2)),cast(TotalSumDebt as decimal(12,2)),DTMStatusDesc," +
                    "TZNumber,FullName,CancelReasonDesc,convert(varchar(12),CancelDate,103),CancelComments, UserFullName,GeneralComment" +
                    " from vDTM4RequirementsMerukaz where Mosad=" + MosadCode;
            else if  (ReportType == 2)
                SQLComm += " insert into dbo.ExcelReportsTempTable (UserName, RowID, " +
                    " Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9, Field10, Field11, Field12, Field13," +
                    " Field14, Field15, Field16, Field17, Field18, Field19, Field20, Field21, Field22, Field23, Field24, Field25, Field26) " +
                    " select '" + UserName.Replace("'", "''") + "',row_number() OVER(ORDER BY DTMNumberMosad) , " +
                     "DTMNumberMosad,PaymentSug,GroupDesc,RequesterName,ContactPersonName," +
                    "RequesterSimuhin,RequesterAddress,RequesterPhone,RequesterFax,convert(varchar(12),DTMDevelopeDate,103)," +
                    "cast(RequestedFilesQty as int),cast(TotalSumToPay as decimal(12,2)),cast(TotalSumPayed as decimal(12,2)),cast(TotalSumDebt as decimal(12,2)),DTMStatusDesc," +
                    "TZNumber,FullName,MosadName,FullRequirementNumber,convert(varchar(12),RequirementDate,103)," +
                    "UnitDesc,cast(RemainToPay as decimal(12,2)), CancelReasonDesc, convert(varchar(12),CancelDate,103), CancelComments, UserFullName" +
                    " from vDTM4RequirementsMerukazPirut where Mosad=" + MosadCode;
            else
                SQLComm += " insert into dbo.ExcelReportsTempTable (UserName, RowID, " +
                  " Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8,Field9) " +
                  " select '" + UserName.Replace("'", "''") + "',row_number() OVER(ORDER BY DTMNumberMosad) , " +
                  "DTMNumberMosad,PaymentSug,RequesterName,convert(varchar(12),DTMDevelopeDate,103)," +
                  "cast(TotalSumToPay as decimal(12,2)),cast(TotalSumPayed as decimal(12,2)),cast(TotalSumDebt as decimal(12,2)),DTMStatusDesc,GeneralComment " +
                  //" from vDTM4RequirementsMerukazPirut where Mosad=" + MosadCode;
                     " from vDTM4RequirementsMerukazShort where Mosad=" + MosadCode;

            if (PaymentSug > 0)
                SQLComm += " and DTMType=" + PaymentSug;  //DTMNumberMosad
            if (SearchValue.Trim().Length > 0)
            {
                switch (SearchType)
                {
                    case 1: SQLComm += " and DTMCode=" + SearchValue.Replace("'", "''");
                        break;
                    case 2: SQLComm += " and ClinicBill='" + SearchValue.Replace("'", "''") + "'";
                        break;
                    case 3: SQLComm += " and ( DTMCode in (select A.DTMNumber from Requirements A inner join Requests on Requests.RequestID=A.RequestID where Requests.RequesterSimuhin='" + SearchValue.Replace("'", "''") + "') " +
                                       " or  DTMCode in (select B.DTMCode from [dbo].[DTM4RequirementsCancelLog] B inner join Requirements A on B.RequrementID=A.RequirementID  inner join Requests on Requests.RequestID=A.RequestID where Requests.RequesterSimuhin='" + SearchValue.Replace("'", "''") + "' ) )";   //  asmachta
                        break;
                    case 4: SQLComm += " and ( DTMCode in (select A.DTMNumber from Requirements A inner join Requests on Requests.RequestID=A.RequestID where Requests.TZnumber=" + SearchValue.Replace("'", "''") +
                                         ") or DTMCode in (select B.DTMCode from [dbo].[DTM4RequirementsCancelLog] B inner join Requirements A on B.RequrementID=A.RequirementID  inner join Requests on Requests.RequestID=A.RequestID where Requests.TZnumber=" + SearchValue.Replace("'", "''") + "))";   // by TZ

                    //case 3: SQLComm += " and DTMCode in (select A.DTMNumber from Requirements A inner join Requests on Requests.RequestID=A.RequestID where Requests.RequesterSimuhin='" + SearchValue.Replace("'", "''") + "')";   //  asmachta
                    //    break;
                    //case 4: SQLComm += " and DTMCode in (select A.DTMNumber from Requirements A inner join Requests on Requests.RequestID=A.RequestID where Requests.TZnumber=" + SearchValue.Replace("'", "''") + ")";   // by TZ
                        break;
                    default: break;
                }
            }
            if (DateType > 0)
            {
                switch (DateType)
                {
                    case 1: SQLComm += " and cast(DTMDevelopeDate as date) between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + ToDate.ToString("MM/dd/yyyy") + "'";   //dtmDate
                        break;
                    case 2: SQLComm += " and  DTMCode in (select A.DTMNumber from Requirements A inner join RequirementsPayments B on B.RequirementID=A.RequirementID where PaymentStepType in (1,2,3) and cast(B.CreateDate as Date) between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + ToDate.ToString("MM/dd/yyyy") + "' )";  // paymentdate
                        break;
                    case 3: SQLComm += " and  DTMCode in (select A.DTMCode from DTM4RequirementsCancelLog A where  cast(A.CancelDate as Date) between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + ToDate.ToString("MM/dd/yyyy") + "' )";   //  cancel date
                        break;
                    default: break;
                }

            }
            if (SumType > 0)
            {
                SQLComm += " and DTMCode in (select DTMNumber from ( select A.DTMNumber, sum(B.SUM) as DTMSum from RequirementsPayments B " +
                                                " inner join Requirements A on A.RequirementID=B.RequirementID " +
                                                 " where A.DTMNumber>0 and PaymentStepType=" + SumType + " group by A.DTMNumber ) Result  where 1=1 ";
                if (SumFrom > 0)
                    SQLComm += " and DTMSum>=" + SumFrom;
                if (SumTo > 0)
                    SQLComm += " and DTMSum<=" + SumTo;

                SQLComm += ")";
            }
            if (RequesterRowID > 0)
            {
                if (RequesterGroup == 2)  // law offices
                    SQLComm += " and (RequesterRowID=" + RequesterRowID + " or PayRequesterRowID=" + RequesterRowID + ")";
                else
                    if (RequesterGroup == 5)
                        SQLComm += " and PayRequesterRowID=" + RequesterRowID; //  law court
                    else
                        SQLComm += " and RequesterRowID=" + RequesterRowID;

            }
            if (RequesterGroup > 0)
            {
                if (RequesterGroup == 2)  // law offices
                    SQLComm += " and RequesterGroup in (2,5)";    // includes law courts group 
                else if (RequesterGroup == 5)
                    SQLComm += " and RequesterGroup=5  and RequesterRowID=PayRequesterRowID";
                else
                    SQLComm += " and RequesterGroup=" + RequesterGroup;

            }
            if (Status > 0)
            {
                if (Status != 99)
                    SQLComm += " and DTMStatus=" + Status;
                else
                    SQLComm += " and DTMStatus not in  (3,5)";
            }
            return objConnect.GetProps(SQLComm);
        }
        public void CreatePaymentForDTMMerukaz(int MosadCode, string UserName, long CurrentDTM, long DTMIDForPayment)
        {
            SQLComm = "exec spCreateDTMPayment @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@CurrentDTMID =" + CurrentDTM + ",@DTMIDForPayment=" + DTMIDForPayment;
            objConnect.NonQuery(SQLComm);

        }
        public DataSet GetRequesterREquirementsForNewDTM(int RequesterRowID, int MosadCode,int InnerStatus)
        {

            SQLComm = "exec spGetRequesterREquirementsForNewDTM @RequesterRowID=" + RequesterRowID + ", @Mosad=" + MosadCode + ",@InnerStatus=" + InnerStatus;
           return objConnect.GetProps(SQLComm);

        }

        public DataSet GetRequestersForNewDTM(int MosadCode)
        {

            SQLComm = "exec spGetRequestersForNewDTM  @Mosad=" + MosadCode;
           return objConnect.GetProps(SQLComm);

        }
        public int CreateDTM(int MosadCode, string UserName, string RequirementsIncludedXML, int RequesterRowID,int PaymentType)
        {
            SQLComm = "exec spCreateDTM @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") +
                        "',@RequesterRowID=" + RequesterRowID+",@PaymentType="+PaymentType;
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["NewDTMID"].ToString());
            else
                return 0;
        }
        public DataSet GetDTMStatusesByRequester(int MosadCode, int RequesterRowID)
        {
            SQLComm = " select -1 as DTMStatus,'כל הסטטוסים לתשלום' as DTMStatusDesc  union all select distinct DTMStatus, DTMStatusDesc from  dbo.vDTM4RequirementsMerukazShort where Mosad=" + MosadCode;
            if (RequesterRowID > 0)
                SQLComm += " and 	RequesterRowID=" + RequesterRowID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDTMRequesterByStatuses(int MosadCode, int StatusCode)
        {
            //SQLComm = " select distinct RequesterRowID,RequesterName from  dbo.vDTM4RequirementsMerukaz where Mosad=" + MosadCode;
            SQLComm = " select distinct RequesterRowID,RequesterName from  dbo.vDTM4RequirementsMerukazShort where Mosad=" + MosadCode;
            if (StatusCode>0)
                SQLComm += " and 	DTMStatus=" + StatusCode;
            else if (StatusCode<0)
                SQLComm += " and 	DTMStatus not in (3,5)";  // payed or canceled statuses
            SQLComm += " order by RequesterName";
            return objConnect.GetProps(SQLComm);
        }

        //get dropdown list tables
        public DataSet GetDTMGeneralDPTTables()
        {
            SQLComm = "exec spGetDTMGeneralDPTTables ";
            DataSet dsResult = objConnect.GetProps(SQLComm);
           
            dsResult.Tables[0].TableName = "StepTypes";
            dsResult.Tables[1].TableName = "PaymentType";
            dsResult.Tables[2].TableName = "CardTypes";
            dsResult.Tables[3].TableName = "Urgency";


            return dsResult;
        }

        public void AddDTMPayment(dsDTMPayments.DTMPaymentsRow tmpRow)
        {
            switch (tmpRow.PaymentType)
            {
                case 1: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) " +
                                  " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ")";
                    break;
                case 2: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, BankNumber, BranchNumber, AccountNumber, CheckNumber, CheckDate, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + "," + tmpRow.BankNumber + "," + tmpRow.BranchNumber + "," + tmpRow.AccountNumber + "," + tmpRow.CheckNumber + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 3: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, CardType, CardNumber, CardValidTo, CardHolderTZ, CardHolderName, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                    " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + "," + tmpRow.CardType + "," + tmpRow.CardNumber + ",'" + tmpRow.CardValidTo.Replace("'", "''") + "','" + tmpRow.CardHolderName + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 4: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 5: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, PostBank,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + ",'" + tmpRow.PostBank.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 6: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) " +
                                  " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ")";
                    break;
                case 7: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 10: break;
                default: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) " +
                                  " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ")";
                    break;
               
            }

            if (SQLComm.Length > 0) objConnect.NonQuery(SQLComm);
        }

        public void CreatePaymentForSingleDTM(int MosadCode, string UserName, string RequirementIncludedXML, long DTMIDForPayment)
        {
            SQLComm = "exec spCreateDTMPaymentForSingleDTM @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequrementIncludedXML =N'" + RequirementIncludedXML.Replace("'", "''") + "',@CurrentDTMID=" + DTMIDForPayment;
            objConnect.NonQuery(SQLComm);

        }
        public DataSet GetPaymentTypesForLetterByDTM(long DTMCode)
        {
            SQLComm = "exec spGetPaymentTypesForLetterByDTM @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public int CreatePayReminderMerukaz(int MosadCode, string UserName, string RequirementsIncludedXML)
        {
            SQLComm = "exec spCreatePayReminderMerukaz @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") +
                        "'";
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["NewID"].ToString());
            else
                return 0;
        }

        public void ChangeDTMStatus(int DTmCode, int Status, string UserName)
        {
            SQLComm = "exec spChangeDTmStatus @DTMCode=" + DTmCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@DTMStatus =" + Status;
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetRequirementsForPayReminderMerukaz(long PayReminderID)
        {
            SQLComm = "select RequirementID from Requirements where PayReminderMerukazID=" + PayReminderID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetInnerStatusesByRequesterForNewDTM(int MosadCode, int RequesterID)
        {

            SQLComm = "exec spGetInnerStatusesByRequesterForNewDTM  @Mosad=" + MosadCode+",@RequesterRowID="+RequesterID;
            return objConnect.GetProps(SQLComm);

        }
        public void ChangeStatusRequirementsForDTM(int MosadCode, string UserName, string RequirementsIncludedXML, int RequesterRowID,int NewInnerStatus)
        {
            SQLComm = "exec spChangeStatusRequirementsForDTM @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") +
                        "',@RequesterRowID=" + RequesterRowID+",@NewInnerStatus="+NewInnerStatus;
            objConnect.NonQuery(SQLComm);
           
        }
        public DataSet GetRequestersForDTMPayments(int MosadCode)
        {

            SQLComm = "exec spGetRequestersForPayedDataForDTM  @Mosad=" + MosadCode;
            return objConnect.GetProps(SQLComm);

        }

        public DataSet GetRequesterPaymentsForDTM(int RequesterRowID, int MosadCode, string ClinicBill)
        {

            SQLComm = "exec spGetPayedDataForDTM @RequesterRowID=" + RequesterRowID + ", @Mosad=" + MosadCode + ",@ClinicBill='" + ClinicBill.Replace("'", "''") + "'";
            return objConnect.GetProps(SQLComm);

        }
        //get specific dtm dpt tables 
        public DataSet GetDTMSearchDPTTables(int Mosad, int RequesterGroup)
        {
            SQLComm = "exec spGetDTMSearchDPTTables @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            dsResult.Tables[1].TableName = "Requester";
            dsResult.Tables[2].TableName = "DTmStatus";
            dsResult.Tables[3].TableName = "SumType";

            return dsResult;
        }
        public DataSet GetDTMPayments(int DTMCode)
        {

            SQLComm = "exec spGetDTmPayments @DTMCode=" + DTMCode ;
            return objConnect.GetProps(SQLComm);

        }
        public DataSet GetCreatorsDTMForRequester(int RequesterRowID, int MosadCode, int InnerStatus)
        {

            SQLComm = "exec spGetCreatorsDTMForRequester @RequesterRowID=" + RequesterRowID + ", @Mosad=" + MosadCode + ",@InnerStatus=" + InnerStatus;
            return objConnect.GetProps(SQLComm);

        }
        public DataSet GetGetRequestersDebtReport(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow)
        {
            SqlCommand cmd = new SqlCommand("spGetRequestersDebtReport", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Mosad;
            cmd.Parameters.Add("@RequesterGroup", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterGroup;
            cmd.Parameters.Add("@RequesterID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Requester;
            cmd.Parameters.Add("@FromDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FromDate;
            cmd.Parameters.Add("@ToDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ToDate;
            return objConnect.Execute(cmd);

        }
        public long GetFirstRequestIDbyDTM(long DTMCode)
        {
            DataTable tblResult;
            SQLComm = "exec spGetFirstRequestIDbyDTM @DTMCode=" + DTMCode;
            tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["RequestID"].ToString());
            return 0;
        }
        
        #endregion

        #region Birth Data Manage

        public DataSet GetBirthData(long RequirementID)
        {
            SQLComm = "exec spGetBirthData @RequirementID=" + RequirementID;
            //SQLComm = "select * from vDemographyBirthData where TZNumber=" + TZNumber;
            return objConnect.GetProps(SQLComm);
        }
        public void CreateRequirementsFromBirthDayLetter(long RequestID, string[] TZNUmbers, string UserName, int UnitCode, long TZMain, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {
            string strRecieveDate;
            if (RecieveDate == DateTime.MinValue)
                strRecieveDate = "NULL";
            else
                strRecieveDate = "'" + RecieveDate.ToString("MM/dd/yyyy") + "'";
            for (int i = 0; i < TZNUmbers.Length; i++)
            {
                SQLComm = "exec spCreateRequirementsFromBirthDayLetter @RequestID=" + RequestID + ",@TZNumber=" + TZNUmbers[i] + ", @UnitCode=" + UnitCode + ",@TZMain=" + TZMain + ",@UserName='" + UserName.Replace("'", "''") + 
                             "',@RecieveDate=" + strRecieveDate+", @DaysToRecieve="+DaysToRecieve+",@UrgenTaarifPref="+UrgenTaarifPref+",@UrgenTaarifType=" + UrgenType; 
                objConnect.NonQuery(SQLComm);
            }


        }
        public void UpdateBirthDateLetter(long RequirementID, string BithDate, string BirthTime, decimal Weight, decimal Height)
        {
            DateTime tmpDate;
            string Time, Date;
            if (BirthTime.Length > 0)
            {
                DateTime.TryParse(BirthTime, out tmpDate);
                if (tmpDate != DateTime.MinValue)
                    Time = "'" + tmpDate.ToString("HH:mm:ss") + "'";
                else
                    Time = "NULL";
            }
            else Time="NULL";

            if (BithDate.Length > 0)
            {
                DateTime.TryParse(BithDate, out tmpDate);
                if (tmpDate != DateTime.MinValue)
                    Date = "'" + tmpDate.ToString("MM/dd/yyyy") + "'";
                else
                    Date = "NULL";
            }
            else Date = "NULL";
            SQLComm = "exec spUpdateBirthDateLetter @RequirementID=" + RequirementID + ",@BirthTime=" + Time + ", @Weight=" + Weight + ",@Height=" + Height + ",@BirthDate=" + Date + " ; ";
            objConnect.NonQuery(SQLComm);
        }
        #endregion

        //get specific request general props 
        public DataSet GetRequirementSearchDPTTables(int Mosad, int RequesterGroup)
        {
            SQLComm = "exec spGetRequirementSearchDPTTables @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "Mosad";
            dsResult.Tables[1].TableName = "RequesterGroup";
            dsResult.Tables[2].TableName = "Requester";
            dsResult.Tables[3].TableName = "Status";
            dsResult.Tables[4].TableName = "StatusInner";
            dsResult.Tables[5].TableName = "Urgency";
            dsResult.Tables[6].TableName = "FileType";
            dsResult.Tables[7].TableName = "SugMirpaaMikumFileGroup";
            dsResult.Tables[8].TableName = "Minhelet";
            dsResult.Tables[9].TableName = "UpdateUserName";
            dsResult.Tables[10].TableName = "SugDeliveryRecieve";


            return dsResult;
        }

        //get list of request by search parameters
        public DataSet GetRequirementList(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow, int GeneralMosad, int IsLogicalMosad)
        {
            string FileTypesWC = "";
            string InnerStatusesWC = "";
            //string[] InnerStatuses = null;            

            if (tmpRow.ViewType == 1)
            {
                SQLComm = "select * from RequirementsForReports where RequirementParentID=0 and ";
                if (IsLogicalMosad==1)
                {
                    SQLComm += " Mosad = " + GeneralMosad;
                    if(tmpRow.Mosad>0)
                        SQLComm += " and RequirementMosad = " + tmpRow.Mosad;
                }
                else
                    SQLComm += " Mosad = " + tmpRow.Mosad;                
                SQLComm += tmpRow.Minhelet > 0 ? " and KodMinhelet=" + tmpRow.Minhelet : "";
            }
            else
            {
                if (tmpRow.ViewType == 2)
                {
                    SQLComm = "select UnitDesc,count(*) as RowQty from RequirementsForReports where ";
                    if (IsLogicalMosad == 1)
                    {
                        SQLComm += " Mosad = " + GeneralMosad;
                        if (tmpRow.Mosad > 0)
                            SQLComm += " and RequirementMosad = " + tmpRow.Mosad;
                    }
                    else
                        SQLComm += " Mosad = " + tmpRow.Mosad;                                        
                    SQLComm += tmpRow.Minhelet > 0 ? " and KodMinhelet=" + tmpRow.Minhelet : "";
                }
                else
                {
                    SQLComm = "select RequesterName,count(*) as RowQty from RequirementsForReports where ";
                    if (IsLogicalMosad == 1)
                    {
                        SQLComm += " Mosad = " + GeneralMosad;
                        if (tmpRow.Mosad > 0)
                            SQLComm += " and RequirementMosad = " + tmpRow.Mosad;
                    }
                    else
                        SQLComm += " Mosad = " + tmpRow.Mosad;
                    SQLComm += tmpRow.Minhelet > 0 ? " and KodMinhelet=" + tmpRow.Minhelet : "";                    
                }
            }

            switch (tmpRow.DateType)
            {
                case 1:
                    SQLComm += " and CreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 2:
                    SQLComm += " and ClientRecievingDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 3:
                    SQLComm += " and StatusDatetime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                  "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                              // " and exists (select RequirementStatusHistory.RequirementID,RequirementStatusHistory.StatusDateTime from " +
                              // //"(select RequirementID, max(StatusDateTime) as StatusDateTime " +
                              // //"from RequirementStatusHistory " +
                             //  //"group by  RequirementID) RequirementStatusHistory" +
                            //   "  RequirementStatusHistory " +
                            //   " where RequirementStatusHistory.RequirementID = RequirementsForReports.RequirementID" +
                            //   " and RequirementStatusHistory.StatusDateTime  between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                           //    "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                    if (tmpRow.StatusInnerCodes != "")    // add inner sttus filter
                        //SQLComm +=" and InnerStatusCode in (" + tmpRow.StatusInnerCodes + ")" ;
                        SQLComm += " and InnerStatus in (" + tmpRow.StatusInnerCodes + ")";

                               // SQLComm +=")"; 				
                    break;
                case 4:
                    SQLComm += " and exists (select 1 from RequirementStatusHistory where RequirementStatusHistory.RequirementID = RequirementsForReports.RequirementID" +
                               " and StatusDateTime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')" +
                               " and InnerStatusCode = 5)";
                    break;
                case 5: if (tmpRow.Mosad == 90000) //  Mahoz Darom private condtion 
                        SQLComm += " and exists (select 1 from RequirementsPayments RP where RP.RequirementID=RequirementsForReports.RequirementID and cast(RP.CreateDate as date) between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and '" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "' ) ";
                        else
                             SQLComm += " and exists (select 1 from RequirementStatusHistory where RequirementStatusHistory.RequirementID = RequirementsForReports.RequirementID" +
                               " and StatusDateTime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')" +
                               " and InnerStatusCode = 7)";
                    break;
                default:
                    break;
            }

            if (tmpRow.FileTypeCodes != "")
            {
                FileTypesWC = " and exists (select 1 from RequirementRequestedFileTypes" +
                              " where RequirementRequestedFileTypes.RequirementID = RequirementsForReports.RequirementID" +
                              " and RequirementRequestedFileTypes.FileType in (" + tmpRow.FileTypeCodes + "))";
                    
                    //" and ltrim(rtrim(FileTypeDesc)) in (" + tmpRow.FileTypeDesc + ")";
            }

            SQLComm += FileTypesWC;

            if (tmpRow.StatusInnerCodes != "" && tmpRow.DateType!=3)   //  not date changing status 
            {
                InnerStatusesWC = " and InnerStatus in (" + tmpRow.StatusInnerCodes + ")"  +
                                  " and StatusDatetime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                  "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                                  ////" and exists(select 1 from RequirementStatusHistory where RequirementStatusHistory.RequirementID = vRequirementsForReport.RequirementID" +
                                  ////" and InnerStatusCode in (" + tmpRow.StatusInnerCodes + "))";
                
                //if(tmpRow.StatusInnerDesc.IndexOf('~') != -1)
                //{
                //    InnerStatuses = tmpRow.StatusInnerDesc.Split('~');
                //    if (InnerStatuses[0] != "")
                //        InnerStatusesWC += " and InnerStatusCode in (" + InnerStatuses[0].ToString() + ")";

                //    if (InnerStatuses[1] != "")
                //        InnerStatusesWC += " and InnerStatusCode not in (" + InnerStatuses[1].ToString() + "))";
                //}
                //else
                //{
                //    InnerStatusesWC += " and InnerStatusCode in (" + tmpRow.StatusInnerDesc + "))";
                //}                
            }            

            SQLComm += InnerStatusesWC;

            if(tmpRow.TZNumber > 0)
                SQLComm += " and TZNumber = " + tmpRow.TZNumber;

            if (tmpRow.FirstName != "")
                SQLComm += " and FirstName Like '%" + tmpRow.FirstName.Replace("'","''") + "%'";

            if (tmpRow.LastName != "")
                SQLComm += " and LastName Like '%" + tmpRow.LastName.Replace("'", "''") + "%'";

            if(tmpRow.FileType > 0)
                SQLComm += " and FileType = " + tmpRow.FileType;

            if (tmpRow.Urgency > -1)
                SQLComm += " and UrgenTaarifType = " + tmpRow.Urgency;
            
            if (tmpRow.RequirementNo != "")
                SQLComm += " and FullRequirementNumber LIKE '%" + tmpRow.RequirementNo.Replace("'", "''") + "%'";

            if (tmpRow.SugMirpaaMikumFileGroup > -1)
                SQLComm += " and SugMirpaaMikumFileGroup = " + tmpRow.SugMirpaaMikumFileGroup;

            if (tmpRow.UpdateUserName !="" && tmpRow.UpdateUserName != "0")
                SQLComm += " and UpdateUserName LIKE '%" + tmpRow.UpdateUserNameDesc.Replace("'", "''") + "%'";

            
            if (tmpRow.RequesterGroup > 0)
                SQLComm += " and RequesterGroup=" + tmpRow.RequesterGroup;
            if (tmpRow.Requester > 0)
                SQLComm += " and RequesterRowID=" + tmpRow.Requester;

            if (tmpRow.Unit > 0)
                SQLComm += " and UnitCode=" + tmpRow.Unit;
        
            if (tmpRow.Urgency > 0)
            {
                switch (tmpRow.Urgency)
                {
                    case 1: SQLComm += " and UrgenTaarifType=0 "; break;
                    case 2: SQLComm += " and UrgenTaarifType=12 "; break;
                    case 3: SQLComm += " and UrgenTaarifType=13 "; break;
                    default: break;
                }
            }
            if (tmpRow.Status > 0)
            {
                SQLComm += " and Status=" + tmpRow.Status;
            }

            if (tmpRow.StatusInner > 0)
            {
                SQLComm += " and StatusInner=" + tmpRow.StatusInner;
            }

            if (tmpRow.SugDeliveryRecieve > 0)
            {
                SQLComm += " and DeliveryTypeReceiveId=" + tmpRow.SugDeliveryRecieve;
            }

            if (tmpRow.ReceiptNo != "")
            {
                SQLComm += " and ReceiptNo LIKE '%" + tmpRow.ReceiptNo.Replace("'", "''") + "%'";
            }

            if (tmpRow.ViewType == 2)
            {
                SQLComm += " group by UnitDesc";
            }
            
            if (tmpRow.ViewType == 3)
            {
                SQLComm += " group by RequesterName";
            }
   
            return objConnect.GetProps(SQLComm);
        }
        public int GetRequirementListExcel(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow, int GeneralMosad, int IsLogicalMosad,string UserName)
        {
            string FileTypesWC = "";
            string InnerStatusesWC = "";
            //string[] InnerStatuses = null;            

            if (tmpRow.ViewType == 1)
            {
               
                SQLComm = " delete from ExcelReportsTempTable where userName='" + UserName.Replace("'", "''") + "' " +
                    // insert 
                    " insert into dbo.ExcelReportsTempTable (UserName, RowID, " +
                    " Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9, Field10, Field11, Field12, Field13," +
                    " Field14, Field15, Field16, Field17, Field18, Field19, Field20, Field21, Field22, Field23, Field24, Field25," +
                    " Field26, Field27, Field28, Field29, Field30, Field31, Field32, Field33, Field34, Field35, Field36, Field37," +
                    " Field38, Field39, Field40, Field41,Field42,Field43,Field44,Field45,Field46,Field47,Field48,Field49,Field50,Field51,Field52,Field53,Field54 ) " +
                    " select '" + UserName.Replace("'", "''") + "',row_number() OVER(ORDER BY FullRequestNumber) , " +

                    " RequirementMosadName,ShemMinhelet,UnitDesc,UnitCodeClicks," +
                   " PhoneNo,FaxNo,CommentToUnit,GroupDesc,RequesterName,CommentToRequester," +
                   " RequesterSimuhin,PaymentDesc, " +
                    " convert(varchar(12),ClientRecievingDate,103) ,FullTZNumber,FullPaceintName," +
                    " convert(varchar(12),BirthDate,103),ZakautCode,FileTypeDesc," +
                   "  SugMirpaaMikumFileGroupDesc,RequestStatusDesc ,StatusDesc,InnerStatusDesc," +
                    " convert(varchar(20),StatusDateTime,103),PaymentType," +
                   "  TaarifTypeName, PaymentMonth , DTMNumber,convert(varchar(12),DTMDevelopeDate,103)," +
                    " PatientAddress,DoctorDetails," +
                   "  convert(varchar(12),RequestCreateDate,103),convert(varchar(12),ReceiveDate,103), " +
                   "  convert(varchar(12),CreateDate,103),convert(varchar(12),EventDate,103)," +
                    " convert(varchar(12),RequestSignDate,103)," +
                  "    RequestReasonDesc,DiscountReason,cast(TotalDiscount as decimal(12,2))," +
                    "  cast(TotalPayment as decimal(12,2))," +
                    "  cast(Payed as decimal(12,2)),convert(varchar(12),PaymentDate,103)," +
                    "  cast(RemainToPay as decimal(12,2))," +
                  "  ReceiptNo,convert(varchar(12),DeleteDate,103)," +
                    " DeleteReasonDesc,UpdateUserName,FullRequestNumber," +
                    " RequirementNumber," +
                  " Comments,UnitCode,convert(varchar(12),FileFromDate,103),convert(varchar(12),FileToDate,103),RequirementId,DeliveryTypeReceiveDesc " +
                  " from RequirementsForReports where RequirementParentID=0 and ";


                if (IsLogicalMosad == 1)
                {
                    SQLComm += " Mosad = " + GeneralMosad;
                    if (tmpRow.Mosad > 0)
                        SQLComm += " and RequirementMosad = " + tmpRow.Mosad;
                }
                else
                    SQLComm += " Mosad = " + tmpRow.Mosad;
                SQLComm += tmpRow.Minhelet > 0 ? " and KodMinhelet=" + tmpRow.Minhelet : "";
            }
            else
            {
                if (tmpRow.ViewType == 2)
                {
                    SQLComm = "select UnitDesc,count(*) as RowQty from RequirementsForReports where ";
                    if (IsLogicalMosad == 1)
                    {
                        SQLComm += " Mosad = " + GeneralMosad;
                        if (tmpRow.Mosad > 0)
                            SQLComm += " and RequirementMosad = " + tmpRow.Mosad;
                    }
                    else
                        SQLComm += " Mosad = " + tmpRow.Mosad;
                    SQLComm += tmpRow.Minhelet > 0 ? " and KodMinhelet=" + tmpRow.Minhelet : "";
                }
                else
                {
                    SQLComm = "select RequesterName,count(*) as RowQty from RequirementsForReports where ";
                    if (IsLogicalMosad == 1)
                    {
                        SQLComm += " Mosad = " + GeneralMosad;
                        if (tmpRow.Mosad > 0)
                            SQLComm += " and RequirementMosad = " + tmpRow.Mosad;
                    }
                    else
                        SQLComm += " Mosad = " + tmpRow.Mosad;
                    SQLComm += tmpRow.Minhelet > 0 ? " and KodMinhelet=" + tmpRow.Minhelet : "";
                }
            }

            switch (tmpRow.DateType)
            {
                case 1:
                    SQLComm += " and CreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 2:
                    SQLComm += " and ClientRecievingDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                    break;
                case 3:
                    SQLComm +=" and exists (select RequirementStatusHistory.RequirementID,RequirementStatusHistory.StatusDateTime from " +
                               //"(select RequirementID, max(StatusDateTime) as StatusDateTime " +
                               //"from RequirementStatusHistory " +
                               //"group by  RequirementID) RequirementStatusHistory" +
                               "  RequirementStatusHistory " +
                               " where RequirementStatusHistory.RequirementID = RequirementsForReports.RequirementID" +
                               " and RequirementStatusHistory.StatusDateTime  between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                              if(tmpRow.StatusInnerCodes != "" )    // add inner sttus filter
                                   SQLComm +=" and InnerStatusCode in (" + tmpRow.StatusInnerCodes + ")" ;

                                SQLComm +=")"; 				
                    break;
                case 4:
                    SQLComm += " and exists (select 1 from RequirementStatusHistory where RequirementStatusHistory.RequirementID = RequirementsForReports.RequirementID" +
                               " and StatusDateTime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')" +
                               " and InnerStatusCode = 5)";
                    break;
                case 5: if (tmpRow.Mosad == 90000) //  Mahoz Darom private condtion 
                        SQLComm += " and exists (select 1 from RequirementsPayments RP where RP.RequirementID=RequirementsForReports.RequirementID and cast(RP.CreateDate as date) between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and '" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "' ) ";
                    else
                        SQLComm += " and exists (select 1 from RequirementStatusHistory where RequirementStatusHistory.RequirementID = RequirementsForReports.RequirementID" +
                               " and StatusDateTime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')" +
                               " and InnerStatusCode = 7)";
                    break;
                default:
                    break;
            }

            if (tmpRow.FileTypeCodes != "")
            {
                FileTypesWC = " and exists (select 1 from RequirementRequestedFileTypes" +
                              " where RequirementRequestedFileTypes.RequirementID = RequirementsForReports.RequirementID" +
                              " and RequirementRequestedFileTypes.FileType in (" + tmpRow.FileTypeCodes + "))";

                //" and ltrim(rtrim(FileTypeDesc)) in (" + tmpRow.FileTypeDesc + ")";
            }

            SQLComm += FileTypesWC;

            if (tmpRow.StatusInnerCodes != "" && tmpRow.DateType != 3)   //  not date changing status 
            {
                InnerStatusesWC = " and InnerStatus in (" + tmpRow.StatusInnerCodes + ")" +
                                  " and StatusDatetime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                  "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                                  //" and StatusDatetime between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                  //"' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
                
            }

            SQLComm += InnerStatusesWC;

            if (tmpRow.TZNumber > 0)
                SQLComm += " and TZNumber = " + tmpRow.TZNumber;

            if (tmpRow.FirstName != "")
                SQLComm += " and FirstName Like '%" + tmpRow.FirstName.Replace("'", "''") + "%'";

            if (tmpRow.LastName != "")
                SQLComm += " and LastName Like '%" + tmpRow.LastName.Replace("'", "''") + "%'";

            if (tmpRow.FileType > 0)
                SQLComm += " and FileType = " + tmpRow.FileType;

            if (tmpRow.Urgency > -1)
                SQLComm += " and UrgenTaarifType = " + tmpRow.Urgency;

            if (tmpRow.RequirementNo != "")
                SQLComm += " and FullRequirementNumber LIKE '%" + tmpRow.RequirementNo.Replace("'", "''") + "%'";

            if (tmpRow.SugMirpaaMikumFileGroup > -1)
                SQLComm += " and SugMirpaaMikumFileGroup = " + tmpRow.SugMirpaaMikumFileGroup;

            if (tmpRow.UpdateUserName != "" && tmpRow.UpdateUserName != "0")
                SQLComm += " and UpdateUserName LIKE '%" + tmpRow.UpdateUserNameDesc.Replace("'", "''") + "%'";


            if (tmpRow.RequesterGroup > 0)
                SQLComm += " and RequesterGroup=" + tmpRow.RequesterGroup;
            if (tmpRow.Requester > 0)
                SQLComm += " and RequesterRowID=" + tmpRow.Requester;

            if (tmpRow.Unit > 0)
                SQLComm += " and UnitCode=" + tmpRow.Unit;

            if (tmpRow.Urgency > 0)
            {
                switch (tmpRow.Urgency)
                {
                    case 1: SQLComm += " and UrgenTaarifType=0 "; break;
                    case 2: SQLComm += " and UrgenTaarifType=12 "; break;
                    case 3: SQLComm += " and UrgenTaarifType=13 "; break;
                    default: break;
                }
            }
            if (tmpRow.Status > 0)
            {
                SQLComm += " and Status=" + tmpRow.Status;
            }

            if (tmpRow.StatusInner > 0)
            {
                SQLComm += " and StatusInner=" + tmpRow.StatusInner;
            }

            if (tmpRow.SugDeliveryRecieve > 0)
            {
                SQLComm += " and DeliveryTypeReceiveId=" + tmpRow.SugDeliveryRecieve;
            }

            if (tmpRow.ReceiptNo != "")
            {
                SQLComm += " and ReceiptNo LIKE '%" + tmpRow.ReceiptNo.Replace("'", "''") + "%'";
            }

            if (tmpRow.ViewType == 2)
            {
                SQLComm += " group by UnitDesc";
            }

            if (tmpRow.ViewType == 3)
            {
                SQLComm += " group by RequesterName";
            }

            SQLComm += "select count(*) from ExcelReportsTempTable where userName = '" + UserName.Replace("'", "''") + "'";

            int result = objConnect.GetIntValueFromQuery(SQLComm);

            return result;
        }
        public DataSet GetRequirementsForMashhabat(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow)
        {
            SqlCommand cmd = new SqlCommand("spGetRequirementsForMashhabat", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("DateFrom", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FromDate;
            cmd.Parameters.Add("DateTo", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ToDate;
            cmd.Parameters.Add("@RequesterGroup", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterGroup;
            cmd.Parameters.Add("@RequesterCode", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Requester;
            return objConnect.Execute(cmd); 

        }
        public void GetRequirementsForMashhabatExcel(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow,string UserName)
        {
            SqlCommand cmd = new SqlCommand("spGetRequirementsForMashhabatExcel", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("DateFrom", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.FromDate;
            cmd.Parameters.Add("DateTo", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.ToDate;
            cmd.Parameters.Add("@RequesterGroup", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.RequesterGroup;
            cmd.Parameters.Add("@RequesterCode", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = tmpRow.Requester;
            cmd.Parameters.Add("@USerName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            objConnect.ExecuteNonQuery(cmd);

        }
        public int GetStatusByInnerStatus(int InnerStatus)
        {
            SQLComm = "select StatusRequirement from Tbl_StatusRequirementInner where InnerStatusCode=" + InnerStatus;
            DataTable tblresult= objConnect.GetProps(SQLComm).Tables[0];
            if (tblresult.Rows.Count > 0)
                return int.Parse(tblresult.Rows[0]["StatusRequirement"].ToString());
            else
               return 0;
        }

        public DataSet GetClinicsForDoctor(int DoctorLicense,int Mosad)
        {
            SQLComm = "exec spGetClinicsForDoctor @Mosad=" + Mosad + ",@DoctorLicense=" + DoctorLicense;
            return objConnect.GetProps(SQLComm);
        }

        public void CreateRequirementsFromHospitalVisits(int MosadCode, string UserName, string VisitsXML, string UnitsXML, long RequestID, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {
            string strRecieveDate;
            if (RecieveDate == DateTime.MinValue)
                strRecieveDate = "NULL";
            else
                strRecieveDate = "'" + RecieveDate.ToString("MM/dd/yyyy") + "'";
            SQLComm = "exec spCreateRequirementsFromHospitalVisits @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@VisitsXML =N'" + VisitsXML.Replace("'", "''") + "',@UnitsXML=N'" + UnitsXML.Replace("'", "''") + "',@RequestID="+RequestID+
                        ",@RecieveDate=" + strRecieveDate+", @DaysToRecieve="+DaysToRecieve+",@UrgenTaarifPref="+UrgenTaarifPref+",@UrgenTaarifType=" + UrgenType;
            objConnect.NonQuery(SQLComm);

        }
        public void CreateRequirementsForFullHospitalVisits(int MosadCode, string UserName, string VisitsXML, long RequestID, int SystemCode, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref,int UrgenType)
        {
            string strRecieveDate;
            if (RecieveDate == DateTime.MinValue)
                strRecieveDate = "NULL";
            else
                strRecieveDate = "'" + RecieveDate.ToString("MM/dd/yyyy") + "'";
            SQLComm = "exec spCreateRequirementForFullHospital @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@VisitsXML =N'" + VisitsXML.Replace("'", "''") + "',@RequestID=" + RequestID + ",@CurrentSystemCode=" + SystemCode+
                        ",@RecieveDate=" + strRecieveDate + ", @DaysToRecieve=" + DaysToRecieve + ",@UrgenTaarifPref=" + UrgenTaarifPref + ",@UrgenTaarifType=" + UrgenType; 
            objConnect.NonQuery(SQLComm);

        }
        public DataSet CheckTaarifForHospitals(int SystemCode, long RequestID, int TaarifSource, long RequirementID)
        {
            SQLComm = "exec spCheckTaarifForHospitals @SystemCode=" + SystemCode + ",@RequestID=" + RequestID+",@TaarifSource="+TaarifSource+",@RequirementID="+RequirementID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetTaarifCostHistory(long RequirementID)
        {
            SQLComm = "exec spGetTaarifCostHistory @RequirementID=" + RequirementID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet CreateRequirementsForLetterHospitalVisits(int MosadCode, string UserName, string FromDateSearch, string ToDateSearch, long RequestID,  DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {
            string strRecieveDate,strFromDateSearch,strToDateSearch;
            if (RecieveDate == DateTime.MinValue)
                strRecieveDate = "NULL";
            else
                strRecieveDate = "'" + RecieveDate.ToString("MM/dd/yyyy") + "'";
            if (FromDateSearch.Length == 0)
                strFromDateSearch = "NULL";
            else
                strFromDateSearch = "'" + DateTime.Parse(FromDateSearch).ToString("MM/dd/yyyy") + "'";
            if (ToDateSearch.Length == 0)
                strToDateSearch = "NULL";
            else
                strToDateSearch = "'" + DateTime.Parse(ToDateSearch).ToString("MM/dd/yyyy") + "'";
            SQLComm = "exec spCreateRequirementForLetterVisitsHosp @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@FromDateSearch =" + strFromDateSearch + ",@ToDateSearch =" + strToDateSearch + ", @RequestID=" + RequestID +
                        ",@RecieveDate=" + strRecieveDate + ", @DaysToRecieve=" + DaysToRecieve + ",@UrgenTaarifPref=" + UrgenTaarifPref + ",@UrgenTaarifType=" + UrgenType;
           return  objConnect.GetProps(SQLComm);

        }
        #region Sons reqirements
        public DataSet GetSonsForFatherRequirement(long FatherRequirementID)
        {
            SQLComm = "exec spGetSonsForFatherRequirement @FatherRequirementID=" + FatherRequirementID;
            return objConnect.GetProps(SQLComm);
        }
        //get dropdown list tables
        public DataSet GetRequirementSonsDPTTables(int Mosad, int FileType,long RequirementIDSon)
        {

            SQLComm = "exec spGetRequirementSonsDPTTables @Mosad=" + Mosad + ",@FileType=" + FileType+",@RequirementID="+RequirementIDSon;
            DataSet dsResult = objConnect.GetProps(SQLComm);

            dsResult.Tables[0].TableName = "SubCopier";
            dsResult.Tables[1].TableName = "RequestedFileType";
            dsResult.Tables[2].TableName = "GoremMetapel";
            dsResult.Tables[3].TableName = "PhysPlacement";
            

            return dsResult;
        }
        public DataSet GetInnerStatusesForRequirementSons(long RequirementID, string HospitalOrMahoz)
        {
            SQLComm = "exec spGetRequirementSonsInnerStatuses @RequirementID=" + RequirementID + ",@MahozOrBeitHolim='" + HospitalOrMahoz + "'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetFileTypeRequested( long RequirementID)
        {
            SQLComm = "exec spGetFileTypeRequested @RequirementID=" + RequirementID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetGormimMetaplimForOrder(long RequirementFatherID)
        {
            SQLComm = "exec spGetGoremMetapelSonRequirements @RequirementFatherID=" + RequirementFatherID;
            DataSet dsResult = objConnect.GetProps(SQLComm);

            dsResult.Tables[0].TableName = "GormimMetaplim";
            return dsResult;
        }
        public DataSet GetRequirementsSonsForOrder(long RequirementFatherID,int GoremType,int GoremCode)
        {
            SQLComm = "exec spGetRequirementsSonsForOrder @RequirementID=" + RequirementFatherID + ",@GoremType=" + GoremType + ",@GoremCode=" + GoremCode;
           
            return objConnect.GetProps(SQLComm);
        }
        //get list of Requirement by search parameters
        public DataSet GetRequirementsFatherListForRequest(long RequestID)
        {
            SQLComm = "exec spGetRequirementsFatherForRequest @RequestID=" + RequestID;

            return objConnect.GetProps(SQLComm);

        }
        public DataSet GetSonsForArchiveList(long FatherRequirementID)
        {
            SQLComm = "exec spGetRequirementsSonsForArchives @RequirementParentID=" + FatherRequirementID;
            return objConnect.GetProps(SQLComm);
        }
        //get list of request by search parameters
        public DataSet GetRequirementSonsList(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow)
        {

            SQLComm = "select * from vRequirementsSons where RequirementParentID>0 and Mosad=" + tmpRow.Mosad +
                        " and RequirementParentID in (select RequirementID from vRequirementsShort where isSameStatus=0) ";


            if (tmpRow.DateType == 1)
                SQLComm += " and CreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
            else
                SQLComm += " and RequestCreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";

            //if (tmpRow.RequesterType == 2)
            //{
            if (tmpRow.RequesterGroup > 0)
                SQLComm += " and RequesterGroup=" + tmpRow.RequesterGroup;
            if (tmpRow.Requester > 0)
                SQLComm += " and RequesterRowID=" + tmpRow.Requester;
            //}
            //else
            //{
            if (tmpRow.Unit > 0)
                SQLComm += " and UnitCode=" + tmpRow.Unit;
            //}
            if (tmpRow.Urgency > 0)
            {
                switch (tmpRow.Urgency)
                {
                    case 1: SQLComm += " and UrgenTaarifType=0 "; break;
                    case 2: SQLComm += " and UrgenTaarifType=12 "; break;
                    case 3: SQLComm += " and UrgenTaarifType=13 "; break;
                    default: break;
                }
            }
            if (tmpRow.Status > 0)
            {
                SQLComm += " and Status=" + tmpRow.Status;
            }

            //if (tmpRow.StatusInner > 0)
            //{
            //    SQLComm += " and innerStatus=" + tmpRow.StatusInner;
            //}


            return objConnect.GetProps(SQLComm);
        }
        public void BuildRequirementSonsListExcel(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow,string UserName)
        {

            SQLComm = " delete from ExcelReportsTempTable where userName='" + UserName.Replace("'", "''") + "' ; ";

            // insert 

            SQLComm += " insert into dbo.ExcelReportsTempTable (UserName, RowID, " +
                    " Field1, Field2, Field3, Field4, Field5, Field6, Field7, Field8, Field9) " +
             "select '" + UserName.Replace("'", "''") + "',row_number() OVER(ORDER BY RequirementParentID desc), " +
                      "convert(varchar(20),CreateDate,103),InnerStatusDesc,FileTypeDesc,FullPaceintName,FULLTZNumber,RequesterName,"+
                      "UnitDesc,FullFatherRequirementNumber,RequirementNumber from vRequirementsSons where RequirementParentID>0 and Mosad=" + tmpRow.Mosad +
                        " and RequirementParentID in (select RequirementID from vRequirementsShort where isSameStatus=0) ";


            if (tmpRow.DateType == 1)
                SQLComm += " and CreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";
            else
                SQLComm += " and RequestCreateDate between '" + tmpRow.FromDate.ToString("MM/dd/yyyy") +
                                               "' and dateadd(d,1,'" + tmpRow.ToDate.ToString("MM/dd/yyyy") + "')";

            //if (tmpRow.RequesterType == 2)
            //{
            if (tmpRow.RequesterGroup > 0)
                SQLComm += " and RequesterGroup=" + tmpRow.RequesterGroup;
            if (tmpRow.Requester > 0)
                SQLComm += " and RequesterRowID=" + tmpRow.Requester;
            //}
            //else
            //{
            if (tmpRow.Unit > 0)
                SQLComm += " and UnitCode=" + tmpRow.Unit;
            //}
            if (tmpRow.Urgency > 0)
            {
                switch (tmpRow.Urgency)
                {
                    case 1: SQLComm += " and UrgenTaarifType=0 "; break;
                    case 2: SQLComm += " and UrgenTaarifType=12 "; break;
                    case 3: SQLComm += " and UrgenTaarifType=13 "; break;
                    default: break;
                }
            }
            if (tmpRow.Status > 0)
            {
                SQLComm += " and Status=" + tmpRow.Status;
            }

          
            objConnect.NonQuery(SQLComm);
        }
        #endregion


        public void CreateMedintechFile(DateTime FromDate,DateTime ToDate, short PopulationType,int CurrentMosad,string UserName)
        {
            SqlCommand cmd = new SqlCommand("spCreateMedintechFile", objConnect.GetConn());
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("FromDate", SqlDbType.DateTime);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
                cmd.Parameters.Add("ToDate", SqlDbType.DateTime);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;
                cmd.Parameters.Add("PopulationType", SqlDbType.TinyInt);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = PopulationType;
                cmd.Parameters.Add("Mosad", SqlDbType.Int);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = CurrentMosad;
                cmd.Parameters.Add("UserName", SqlDbType.VarChar);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
                objConnect.ExecuteNonQuery(cmd);
        }

        #region Mor Services

        public DataSet GetMorServicesForRequrement(long RequirementID)
        {
            SQLComm = "exec spGetMorServicesForRequrement @RequirementID=" + RequirementID;
          
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        public void UpdateRequirementDataForReports(long RequirementId)
        {
            SqlCommand cmd = new SqlCommand("spUpdateRequirementDataForReports", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RequirementId", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequirementId;

            objConnect.ExecuteNonQuery(cmd);
        }
        public DataSet GetUndoneRequirementAutoStat(DateTime FromDate, DateTime ToDate, int  Mosad,int Viewed)
        {
            SqlCommand cmd = new SqlCommand("spGetUndoneRequirementAutoStat", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("Mosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("FromDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
            cmd.Parameters.Add("ToDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;
            cmd.Parameters.Add("Viewed", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Viewed;
           

            return objConnect.Execute(cmd);
        }
        #region ATD Archive Data 
        public DataSet GetPatientMizurData(int Mosad, long TZNumber,string VisitNumber)
        {
            SqlCommand cmd = new SqlCommand("spGetPatientMizurData", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@HospitalCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("@TZNumber", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = TZNumber;
            cmd.Parameters.Add("@VisitNumber", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = VisitNumber;
  
            return objConnect.Execute(cmd);
        }
        /// <summary>
        /// not in use
        /// </summary>
        /// <param name="Mosad"></param>
        /// <returns></returns>
        //public DataSet GetPatientVisitsStatuses(int Mosad, long TZNumber, string VisitNumber)
        //{
        //    SqlCommand cmd = new SqlCommand("spTahar_GetPatientVisitsStatuses", objConnectATD.GetConn());
        //    cmd.CommandType = CommandType.StoredProcedure;
        //    cmd.Parameters.Add("@HospitalCode", SqlDbType.Int);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
        //    cmd.Parameters.Add("@TZNumber", SqlDbType.VarChar);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = TZNumber.ToString();
        //    cmd.Parameters.Add("@VisitNumber", SqlDbType.VarChar);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = VisitNumber;

        //    return objConnectATD.Execute(cmd);
        //}
        public DataSet CheckIfISHSystem( int Mosad)
        {
            SqlCommand cmd = new SqlCommand("spCheckIfISHSystem", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@HospitalCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;

            return objConnect.Execute(cmd);
        }
        
        #endregion
    }
}
