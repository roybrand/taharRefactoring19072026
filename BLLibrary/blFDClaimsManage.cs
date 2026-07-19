using System;
using System.Data;
using System.Security.Claims;
using DALLibrary;
using DALLibrary.DataSets;

namespace BLLibrary
{
    public class blFDClaimsManage
    {
        private dlFDClaimsManage objClaims;

        public blFDClaimsManage()
        {
            objClaims = new dlFDClaimsManage();
        }

        public DataTable GetMachozCategoryLIst()
        {
            return new dlFDClaimsManage().GetMachozCategoryLIst();
        }
        public DataTable Get_machoz_CategoryDesc_ByCategory(int MachozCtegory)
        { 
            return new dlFDClaimsManage().Get_machoz_CategoryDesc_ByCategory(MachozCtegory);
        }
       
        public DataSet GetMachozCategoryDesc_MosadName(Int64 ClaimID, Int64 TZNumber)
        {
            return new dlFDClaimsManage().GetMachozCategoryDesc_MosadName(ClaimID, TZNumber);
        }


        public int GetMosadBLCode(int Mahoz_Category_Code, int RegioCode)
        {
            return new dlFDClaimsManage().GetMosadBLCode(Mahoz_Category_Code, RegioCode);
        }


        public DataTable getPatientReqDocByID(string TZNumber, string HospBLCode)
        {
            return new dlFDClaimsManage().getPatientReqDocByID(TZNumber, HospBLCode);
        }

        public bool patientExistsInDB(string TZNumber, string HospBLCode)
        {
            return new dlFDClaimsManage().patientExistsInDB(TZNumber, HospBLCode);
        }

        public DataTable getClaimTypes(int MosadType)
        {
            return new dlFDClaimsManage().getClaimTypes(MosadType);
        }

        public DataTable getClaimDiagnosis(string ClaimID)
        {
            return new dlFDClaimsManage().GetClaimDiagnosis(ClaimID);
        }


        public DataTable getPatientClaimData(string IDcard, string HospBLCode, int ClaimType, long ClaimID)
        {
            return new dlFDClaimsManage().getPatientClaimData(IDcard, HospBLCode, ClaimType, ClaimID);
        }

        public DataTable getPatientClaimNew(string TZNumber, string HospBLCode, int FormType)
        {
            return new dlFDClaimsManage().getPatientClaimData(TZNumber, HospBLCode, FormType, 0);
        }

        public DataTable getPatientClaims(string TZNumberFull, string HospBLCode)
        {
            return new dlFDClaimsManage().getPatientClaims(TZNumberFull, HospBLCode);
        }

        public long UpdateFDClaimDataRow(DataTable ClaimDataRow, string sUserLogInName, string sUserName, string HospitalIndate)
        {
            return new dlFDClaimsManage().UpdateFDClaimDataRow(ClaimDataRow, sUserLogInName, sUserName, HospitalIndate);
        }

        public DataSet GetClaimFormLists()
        {
            return new dlFDClaimsManage().GetClaimFormLists();
        }


        public bool SwitchToPreviousForm(int formtype, int BLClaimCode)
        {
            return new dlFDClaimsManage().SwitchToPreviousForm(formtype, BLClaimCode);
        }

        public DataTable GetPreviousDocName(int formtype, int BLClaimCode)
        {
            return new dlFDClaimsManage().GetPreviousDocName(formtype, BLClaimCode);
        }
        public bool UpdateCurrentDoc(string Formpath,string PreviousForm, int formtype, int BLClaimCode,string UserUpdate)
        {
            return new dlFDClaimsManage().UpdateCurrentDoc( Formpath, PreviousForm,  formtype,  BLClaimCode, UserUpdate);
        }
        public bool deleteClaimDocument(long DocumentID)
        {
            return new dlFDClaimsManage().deleteClaimDocument(DocumentID);
        }

        public void setDocumentCode(string value, string v)
        {
            throw new NotImplementedException();
        }

        public bool updateRequestDocument(string sDocumentNumber, string sSendingStatus, string sFileTo, string sUserName)
        {
            throw new NotImplementedException();
        }

       
        public bool AddFileClaim(string FileNameDesc,string UserName,string FileName)
        {
            
                 return new dlFDClaimsManage()
                    .AddFileClaim(FileNameDesc, UserName, FileName);
        }
        public bool DeleteClaimByID(int ID)
        {
            return new dlFDClaimsManage()
                    .DeleteClaimByID(ID);
        }
        public DataTable GetAlltypesOfClaims()
        {
            return new dlFDClaimsManage()
                    .GetAlltypesOfClaims();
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
            string inpIsClaimAggravated)
        {
            return
                new dlFDClaimsManage()
                    .GetClaimsList(
                        hospBlCode,
                        inpClaimNo,
                        inpClaimTypesId,
                        inpClaimStatusId,
                        inpClaimerName,
                        inpFirstName,
                        inpLastName,
                        inpFromDate,
                        inpToDate,
                        inpIsClaimAggravated
                        );
        }


        public DataTable GetOldClaimsFileList()
        {
            return new dlFDClaimsManage().GetOldClaimsFileList();
        }


        public DataTable GetClaimDocuments(long ClaimID)
        {
            return new dlFDClaimsManage().GetClaimDocuments(ClaimID);
        }

