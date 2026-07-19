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
    public class blRequests
    {

        public static dsRequests RequestsDS = new dsRequests();
        public static dsRequests.RequestsDataTable RequestsTable = new dsRequests.RequestsDataTable();
        public static dsRequests.RequestsRow RequestsRow = RequestsTable.NewRequestsRow();

        public static dsDemographyData DemographyDataDS = new dsDemographyData();
        public static dsDemographyData.DemographyDataDataTable DemographyDataTable = new dsDemographyData.DemographyDataDataTable();
        public static dsDemographyData.DemographyDataRow DemographyDataRow = DemographyDataTable.NewDemographyDataRow();

        public static dsAccidents AccidentsDS = new dsAccidents();
        public static dsAccidents.AccidentsDataTable AccidentsTable = new dsAccidents.AccidentsDataTable();
        public static dsAccidents.AccidentsRow AccidentsRow = AccidentsTable.NewAccidentsRow();


        public static dsRequestsForSearch RequestsForSearchDS = new dsRequestsForSearch();
        public static dsRequestsForSearch.RequestForSearchParamsDataTable RequestsForSearchTable = new dsRequestsForSearch.RequestForSearchParamsDataTable();
        public static dsRequestsForSearch.RequestForSearchParamsRow RequestsForSearchRow = RequestsForSearchTable.NewRequestForSearchParamsRow();

        public static dsRequestAddress4Answers RequestAddress4AnswersDS = new dsRequestAddress4Answers();
        public static dsRequestAddress4Answers.RequestAddress4AnswersDataTable RequestAddress4AnswersTable = new dsRequestAddress4Answers.RequestAddress4AnswersDataTable();
        public static dsRequestAddress4Answers.RequestAddress4AnswersRow RequestAddress4AnswersRow = RequestAddress4AnswersTable.NewRequestAddress4AnswersRow();

        public static dsRequestAdditionalTarifs RequestAdditionalTarifsDS=new dsRequestAdditionalTarifs();
        public static dsRequestAdditionalTarifs.RequestAdditionalTarifsDataTable RequestAdditionalTarifsTable = new dsRequestAdditionalTarifs.RequestAdditionalTarifsDataTable();
        public static dsRequestAdditionalTarifs.RequestAdditionalTarifsRow RequestAdditionalTarifsRow = RequestAdditionalTarifsTable.NewRequestAdditionalTarifsRow();

        public static dsRequestShippingTarifs RequestShippingTarifsDS=new dsRequestShippingTarifs();
        public static dsRequestShippingTarifs.RequestShippingTarifsDataTable RequestShippingTarifsTable=new dsRequestShippingTarifs.RequestShippingTarifsDataTable();
        public static dsRequestShippingTarifs.RequestShippingTarifsRow RequestShippingTarifsRow = RequestShippingTarifsTable.NewRequestShippingTarifsRow();

        public static dsTbl_SugLettersRequestHistory Tbl_SugLettersRequestHistoryDS=new dsTbl_SugLettersRequestHistory();
        public static dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryDataTable Tbl_SugLettersRequestHistoryTable=new dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryDataTable();
        public static dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow Tbl_SugLettersRequestHistoryRow = Tbl_SugLettersRequestHistoryTable.NewTbl_SugLettersRequestHistoryRow();

        public static dsRequestsTransferTo RequestsTransferToDS = new dsRequestsTransferTo();
        public static dsRequestsTransferTo.RequestsTransferToDataTable RequestsTransferToTable = new dsRequestsTransferTo.RequestsTransferToDataTable();
        public static dsRequestsTransferTo.RequestsTransferToRow RequestsTransferToRow = RequestsTransferToTable.NewRequestsTransferToRow();

        public static dsHospitalVisits HospitalVisitsDS = new dsHospitalVisits();
        public static dsHospitalVisits.HospitalVisitsDataTable HospitalVisitsDataTable = new dsHospitalVisits.HospitalVisitsDataTable();
        public static dsHospitalVisits.HospitalVisitsRow HospitalVisitsRow = HospitalVisitsDataTable.NewHospitalVisitsRow();

        public static dsHospitalVisits.VisitsInUnitsDataTable VisitsInUnitsDataTable = new dsHospitalVisits.VisitsInUnitsDataTable();
        public static dsHospitalVisits.VisitsInUnitsRow VisitsInUnitsRow = VisitsInUnitsDataTable.NewVisitsInUnitsRow();

        public static dsPhysioTherapy PhysioTherapyDS = new dsPhysioTherapy();
        public static dsPhysioTherapy.PhysioTherapyDataTable PhysioTherapyDataTable = new dsPhysioTherapy.PhysioTherapyDataTable();
        public static dsPhysioTherapy.PhysioTherapyRow PhysioTherapyRow = PhysioTherapyDataTable.NewPhysioTherapyRow();

        public static dsPatientClinics PatientClinicsDS = new dsPatientClinics();
        public static dsPatientClinics.PatientClinicsDataTable PatientClinicsDataTable = new dsPatientClinics.PatientClinicsDataTable();
        public static dsPatientClinics.PatientClinicsRow PatientClinicsRow = PatientClinicsDataTable.NewPatientClinicsRow();

        public static dsPatientClinicsCommunity PatientClinicsCommunityDS = new dsPatientClinicsCommunity();
        public static dsPatientClinicsCommunity.PatientClinicsCommunityDataTable PatientClinicsCommunityDataTable = new dsPatientClinicsCommunity.PatientClinicsCommunityDataTable();
        public static dsPatientClinicsCommunity.PatientClinicsCommunityRow PatientClinicsCommunityRow = PatientClinicsCommunityDataTable.NewPatientClinicsCommunityRow();
        

        private dlRequests objRequests;
        private dlRequestsDBMLDataContext objDBML;
        public blRequests()
        {
            objRequests = new dlRequests();
            objDBML = new dlRequestsDBMLDataContext(ConfigurationManager.AppSettings["SqlServer"]);
        }
        #region Request Manage 
        // create new request 
        
        public bool AddRequestToRequestFormTypes(long RequestId, string SessionId)
        {
            return objRequests.AddRequestToRequestFormTypes(RequestId, SessionId);
        }
        public long CreateRequest(dsRequests.RequestsRow tmpRow)
        {
            return objRequests.CreateRequest(tmpRow);
        }
        //update request properites
        public void UpdateRequest(dsRequests.RequestsRow tmpRow, string SessionId)
        {
            objRequests.UpdateRequest(tmpRow, SessionId);
        }
        //get specific request general props 
        public DataSet GetRequestGeneralProperites(long RequestID)
        {
            return objRequests.GetRequestGeneralProperites(RequestID);
        }

        //get specific request general info tab 
        public DataSet GetRequestGeneralInfo(long RequestID)
        {
            return objRequests.GetRequestGeneralInfo(RequestID);
        }
        //get specific request DPT tables
        public DataSet GetRequestGeneralDPTTables(int Mosad,int RequestGroup,long RequestID)
        {
            return objRequests.GetRequestGeneralDPTTables(Mosad, RequestGroup, RequestID);
        }

        //get dropdown list tables
        public DataSet GetRequestGeneralInfoDPTTables(int Mosad,int RequesterGroup,long TZNumber,long RequestID, string SessionId)
        {
            return objRequests.GetRequestGeneralInfoDPTTables(Mosad,RequesterGroup,TZNumber,RequestID, SessionId);
        }

        //get request Search DPT tables
        public DataSet GetRequestSearchDPTTables(int Mosad, int RequestGroup)
        {
            return objRequests.GetRequestSearchDPTTables(Mosad, RequestGroup);
        }

        //get specific request treatment steps
        public DataSet GetRequestTreatSteps(long RequestID)
        {
            return objRequests.GetRequestTreatSteps(RequestID);
        }

        //get other requests for specific request 
        public DataSet GetOtherRequestsForRequest(long RequestID, long TZNumber, int Mosad)
        {
            return objRequests.GetOtherRequestsForRequest(RequestID,TZNumber,Mosad);
        }
        //get other requests for specific request include requirements for print  
        public DataSet GetOtherRequestsWithRequirementsForRequest(long RequestID, long TZNumber)
        {
            return objRequests.GetOtherRequestsWithRequirementsForRequest(RequestID, TZNumber);
        }
        //get specific request status history
        public DataSet GetRequestStatusHistory(long RequestID)
        {
            return objRequests.GetRequestStatusHistory(RequestID);
        }


        public int GetRequesterRowID(int Mosad,int RequesterCode)
        {
           return  objRequests.GetRequesterRowID(Mosad, RequesterCode);
        }

        public void AddRequestStatus(long RequestID, int Status, int ReasonCode, string UpdateUser)
        {
            objRequests.AddRequestStatus(RequestID, Status, ReasonCode, UpdateUser);
        }
        //get list of request by search parameters
        public DataSet GetRequestsList(dsRequestsForSearch.RequestForSearchParamsRow tmpRow)
        {
            return objRequests.GetRequestsList(tmpRow);
        }
        public void GetRequestsListExcel(dsRequestsForSearch.RequestForSearchParamsRow tmpRow,string UserName)
        {
             objRequests.GetRequestsListExcel(tmpRow,UserName);
        }
       
        // create other reciver address to request
        public void CreateAddressToReceiveForRequest(dsRequestAddress4Answers.RequestAddress4AnswersRow tmpRow)
        {
           objRequests.CreateAddressToReceiveForRequest(tmpRow);
        }
        public void UpdateTransferToList(dsRequestsTransferTo.RequestsTransferToDataTable tblResult)
        {
            objRequests.UpdateTransferToList(tblResult);
        }
        public void UpdateRejectComment(long RequestID, string Comment)
        {
            objRequests.UpdateRejectComment(RequestID, Comment);
        }
        #endregion

        public DataSet GetReasonsForRequest(long RequestID)
        {
            return objRequests.GetReasonsForRequest(RequestID);
        }

        public bool SetOnlineFormType(long RequestID,string FormType)
        {
            return objRequests.SetOnlineFormType(RequestID, FormType);
        }
        public DataSet GetOnlineFormType(long RequestID)
        {
            return objRequests.GetOnlineFormType(RequestID);
        }
        public DataSet GetRequestFormTypeCurrentReasons(long RequestID, string SessionID, short FormTypeID)
        {
            return objRequests.GetRequestFormTypeCurrentReasons(RequestID, SessionID, FormTypeID);
        }

        public void SetRequestFormType(long RequestID, string SessionID, short FormTypeID, short FormStatusID, byte Status)
        {
            objRequests.SetRequestFormType(RequestID, SessionID, FormTypeID, FormStatusID, Status);
        }

        public void SetRequestFormTypeStatus(long RequestID, string SessionID, short FormTypeID, short FormStatusID)
        {
            objRequests.SetRequestFormTypeStatus(RequestID, SessionID, FormTypeID, FormStatusID);
        }

        public void SetRequestFormTypeCurrentReasons(long RequestID, string SessionID, short FormTypeID, string ReasonCodes, string Delimiter, byte Status)
        {
            objRequests.SetRequestFormTypeCurrentReasons(RequestID, SessionID, FormTypeID, ReasonCodes, Delimiter, Status);
        }
        public void DeleteAllRequestFormType( string SessionID)
        {
            objRequests.DeleteAllRequestFormType(SessionID);
        }
        
        public void UpdateManualReasonsForRequest(long RequestID, List<int> ManualReasons)
        {
            objRequests.UpdateManualReasonsForRequest(RequestID, ManualReasons);
        }
        public void UpdateRequestStatus(long RequestID, string UserName)
        {
            objRequests.UpdateRequestStatus(RequestID, UserName);
        }
        public void UpdateAccidentWebServiceFlag(long RequestID)
        {
            objRequests.UpdateAccidentWebServiceFlag(RequestID);
        }
        public DataSet GetRequesterListWithDebts(int Mosad, int RequesterGroup)
        {
          return  objRequests.GetRequesterListWithDebts(Mosad,  RequesterGroup);
        }
        #region Request Tarifs manage
        //get additional tarifs for request
        public DataSet GetRequestAdditionalTarifs(long RequestID)
        {
            return objRequests.GetRequestAdditionalTarifs(RequestID);
        }

        //set additional tarifs for request
        public void SetRequestAdditionalTarifs(long RequestID, int TarifCode, decimal TarifPrice)
        {
            objRequests.SetRequestAdditionalTarifs(RequestID, TarifCode, TarifPrice);
        }
        //delete additional tarifs for request
        public void DeleteRequestAdditionalTarifs(long RequestID, int TarifCode)
        {
            objRequests.DeleteRequestAdditionalTarifs(RequestID, TarifCode);
        }
        //get shipping tarifs for request
        public DataSet GetRequestShippingTarifs(long RequestID)
        {
            return objRequests.GetRequestShippingTarifs(RequestID);

        }
        //set additional tarifs for request
        public void AddShippingToRequest(dsRequestShippingTarifs.RequestShippingTarifsRow rowTemp)
        {
            objRequests.AddShippingToRequest(rowTemp);

        }
        //update additional tarifs for request
        public void UpdateShippingToRequest(long RowID, string Comments)
        {
            objRequests.UpdateShippingToRequest(RowID, Comments);
        }
        //get requirement cost totals 
        public DataSet GetRequirementTotalCostsForRequest(long RequestID)
        {
            return objRequests.GetRequirementTotalCostsForRequest(RequestID);
        }

        //update additional tarifs for request
        public int CheckTarifForRequesterGroup(long RequestID, int SystemCode)
        {
            return objRequests.CheckTarifForRequesterGroup(RequestID,SystemCode);
        }
        #endregion
        #region PersonalData Manage

        public DataSet GetPersonDemographyData(long TZNumber)
        {
            return objRequests.GetPersonDemographyData(TZNumber);
        }
        public DataSet GetPersonDemographyDataForRequest(long RequestID)
        {

            return objRequests.GetPersonDemographyDataForRequest(RequestID);
        }
        public void AddPersonToDemographyData(dsDemographyData.DemographyDataRow tmpRow)
        {
            objRequests.AddPersonToDemographyData(tmpRow);
        }
        public void UpdatePersonDemographyData(dsDemographyData.DemographyDataRow tmpRow)
        {
            objRequests.UpdatePersonDemographyData(tmpRow);
        }
        public void ResetPersonAccidents(dsAccidents.AccidentsDataTable tblTemp, long TZNumber)
        {
            objRequests.ResetPersonAccidents(tblTemp, TZNumber);
        }
        public DataSet GetPersonAccidents(long TZNumber)
        {
            return objRequests.GetPersonAccidents(TZNumber);
        }
        public void AddPersonAccident(dsAccidents.AccidentsRow tmpRow)
        {
            objRequests.AddPersonAccident(tmpRow);
        }
        public void UpdatePersonAccident(dsAccidents.AccidentsRow tmpRow)
        {
            objRequests.UpdatePersonAccident(tmpRow);
        }
        public void DeletePersonAccident(int AccidentID)
        {
            objRequests.DeletePersonAccident(AccidentID);
        }
        public void AddToDeathCheckLog(long RequestID, DateTime DeathDate, string UserName)
        {
            objRequests.AddToDeathCheckLog(RequestID, DeathDate, UserName);
        }
        public DataSet GetWSOLDPacientClinicHistory(long TZNumber)
        {
            return objRequests.GetWSOLDPacientClinicHistory(TZNumber);
        }
        #endregion
        #region  request Letters Manage

        public DataSet AddLetterToHistory(dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow tmpRow)
        {
            return objRequests.AddLetterToHistory(tmpRow);
        }
        public DataSet GetLettersHistoryForRequest(long RequestID)
        {
            return objRequests.GetLettersHistoryForRequest(RequestID);
        }
        public DataSet GetLettersHistoryForRequirement(long RequirementID)
        {
            return objRequests.GetLettersHistoryForRequirement(RequirementID);
        }
        public DataSet GetHasLettersHistoryForRequirement(long RequirementID)
        {
            return objRequests.GetHasLettersHistoryForRequirement(RequirementID);
        }
        public DataSet GetLettersHistoryForDTM(int DTMNumber)
        {
            return objRequests.GetLettersHistoryForDTM(DTMNumber);
        }
        public DataSet GetLettersHistoryForDTMNumber(int DTMNumber)
        {
            return objRequests.GetLettersHistoryForDTMNumber(DTMNumber);
        }
        public DataSet GetLetterPropsFromHistory(long LetterRowID)
        {
            return objRequests.GetLetterPropsFromHistory(LetterRowID);
        }
        public DataSet AddUnitReminderLtterToHistory(int ReminderPackNumber, dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow tmpRow)
        {
            return objRequests.AddUnitReminderLtterToHistory(ReminderPackNumber, tmpRow);
        }
        #endregion

        #region  Merukaz Letters Manage

        public DataSet AddMerukazLetterToHistory(dsTbl_SugLettersRequestHistory.Tbl_SugLettersRequestHistoryRow tmpRow, int ItemType)
        {
            return objRequests.AddMerukazLetterToHistory(tmpRow, ItemType);
        }
        public DataSet GetMerukazLettersHistoryForItem(long ItemID, int ItemType)
        {
           return  objRequests.GetMerukazLettersHistoryForItem(ItemID, ItemType);
        }

        public DataSet GetMerukazLetterPropsFromHistory(long LetterRowID)
        {
            return objRequests.GetMerukazLetterPropsFromHistory(LetterRowID);
        }

        public DataSet GetResonsForLetter(long RequestID)
        {
            return objRequests.GetResonsForLetter(RequestID);
        }

        public DataSet GetPaymentTypesForLetter(long RequestID,int Mosad)
        {
            return objRequests.GetPaymentTypesForLetter(RequestID,Mosad);
        }
        public DataSet GetPaymentTypesForLetterDTM(long DTMCode)
        {
            return objRequests.GetPaymentTypesForLetterDTM(DTMCode);
        }
        public DataSet GetPaymentTypesForLetterpayRemind(long PayReminderMerukazid)
        {
            return objRequests.GetPaymentTypesForLetterpayRemind(PayReminderMerukazid);
        }
        #endregion


        public void DeleteRequest(long RequestID, int DeleteReason, string UserName)
        {
            objRequests.DeleteRequest(RequestID, DeleteReason, UserName);
        }

        public bool IsRequestWithFormTypes(long RequestID, string SessionID)
        {
            return objRequests.IsRequestWithFormTypes(RequestID, SessionID) > 0;
        }

        public bool IsRequestFormTypeWithoutStatus(long RequestID, string SessionID)
        {
            return objRequests.IsRequestFormTypeWithoutStatus(RequestID, SessionID) > 0;
        }

        public bool IsRequestFormTypeWithoutReasons(long RequestID, string SessionID)
        {
            return objRequests.IsRequestFormTypeWithoutReasons(RequestID, SessionID) > 0;
        }
        
        public void SetRequestIdToFormTypes(long RequestID, string SessionID, byte Status, byte NewRequest)
        {
            objRequests.SetRequestIdToFormTypes(RequestID, SessionID, Status, NewRequest);
        }

        public void SetRequestCurrentReasons(long requestID, string selectedReasons, string delimiter, short itemType, long historyRowID)
        {                        
            objRequests.SetRequestCurrentReasons(requestID, selectedReasons, delimiter, itemType, historyRowID);
        }

        public DataSet GetRequestRequirementsForUrgency(long requestID, short urgency)
        {
            dlRequests objdlRequests = new dlRequests();
            return objdlRequests.GetRequestRequirementsForUrgency(requestID, urgency);
        }

        public void UpdateRequestRequirementsUrgency(long RequirementID, int Urgency, DateTime ReceiveDate, int DaysToReceive, decimal UrgenTaarifPref, decimal NewUrgenTaarifPref)
        {
            dlRequests objdlRequests = new dlRequests();
            objdlRequests.UpdateRequestRequirementsUrgency(RequirementID, Urgency, ReceiveDate, DaysToReceive, UrgenTaarifPref, NewUrgenTaarifPref);
        }

        public DataSet GetRequestStatusReasons(int RequestStatus)
        {
            return objRequests.GetRequestStatusReasons(RequestStatus);
        }

        public DataSet CheckRequestHasRequirements(long RequestID)
        {
            return objRequests.CheckRequestHasRequirements(RequestID);
        }

        #region Deleted Vasars Manage
        public DataSet GetPatientDataForVasar(string FullTZNumber)
        {
            return objRequests.GetPatientDataForVasar(FullTZNumber);
        }
        public void DeleteVasarForRequest(long RequestID, string UserName, int isDeleted)
        {
            objRequests.DeleteVasarForRequest(RequestID, UserName, isDeleted); 
        }
        public int CheckVasarDeletedForRequest(long RequestID)
        {
            DataTable tblResult = objRequests.CheckVasarDeletedForRequest(RequestID).Tables[0];
            if (tblResult.Rows.Count == 0)   // first time check
                return 0;
            else if (tblResult.Rows[0]["isVasarDeleted"].ToString().Equals("1"))
                return 1;    //   deleted
            else return 2; //  confirmed as not deleted by user 

        }
        #endregion        

        public void UpdateEndTreatmentComment(long RequestID, string Comment)
        {
            objRequests.UpdateEndTreatmentComment(RequestID, Comment);
        }
        public void UpdatePsycRestrictionRequestStatus(long RequestID, int isPsycRestriction, string UserName)
        {
            objDBML.spUpdatePsycRestrictionRequestStatus(RequestID,(byte)isPsycRestriction, UserName);
        }

        public void UpdateReceiveDataConfirm(long RequestID, string Comment, int PagesQty)
        {
            objRequests.UpdateReceiveDataConfirm(RequestID, Comment,PagesQty);
        }
    }
}
