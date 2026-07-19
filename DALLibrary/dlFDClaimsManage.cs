using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using DALLibrary.DataSets;

namespace DALLibrary
{
    public class dlFDClaimsManage
    {
        protected DBConnect objConnect;
        public dlFDClaimsManage()
        {
            objConnect = new DBConnect();
        }

        public int GetMosadBLCode(int Mahoz_Category_Code, int RegioCode)
        {
            string q = "select MosadBLCode from dbo.FirstSectionMapping where Mahoz_Category_Code =" + Mahoz_Category_Code + " and RegionCode = " + RegioCode + "  ";
            return (objConnect.GetIntValueFromQuery(q));
        }

        


        public DataTable Get_machoz_CategoryDesc_ByCategory(int MachozCtegory)
        {
            DataTable tbl = new DataTable();
            string strSelect = "SELECT * FROM Tbl_Machoz_Category where Machoz_Category_Code="+ MachozCtegory;
            DataSet dataSet1 = new DataSet();
            SqlConnection cnn = new SqlConnection();
            cnn = objConnect.GetConn();   //sBituachLeumiConnectionString;
            try
            {
                cnn.Open();
                SqlDataAdapter cmd1 = new SqlDataAdapter(strSelect, cnn);
                cmd1.Fill(dataSet1, "DSETmachozCategoryDesc");
                tbl = dataSet1.Tables[0];
                cnn.Close();
            }
            catch (Exception e1)
            {
                if (cnn.State != ConnectionState.Closed) cnn.Close();
                return null;
            }
            return tbl;
        }


        public DataTable GetMachozCategoryLIst()
        {
            DataTable tbl = new DataTable();
            string strSelect = "SELECT * FROM Tbl_Machoz_Category";
            DataSet dataSet1 = new DataSet();
            SqlConnection cnn = new SqlConnection();
            cnn = objConnect.GetConn();   //sBituachLeumiConnectionString;
            try
            {
                cnn.Open();
                SqlDataAdapter cmd1 = new SqlDataAdapter(strSelect, cnn);
                cmd1.Fill(dataSet1, "DSETMachozot");
                tbl = dataSet1.Tables[0];
                cnn.Close();
            }
            catch (Exception e1)
            {
                if (cnn.State != ConnectionState.Closed) cnn.Close();
                return null;
            }
            return tbl;
        }


        public DataTable getPatientReqDocByID(string TZNumber, string HospBLCode)
        {
            DataTable tbl = new DataTable();
            string strSelect = "SELECT * FROM [vFDClaimsToBL]  with (NOLOCK) WHERE (TZNumber = '{0}' AND ClaimSource = {1})"; //
            strSelect = String.Format(strSelect, TZNumber , int.Parse(HospBLCode).ToString()); //
            DataSet dataSet1 = new DataSet();
            SqlConnection cnn = new SqlConnection();
            cnn = objConnect.GetConn();   //sBituachLeumiConnectionString;
            try
            {
                cnn.Open();
                SqlDataAdapter cmd1 = new SqlDataAdapter(strSelect, cnn);
                cmd1.Fill(dataSet1, "DSET11");
                tbl = dataSet1.Tables[0];
                cnn.Close();
            }
            catch (Exception e1)
            {
                if (cnn.State != ConnectionState.Closed) cnn.Close();
                return null;
            }
            return tbl;
        }
        
        public DataSet GetMachozCategoryDesc_MosadName(Int64 ClaimID, Int64 TZNumber)
        {
            SqlCommand comm = new SqlCommand("dbo.sp_GetMachozCategoryDesc_MosadName");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("ClaimID", ClaimID);
            comm.Parameters.AddWithValue("TZNumber", TZNumber);
            DataSet dataSet1 = objConnect.Execute(comm);
            return dataSet1;

        }
        public DataTable GetClaimDiagnosis(string ClaimID)
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetClaimDiadnosisCodes");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("FormType", ClaimID);
            DataSet dataSet1 = objConnect.Execute(comm);
            return dataSet1.Tables[0];
        }