        public bool addTempClaimDocument(string ClaimID, int DocType, string UserName, string DocFullPath)
        {

            return new dlFDClaimsManage().addTempClaimDocument(ClaimID, DocType, UserName, DocFullPath);
        }

        public DataTable GetClaimStatusList(int currClaimStatus)
        {
            return new dlFDClaimsManage().GetClaimStatusList(currClaimStatus);
        }

        public DataSet GetSearchFiltersData(int userUnitCode)
        {
            return objClaims.GetSearchFiltersData(userUnitCode);
        }

        public DataTable GetStatusHistoryByClaimId(string claimId)
        {
            return
                objClaims.GetStatusHistoryByClaimId(claimId);
        }

        public bool CheckisHasRightAgeToClaim(int ClaimType, long PatientTZ)
        {
            DataTable tblResult = objClaims.CheckisHasRightAgeToClaim(ClaimType, PatientTZ);
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["HasRightForClaim"].ToString()) == 1;
            else
                return false;


        }
        public long BuildGeneralClaimReportForExcel(DateTime FromDate, DateTime ToDate, int MosadCode, int ClaimType, string ReportFileName, string UserName, string FilePath)
        {
            long ReportID = 0;
            DataSet dsResut = objClaims.BuildGeneralClaimReportForExcel(FromDate, ToDate, MosadCode, ClaimType, ReportFileName, UserName, FilePath);
            if (dsResut.Tables.Count > 0)
                if (dsResut.Tables[0].Rows.Count > 0)
                    long.TryParse(dsResut.Tables[0].Rows[0]["NewReportID"].ToString(), out ReportID);
            return ReportID;
        }

        public void BuildTotalClaimReportForExcel(DateTime FromDate, DateTime ToDate, int MosadCode, int ClaimType, string UserName)
        {
            objClaims.BuildTotalClaimReportForExcel(FromDate, ToDate, MosadCode, ClaimType, UserName);
        }

        public DataSet GetDataForExcelReport(string UserName, int ReportType)
        {
            return objClaims.GetDataForExcelReport(UserName, ReportType);

        }

        public DataTable GetMainClaimTypes()
        {
            return objClaims.GetMainClaimTypes();
        }

        public DataTable GetClaimDiagnosisCodes(int codeId)
        {
            return objClaims.GetClaimDiagnosisCodes(codeId);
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
            objClaims.UpdateICD9Code(ClaimMainType, DiagCode, PreDiagCode, ActivityType, UpdateUser);
        }

        public DataSet GetSearchReportParams()
        {
            return objClaims.GetSearchReportParams();
        }
        public DataSet GetReportsListForSending(dsFDSearchParamas.FDSearchReportsParamRow SearchRow, int ReportType)
        {
            return objClaims.GetReportsListForSending(SearchRow, ReportType);
        }

        public DataSet GetReportPropsByID(long ReportID)
        {
            return objClaims.GetReportPropsByID(ReportID);
        }
        public void UpdateReportSendingLog(long ReportID, int ActivityType, string UserName)
        {

            objClaims.UpdateReportSendingLog(ReportID, ActivityType, UserName);

        }
        public DataTable GetPBFormCode(int FormType)
        {
            return objClaims.GetPBFormCode(FormType);
        }

        public int GetBirthYearByTZ(long tzNumber)
        {
            return objClaims.GetBirthYearByTZ(tzNumber);
        }


        public long AddRowSendToPBLog(long ClaimID, string SenderUser, string PBFormCode, string TargetPhoneNumber, string TargetMail,string BLDocumentName,string FileNameForOT, int FormStatus)
        {
           long SendLogID = 0;
           DataSet dsResult= objClaims.AddRowSendToPBLog(ClaimID,  SenderUser,  PBFormCode,  TargetPhoneNumber,  TargetMail, BLDocumentName,  FileNameForOT, FormStatus);
            if (dsResult.Tables.Count > 0)
                if (dsResult.Tables[0].Rows.Count > 0)
                    long.TryParse(dsResult.Tables[0].Rows[0]["SendLogID"].ToString(), out SendLogID);
            return SendLogID;

        }
        public void UpdateSendToPBLog(long SendLogID, long claimId,string PBFormCode, string fileNameForOT, int FormStatus)
        {
            objClaims.UpdateSendToPBLog(SendLogID, claimId, PBFormCode, fileNameForOT, FormStatus);

        }



        public long InsertIntoPBMetaData(
            string systemName, string systemCode, string docTypeCode,
            string destinationMobile, long claimId, string templateID,
            string destinationMail, string discipline, string profSNCode,
            string fileNameForOT, string userMosad, string socialWorkerName)
        {
            return objClaims.InsertIntoPBMetaData(
                systemName, systemCode, docTypeCode,
                destinationMobile, claimId, templateID,
                destinationMail, discipline, profSNCode,
                fileNameForOT, userMosad, socialWorkerName);
        }


        public DataTable GetOTDocumentType(int formType)
        {
            return objClaims.GetOTDocumentType(formType);
        }



        public bool IsKosherPhone(string mobilePhoneNumber)
        {
            if (string.IsNullOrEmpty(mobilePhoneNumber) || mobilePhoneNumber.Length < 4)
                return false;

            return objClaims.IsKosherPhone(mobilePhoneNumber);
        }



        public DataTable FDGetClaimPBSendHistory(long ClaimID)
        {
            return objClaims.FDGetClaimPBSendHistory(ClaimID);
        }
    }
}