        public DataTable getClaimTypes(int MosadType)
        {
            DataTable tbl = new DataTable();
            string strSelect = "SELECT * FROM dbo.Tbl_FdFormTypes WHERE (FormType > 0) AND IsActive = 1 and (ViewForMosadType=0 or ViewForMosadType="+ MosadType.ToString() + ")"; // , FormPath
            DataSet dataSet1 = new DataSet();
            SqlConnection cnn = new SqlConnection();
            cnn = objConnect.GetConn();   //sBituachLeumiConnectionString;
            try
            {
                cnn.Open();
                SqlDataAdapter cmd1 = new SqlDataAdapter(strSelect, cnn);
                cmd1.Fill(dataSet1, "ClaimTypes");
                tbl = dataSet1.Tables[0];
                //if (tbl != null && tbl.Rows.Count > 0)
                //{
                //    DataRow drow = tbl.Rows[0];
                //    string s1 = drow["IDCardPatient"].ToString();
                //    res = s1 != "";
                //}
                cnn.Close();
            }
            catch (Exception e1)
            {
                if (cnn.State != ConnectionState.Closed) cnn.Close();
                return null;
            }
            return tbl;
        }


        /*
           @Formpath nvarchar(50),
            @PreviousForm nvarchar(50),
            @formtype int,
            @BLClaimCode int
        */


        
        public bool SwitchToPreviousForm(int formtype, int BLClaimCode)
        {
            try
            {
                SqlCommand comm = new SqlCommand("dbo.spFDPrefromSwitchToPrevious");
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("formtype", formtype);
                comm.Parameters.AddWithValue("BLClaimCode", BLClaimCode);
                DataSet dataSet = objConnect.Execute(comm);
                bool res = Convert.ToBoolean(dataSet.Tables[0].Rows[0].ItemArray[0]);
                return res;

            }
            catch
            {
                return false;
            }


        }

        public DataTable GetPreviousDocName(int formtype, int BLClaimCode)
        {
            try
            {
                SqlCommand comm = new SqlCommand("dbo.spFDPrevioustDoc");
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("formtype", formtype);
                comm.Parameters.AddWithValue("BLClaimCode", BLClaimCode);
                DataSet dataSet = objConnect.Execute(comm);
                return dataSet.Tables[0];
               

            }
            catch
            {
                return null;
            }


        }
        public bool UpdateCurrentDoc(string Formpath,string PreviousForm, int formtype,int BLClaimCode,string UserUpdate)
           {
            try
            {
                SqlCommand comm = new SqlCommand("dbo.spFDUpdateCurrentDoc");
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("Formpath", Formpath);
                comm.Parameters.AddWithValue("PreviousForm", PreviousForm);
                comm.Parameters.AddWithValue("formtype", formtype);
                comm.Parameters.AddWithValue("BLClaimCode", BLClaimCode);
                comm.Parameters.AddWithValue("UserUpdate", UserUpdate);
                DataSet dataSet = objConnect.Execute(comm);
                bool res = Convert.ToBoolean(dataSet.Tables[0].Rows[0].ItemArray[0]);
                return res;
               
            }
            catch
            {
                return false;
            }

        }
        public bool deleteClaimDocument(long DocumentID)
        {
            try
            {
                SqlCommand comm = new SqlCommand("dbo.spFDdeleteClaimDocument");
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("DocumentID", DocumentID);
                objConnect.ExecuteNonQuery(comm);
                return true;
            }
            catch
            {
                return false;
            }
            
        }

        public DataTable GetClaimStatusList(int currClaimStatus)
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetClaimStatusByCurrStatus");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("CurrentClaimStatus", currClaimStatus);

            DataSet ClaimStatusDS = objConnect.Execute(comm);

            return ClaimStatusDS.Tables[0];
        }

        public DataTable getPatientClaimData(String TZNumber, String HospBLCode, int FormType, long ClaimID)
        {
            //dsFDClaims.FD_ClaimsToBLRow ClaimDetails = new dsFDClaims.FD_ClaimsToBLDataTable().NewFD_ClaimsToBLRow();
            //[dbo].[spFDGetClaimFormData] @TZNumber bigint,  @HospBLCode int,  @FormType int,  @ClaimID int = 0
            SqlCommand comm = new SqlCommand("dbo.spFDGetClaimFormData");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("TZNumber", TZNumber);
            comm.Parameters.AddWithValue("HospBLCode", HospBLCode);
            comm.Parameters.AddWithValue("FormType", FormType);
            comm.Parameters.AddWithValue("ClaimID", ClaimID);

            DataSet ClaimDataSet = objConnect.Execute(comm);

            return ClaimDataSet.Tables[0];
        }

        public bool addTempClaimDocument(string ClaimID, int DocType, string UserName, string DocFullPath)
        {
            try
            {
                SqlCommand comm = new SqlCommand("dbo.spFDAddClaimeDocument");
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("ClaimID", ClaimID);
                comm.Parameters.AddWithValue("DocumentName", new FileInfo(DocFullPath).Name);
                comm.Parameters.AddWithValue("DocumentCodeType", DocType);
                comm.Parameters.AddWithValue("UserName", UserName);
                comm.Parameters.AddWithValue("FullPath", DocFullPath);
                objConnect.ExecuteNonQuery(comm);
                return true;
            }
            catch(Exception ex)
            {
                return false;
            }
        }

        public long UpdateFDClaimDataRow(DataTable ClaimDataRow, string sUserLogInName, string sUserName,string HospitalInDate)
        {
            // [dbo].[spFDSetClaimFormData]
            SqlCommand cmd = new SqlCommand("[dbo].[spFDSetClaimFormData]", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            //cmd.Parameters.Add("ClaimDataRow", SqlDbType.Structured);
            //cmd.Parameters["ClaimDataRow"].Value = ClaimDataRow;
            //cmd.Parameters.Add("UserLogInName", SqlDbType.VarChar);
            //cmd.Parameters["UserLogInName"].Value = sUserLogInName;
            //cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            //cmd.Parameters["UserName"].Value = sUserName;
            //cmd.Parameters.Add("ClaimID", SqlDbType.BigInt);
            //cmd.Parameters["ClaimID"].Direction = ParameterDirection.Output;

            cmd.Parameters.Add(new SqlParameter() { ParameterName = "ClaimDataRow", SqlDbType = SqlDbType.Structured, Value = ClaimDataRow });
            cmd.Parameters.Add(new SqlParameter() { ParameterName = "UserLogInName", SqlDbType = SqlDbType.VarChar, Value = sUserLogInName });
            cmd.Parameters.Add(new SqlParameter() { ParameterName = "UserName", SqlDbType = SqlDbType.VarChar, Value = sUserName });
            cmd.Parameters.Add(new SqlParameter() { ParameterName = "ClaimID", Direction = ParameterDirection.Output, SqlDbType = SqlDbType.BigInt });
            if (!HospitalInDate.Equals("01/01/1900"))
            {
                DateTime tmpHopsDate = DateTime.MinValue;
                DateTime.TryParse(HospitalInDate, out tmpHopsDate);
                if (tmpHopsDate != DateTime.MinValue)
                {
                    cmd.Parameters.Add("HospitalInDate", SqlDbType.Date);
                    cmd.Parameters["HospitalInDate"].Value = tmpHopsDate;
                }
            }

            objConnect.ExecuteNonQuery(cmd);

            return long.Parse(cmd.Parameters["ClaimID"].Value.ToString());

        }



        public DataTable GetClaimDocuments(long ClaimID)
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetClaimDocuments");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("ClaimID", ClaimID);
            DataSet dataSet1 = objConnect.Execute(comm);
            return dataSet1.Tables[0];
        }
        public DataTable GetOldClaimsFileList()
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetOldClaimsFileList");
            comm.CommandType = CommandType.StoredProcedure;
          
            DataSet dataSet1 = objConnect.Execute(comm);
            return dataSet1.Tables[0];
        }
        public bool AddFileClaim(string FileNameDesc, string UserName, string FileName)
        {
            SqlCommand comm = new SqlCommand("dbo.spAddClaim")
            {
                CommandType = CommandType.StoredProcedure
            };
            comm.Parameters.AddWithValue("FileNameDesc", FileNameDesc);
            comm.Parameters.AddWithValue("UserName", UserName);
            comm.Parameters.AddWithValue("FileName", FileName);
            DataSet dataSet = objConnect.Execute(comm);
            bool res = Convert.ToBoolean(dataSet.Tables[0].Rows[0].ItemArray[0]);
            return res;
           
        }
        public bool DeleteClaimByID(int ID)
        {
            SqlCommand comm = new SqlCommand("dbo.spDeleteClaimByID")
            {
                CommandType = CommandType.StoredProcedure
            };
            comm.Parameters.AddWithValue("ID", ID);
            DataSet dataSet = objConnect.Execute(comm);
            bool res = Convert.ToBoolean(dataSet.Tables[0].Rows[0].ItemArray[0]);
            return res;
        }
        public DataTable GetAlltypesOfClaims()
        {
            SqlCommand comm = new SqlCommand("dbo.spGetTotalClaimsList")
            {
                CommandType = CommandType.StoredProcedure
            };
            //comm.Parameters.AddWithValue("UserName", "BEILINSON\\yardenku");
            DataSet dataSet = objConnect.Execute(comm);

            return dataSet.Tables[0];
        }

        public DataTable GetClaimsList(
            string hospBlCode, 
            string inpClaimNo,
            string inpClaimTypesId,
            string inpClaimStatusId,
            string inpClaimerName,
            string inpFirstName,
            string inpLastName,
            string inpFromDate,
            string inpToDate,
            string inpIsClaimAggravated
        )
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetClaimsList")
            {
                CommandType = CommandType.StoredProcedure
            };
            comm.Parameters.AddWithValue("HospBLCode", hospBlCode);
            comm.Parameters.AddWithValue("ClaimId", inpClaimNo);
            comm.Parameters.AddWithValue("FormTypeId", inpClaimTypesId);
            comm.Parameters.AddWithValue("ClaimStatusId", inpClaimStatusId);
            comm.Parameters.AddWithValue("ClaimerName", inpClaimerName);
            comm.Parameters.AddWithValue("FirstNamePatient", inpFirstName);
            comm.Parameters.AddWithValue("LastNamePatient", inpLastName);
            comm.Parameters.AddWithValue("FromDate", inpFromDate);
            comm.Parameters.AddWithValue("ToDate", inpToDate);
            comm.Parameters.AddWithValue("IsClaimAggravated", inpIsClaimAggravated);

            DataSet dataSet = objConnect.Execute(comm);

            return dataSet.Tables[0];
        }

        public DataSet GetClaimFormLists()
        {
            DataSet ClaimFormDS = new DataSet();
            try
            {
                SqlCommand comm = new SqlCommand("dbo.spFDGetClaimFormLists");
                comm.CommandType = CommandType.StoredProcedure;


                ClaimFormDS = objConnect.Execute(comm);

            }
            catch (Exception e1)
            {
            }

            return ClaimFormDS;
        }

        public bool patientExistsInDB(string tZNumber, string hospBLCode)
        {
            string q = "select count('*') from dbo.FD_ClaimsToBL where TZNumber ='" + tZNumber + "' and MosadBLCode = " + int.Parse(hospBLCode).ToString() + "";
            return (objConnect.GetIntValueFromQuery(q) > 0);
        }


        public DataTable getPatientClaimNew(String TZNumber, String HospBLCode)
        {
            SqlCommand comm = new SqlCommand("dbo.spGetPersonDemographyData");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@TZPatient", TZNumber);

            DataSet dataSet1 = objConnect.Execute(comm);


            return dataSet1.Tables[0];

        }

        public DataTable getPatientClaims(string TZNumber, String HospBLCode) 
        {
            //bool res = true;
            DataTable tbl = new DataTable();

            SqlCommand comm = new SqlCommand("dbo.spFDGetPatientClaims");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@TZPatient", TZNumber);
            comm.Parameters.AddWithValue("@HospBLCode", int.Parse(HospBLCode));
            DataSet dataSet1 = objConnect.Execute(comm);

            tbl = dataSet1.Tables[0];

            return tbl;
        }

        public DataSet GetSearchFiltersData(int userUnitCode)
        {
            string sqlComm = "exec spFDGetSearchFiltersTables @UserUnitCode=" + userUnitCode;
            DataSet dsResult = objConnect.GetProps(sqlComm);

            dsResult.Tables[0].TableName = "ClaimersList";
            dsResult.Tables[1].TableName = "ClaimTypes";
            dsResult.Tables[2].TableName = "ClaimStatusesList";

            return dsResult;
        }

        public DataTable GetStatusHistoryByClaimId(string claimId)
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetStatusHistoryByClaimId");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ClaimID", claimId);
            DataSet dataSet = objConnect.Execute(comm);

            return 
                dataSet.Tables[0];
        }
        public DataTable CheckisHasRightAgeToClaim(int ClaimType, long PatientTZ)
        {
            SqlCommand comm = new SqlCommand("dbo.spFDCheckisHasRightAgeToClaim");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ClaimType", ClaimType);
            comm.Parameters.AddWithValue("@PatientTZ", PatientTZ);
            DataSet dataSet = objConnect.Execute(comm);

            return
                dataSet.Tables[0];
        }


        public DataSet BuildGeneralClaimReportForExcel(DateTime FromDate, DateTime ToDate, int MosadCode, int ClaimType, string ReportFileName, string UserName,string FilePath)
        {
            SqlCommand cmd = new SqlCommand("dbo.spFDCreateGeneralClaimReportForExcel");
            cmd.CommandType = CommandType.StoredProcedure;

           
            cmd.Parameters.Add("@FromDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
            cmd.Parameters.Add("@ToDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;
            cmd.Parameters.Add("@MosadCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = MosadCode;
            cmd.Parameters.Add("@ClaimType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = MosadCode;
            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 300);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportFileName;
            cmd.Parameters.Add("@FilePath", SqlDbType.VarChar, 300);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FilePath;

            return objConnect.Execute(cmd);
            
        }

        public void BuildTotalClaimReportForExcel(DateTime FromDate, DateTime ToDate, int MosadCode, int ClaimType, string UserName)
        {
            SqlCommand cmd = new SqlCommand("dbo.spFDCreateTotalClaimReportForExcel");
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@FromDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
            cmd.Parameters.Add("@ToDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;
            cmd.Parameters.Add("@MosadCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = MosadCode;
            cmd.Parameters.Add("@ClaimType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = MosadCode;
            cmd.Parameters.Add("@Username", SqlDbType.VarChar, 30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            objConnect.ExecuteNonQuery(cmd);

        }
        
        public DataSet GetDataForExcelReport(string UserName, int ReportType)
        {
            SqlCommand cmd = new SqlCommand("spGetDataForExcelReport", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;
            cmd.Parameters.Add("ReportType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportType;
            return objConnect.Execute(cmd);

        }

        public DataTable GetMainClaimTypes()
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetMainClaimTypes");
            comm.CommandType = CommandType.StoredProcedure;
            DataSet dataSet = objConnect.Execute(comm);

            return
                dataSet.Tables[0];
        }

        public DataTable GetClaimDiagnosisCodes(int codeId)
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetICD9Codes4MainClaimType");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ClaimMainType", codeId);
            DataSet dataSet = objConnect.Execute(comm);

            return
                dataSet.Tables[0];
        }



        /// <summary>
        /// UpdateICD9Code
        /// </summary>
        /// <param name="ClaimMainType"></param>
        /// <param name="DiagCode"></param>
        /// <param name="PreDiagCode"></param>
        /// <param name="ActivityType"></param>     //@ActivityType int,  --   (ADD -1 , UPDATE -2 , DELETE -3 )
        /// <param name="UpdateUser"></param>
        public void UpdateICD9Code(int ClaimMainType, string DiagCode, string PreDiagCode, int ActivityType, string UpdateUser)
        {
            SqlCommand cmd = new SqlCommand("dbo.spFDUpdateICD9Code");
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@ClaimMainType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ClaimMainType;
            cmd.Parameters.Add("@DiagCode", SqlDbType.VarChar, 50);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DiagCode;
            cmd.Parameters.Add("@PreDiagCode", SqlDbType.VarChar, 50);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = PreDiagCode;
            cmd.Parameters.Add("@ActivityType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ActivityType;
            cmd.Parameters.Add("@UpdateUser", SqlDbType.VarChar, 30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UpdateUser;
            objConnect.ExecuteNonQuery(cmd);

        }

        public DataSet GetSearchReportParams()
        {
            SqlCommand comm = new SqlCommand("dbo.spFDGetSearchReportParams");
            comm.CommandType = CommandType.StoredProcedure;
            DataSet dataSet = objConnect.Execute(comm);
            dataSet.Tables[0].TableName = "CreatorsList";
            dataSet.Tables[1].TableName = "SendersList";

            return dataSet;
        }
        public DataSet GetReportsListForSending(dsFDSearchParamas.FDSearchReportsParamRow SearchRow, int ReportType)
        {
            SqlCommand cmd = new SqlCommand("dbo.spGetReportsListForSending");
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@ReportType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportType;
            cmd.Parameters.Add("@ReportfileName", SqlDbType.VarChar, 300);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SearchRow.ReportFileName;
            cmd.Parameters.Add("@ActivityTypeForDates", SqlDbType.Int);  // --  1- create, 2 - send , 3 - recieved
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SearchRow.ActivityType;
            cmd.Parameters.Add("@FromDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SearchRow.FromDate;
            cmd.Parameters.Add("@ToDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SearchRow.ToDate;
            cmd.Parameters.Add("@CreateUserName", SqlDbType.VarChar, 30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SearchRow.CreatorUserName;
            cmd.Parameters.Add("@SendUserName", SqlDbType.VarChar, 30);  
            cmd.Parameters[cmd.Parameters.Count - 1].Value = SearchRow.SenderUserName;
            return objConnect.Execute(cmd);

        }
        public DataSet GetReportPropsByID(long ReportID)
        {
            SqlCommand cmd = new SqlCommand("dbo.spGetReportPropsByID");
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@ReportID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportID;
           
            return objConnect.Execute(cmd);

        }
        public void UpdateReportSendingLog(long ReportID,int ActivityType,string UserName)
        {
            SqlCommand cmd = new SqlCommand("dbo.spReportSendingLogUpdate");
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ReportID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ReportID;
            cmd.Parameters.Add("@ActivityType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ActivityType;
            cmd.Parameters.Add("@UserName", SqlDbType.VarChar,30);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UserName;

            objConnect.ExecuteNonQuery(cmd);

        }
        public DataTable GetPBFormCode(int FormType)
        {
          
            SqlCommand comm = new SqlCommand("spFDGetPBFormCode");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@FormType", FormType);
           

            DataSet ClaimDataSet = objConnect.Execute(comm);

            return ClaimDataSet.Tables[0];
        }


        public int GetBirthYearByTZ(long tzNumber)
        {
            SqlCommand comm = new SqlCommand("spGetBirthYearByTZ");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@TZNumber", tzNumber);

            DataSet ds = objConnect.Execute(comm);

            if (ds != null && ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
            {
                object result = ds.Tables[0].Rows[0][0];
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
            }

            return 0; // Default if no data found
        }

        public DataSet  AddRowSendToPBLog(long ClaimID,string SenderUser,string PBFormCode,string TargetPhoneNumber,string TargetMail, string BLDocumentName, string FileNameForOT, int FormStatus)
        {

            SqlCommand comm = new SqlCommand("spFDAddSendToPBLog");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ClaimID", ClaimID);
            comm.Parameters.AddWithValue("@SenderUser", SenderUser);
            comm.Parameters.AddWithValue("@PBFormCode", PBFormCode);
            comm.Parameters.AddWithValue("@TargetPhoneNumber", TargetPhoneNumber);
            comm.Parameters.AddWithValue("@TargetMail", TargetMail);
            comm.Parameters.AddWithValue("@BLDocumentName", BLDocumentName);
            comm.Parameters.AddWithValue("@FileNameForOT", FileNameForOT);
            comm.Parameters.AddWithValue("@FormStatus", FormStatus);
          


            return objConnect.Execute(comm);

        }
        public void UpdateSendToPBLog(long SendLogID, long claimId, string PBFormCode, string fileNameForOT, int FormStatus)
        {
            SqlCommand cmd = new SqlCommand("spFDUpdateSendToPBLog");
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LogRowID", SendLogID);
            cmd.Parameters.AddWithValue("@claimId", claimId);
            cmd.Parameters.AddWithValue("@PBFormCode", PBFormCode);
            cmd.Parameters.AddWithValue("@fileNameForOT", fileNameForOT);
            cmd.Parameters.AddWithValue("@FormStatus", FormStatus);
            objConnect.ExecuteNonQuery(cmd);

        }

        public long InsertIntoPBMetaData(

     string systemName,
            string systemCode,
            string docTypeCode,
        string destinationMobile,
        long claimId,
        string templateID,
        string destinationMail,
        string discipline,
         string profSNCode,
      string fileNameForOT,
      string userMosad,
      string socialWorkerName)

        {

            SqlCommand cmd = new SqlCommand("spFDInsertPrintBossMetaData");

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@SystemName", systemName);
            cmd.Parameters.AddWithValue("@SystemCode", systemCode);
            cmd.Parameters.AddWithValue("@DocTypeCode", docTypeCode);
            cmd.Parameters.AddWithValue("@DestinationMobile", (object)destinationMobile ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@ClaimID", claimId);
            cmd.Parameters.AddWithValue("@TemplateID", templateID);
            cmd.Parameters.AddWithValue("@DestinationMail", (object)destinationMail ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Discipline", discipline);
            cmd.Parameters.AddWithValue("@ProfSNCode", profSNCode);
            cmd.Parameters.AddWithValue("@FileNameForOT", fileNameForOT);
            cmd.Parameters.AddWithValue("@UserMosad", userMosad);
            cmd.Parameters.AddWithValue("@SocialWorkerName", (object)socialWorkerName ?? DBNull.Value);

            SqlParameter output = new SqlParameter("@InsertedID", SqlDbType.BigInt);

            output.Direction = ParameterDirection.Output;

            cmd.Parameters.Add(output);

            objConnect.ExecuteNonQuery(cmd);

            return (long)cmd.Parameters["@InsertedID"].Value;

        }


        public bool IsKosherPhone(string mobilePhoneNumber)
        {
            using (SqlCommand comm = new SqlCommand("spCheckPhoneIsKosher"))
            {
                comm.CommandType = CommandType.StoredProcedure;
                comm.Parameters.AddWithValue("@PhoneNumber", mobilePhoneNumber);

                // Use ExecuteScalar for single value
                object result = objConnect.ExecuteScalar(comm); // if your DAL supports this
                return result != null && Convert.ToInt32(result) == 1;
            }

        }

        public DataTable GetOTDocumentType(int formType)
        {

            SqlCommand comm = new SqlCommand("spFDGetOTDocType");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@FormType", formType);


            DataSet ClaimDataSet = objConnect.Execute(comm);

            return ClaimDataSet.Tables[0];
        }
        public DataTable FDGetClaimPBSendHistory(long ClaimID)
        {

            SqlCommand comm = new SqlCommand("spFDGetClaimPBSendHistory");
            comm.CommandType = CommandType.StoredProcedure;
            comm.Parameters.AddWithValue("@ClaimID", ClaimID);


            DataSet ClaimDataSet = objConnect.Execute(comm);

            return ClaimDataSet.Tables[0];
        }
    }
}
