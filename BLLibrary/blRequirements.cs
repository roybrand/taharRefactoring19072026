using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using DALLibrary.DataSets;
using System.Data;
using System.Configuration;
using System.Threading.Tasks;

namespace BLLibrary
{
    public class blRequirements
    {

        public static dsRequirements RequirementsDS = new dsRequirements();
        public static dsRequirements.RequirementsDataTable RequirementsTable = new dsRequirements.RequirementsDataTable();
        public static dsRequirements.RequirementsRow RequirementsRow = RequirementsTable.NewRequirementsRow();

        public static dsRequirements.RequirementsAdditionalFieldsDataTable RequirementsAdditionalFieldsTable = new dsRequirements.RequirementsAdditionalFieldsDataTable();
        public static dsRequirements.RequirementsAdditionalFieldsRow RequirementsAdditionalFieldsRow = RequirementsAdditionalFieldsTable.NewRequirementsAdditionalFieldsRow();

        public static dsRequirementSteps RequirementsStepsDS = new dsRequirementSteps();
        public static dsRequirementSteps.RequirementStepsDataTable RequirementsStepsTable = new dsRequirementSteps.RequirementStepsDataTable();
        public static dsRequirementSteps.RequirementStepsRow RequirementsStepsRow = RequirementsStepsTable.NewRequirementStepsRow();

        public static dsRequirementAdditionalTarifs RequirementAdditionalTarifsDS = new dsRequirementAdditionalTarifs();
        public static dsRequirementAdditionalTarifs.RequirementAdditionalTarifsDataTable RequirementAdditionalTarifsTable = new dsRequirementAdditionalTarifs.RequirementAdditionalTarifsDataTable();
        public static dsRequirementAdditionalTarifs.RequirementAdditionalTarifsRow RequirementAdditionalTarifsRow = RequirementAdditionalTarifsTable.NewRequirementAdditionalTarifsRow();

        public static dsRequirementsPayments RequirementPaymentsDS = new dsRequirementsPayments();
        public static dsRequirementsPayments.RequirementsPaymentsDataTable RequirementsPaymentsDataTable = new dsRequirementsPayments.RequirementsPaymentsDataTable();
        public static dsRequirementsPayments.RequirementsPaymentsRow RequirementsPaymentsRow = RequirementsPaymentsDataTable.NewRequirementsPaymentsRow();

        public static dsDTMPayments DTMPaymentsDS = new dsDTMPayments();
        public static dsDTMPayments.DTMPaymentsDataTable DTMPaymentsDataTable = new dsDTMPayments.DTMPaymentsDataTable();
        public static dsDTMPayments.DTMPaymentsRow DTMPaymentsRow = DTMPaymentsDataTable.NewDTMPaymentsRow();

        public static dsRequirementForSearch RequestsForSearchDS = new dsRequirementForSearch();
        public static dsRequirementForSearch.RequirementForSearchParamsDataTable RequirementsForSearchTable = new dsRequirementForSearch.RequirementForSearchParamsDataTable();
        public static dsRequirementForSearch.RequirementForSearchParamsRow RequirementsForSearchRow = RequirementsForSearchTable.NewRequirementForSearchParamsRow();

        public static dsClinicsSeferNet ClinicsSeferNetDS = new dsClinicsSeferNet();
        public static dsClinicsSeferNet.ClinicsDataTable ClinicsDataTable = new dsClinicsSeferNet.ClinicsDataTable();
        public static dsClinicsSeferNet.ClinicsRow ClinicsRow = ClinicsDataTable.NewClinicsRow();



        private dlRequirements objRequirements;
        private dlRequirementsDBMLDataContext objDBML;
        public blRequirements()
        {
            objRequirements = new dlRequirements();
            objDBML = new dlRequirementsDBMLDataContext(ConfigurationManager.AppSettings["SqlServer"]);
        }

        // create new Requirement 
        public long CreateRequirement(dsRequirements.RequirementsRow tmpRow,long OrderRowID)
        {
            return objRequirements.CreateRequirement(tmpRow, OrderRowID);
        }

        public void CreateRequirementAdditionalFields(dsRequirements.RequirementsAdditionalFieldsRow tmpRow)
        {
            objRequirements.CreateRequirementAdditionalFields(tmpRow);            
        }

        public bool UpdatePdfStatusByRequirmentid(long RequirementID,byte PDFStatus)
        {
            return objRequirements.UpdatePdfStatusByRequirmentid(RequirementID, PDFStatus);
        }

        //update Requirement properites
        public void UpdateRequirement(dsRequirements.RequirementsRow tmpRow)
        {
            objRequirements.UpdateRequirement(tmpRow);
        }

        public void UpdateRequirementAdditionalFields(dsRequirements.RequirementsAdditionalFieldsRow tmpRow)
        {
            objRequirements.UpdateRequirementAdditionalFields(tmpRow);
        }

        public void LogicalDeleteRequirementAdditionalFields(dsRequirements.RequirementsAdditionalFieldsRow tmpRow, string UpdateUser)
        {
            objRequirements.LogicalDeleteRequirementAdditionalFields(tmpRow, UpdateUser);
        }

        //update Requirement TAARIF properites
        public void UpdateRequirementTaarif(dsRequirements.RequirementsRow tmpRow)
        {
            objRequirements.UpdateRequirementTaarif(tmpRow);
        }
       
        //get specific Requirement general props 
        public DataSet GetRequirementGeneralProperites(long RequirementID,long RequestID)
        {
            return objRequirements.GetRequirementGeneralProperites(RequirementID,RequestID);
        }
        
        //get specific Requirement status history
        public DataSet GetRequirementStatusHistory(long RequirementID)
        {
            return objRequirements.GetRequirementStatusHistory(RequirementID);
        }
        //get list of Requirement by search parameters
        public DataSet GetRequirementsListForRequest(long RequestID)
        {
            return objRequirements.GetRequirementsListForRequest(RequestID);
        }

        //build list of Requirements for Excel
        public void BuildRequirementsListForRequestExcel(long RequestID, string UserName)
        {
            objRequirements.BuildRequirementsListForRequestExcel(RequestID,UserName);
        }

        //get list of Requirement for threatment steps
        public DataSet GetRequirementsListForRequestSteps(long RequestID)
        {
            return objRequirements.GetRequirementsListForRequestSteps(RequestID);

        }

        public bool ChangeRequirmentInnerstatusByRequirmentId(long RequirementID)
        {
            dlRequirements objRequirements = new dlRequirements();
            return objRequirements.ChangeRequirmentInnerstatusByRequirmentId(RequirementID);
        }
        //get specific requirement DPT tables
        public DataSet GetRequirementGeneralDPTTables(int Mosad,int ZakautCode,long RequestID,long RequirementID)
        {
            return objRequirements.GetRequirementGeneralDPTTables(Mosad, ZakautCode, RequestID, RequirementID);
        }
        //get list of Requirement by search parameters
        public DataSet GetRequirementsStatusHistoryForRequest(long RequestID)
        {
            return objRequirements.GetRequirementsStatusHistoryForRequest(RequestID);

        }
        //get list of Requirement sons by search parameters
        public DataSet GetRequirementsSonsStatusHistory(long RequirementFatherID)
        {
            return objRequirements.GetRequirementsSonsStatusHistory(RequirementFatherID);

        }
        //get additional tarifs for requirement
        public DataSet GetRequirementAddiotnalTarifs(long RequirementID, long RequestID)
        {
            return objRequirements.GetRequirementAddiotnalTarifs(RequirementID, RequestID);

        }
        //set additional tarifs for requirement
        public DataSet SetRequirementAddiotnalTarifs(long RequirementID,dsRequirementAdditionalTarifs.RequirementAdditionalTarifsDataTable tblTemp)
        {
            return objRequirements.SetRequirementAddiotnalTarifs(RequirementID, tblTemp);

        }

        public void UpdateRequestedFileTypes(long RequirementID, string FileList, bool isBLOrder)
        {
            char[] delimiter = new char[1] { ',' };
            objRequirements.UpdateRequestedFileTypes(RequirementID, FileList.Split(delimiter),isBLOrder);
        }
        public void CreateRequirementsFromPhysioTherapy(long RequestID, string UnitsList, string UserName, string FromDate, string ToDate, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType,string MosdotLst,long CurrentOrderRowID)
        {
           char [] delimiter=new char[1]{','};
           objRequirements.CreateRequirementsFromPhysioTherapy(RequestID, UnitsList.Split(delimiter), UserName, FromDate, ToDate, RecieveDate, DaysToRecieve, UrgenTaarifPref, UrgenType, MosdotLst.Split(delimiter), CurrentOrderRowID);
        }

        public int[] CreateRequirementsFromFileLOcations(long RequestID, DataTable FileLocations, string UserName,int MosadMF)
        {
            return objRequirements.CreateRequirementsFromFileLOcations(RequestID, FileLocations, UserName, MosadMF);

        }

        public void CreateRequirementsFromCommunityVisits(long RequestID, DataTable UnitVisits, string UserName, string FromDate, string Todate, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType,int RowIndex,long OrderRowID)
        {
            objRequirements.CreateRequirementsFromCommunityVisits(RequestID, UnitVisits, UserName, FromDate, Todate, RecieveDate, DaysToRecieve, UrgenTaarifPref, UrgenType, RowIndex,OrderRowID);
        }

        public int GetStatusByInnerStatus(byte InnerStatus)
        {
            return objRequirements.GetStatusByInnerStatus(InnerStatus);
        }

        public void DeleteRequirementsFromTable(long RequirementID, int Mosad, string UpdateUser, bool IsLogicalDelete)
        {
            objDBML.spDeleteRequirementsFromTable(RequirementID, Mosad, UpdateUser, IsLogicalDelete);
        }

        // Delete Requirement Logically
        public void SetDeleteStatusToRequirement(long RequirementId, short DeleteReasonCode, short StatusCode)
        {
            objDBML.spSetDeleteStatusToRequirement(RequirementId, DeleteReasonCode, StatusCode);
        }

        public long RequirementCopyExist(long RequirementID,string UpdateUser)
        {
            return objRequirements.RequirementCopyExist(RequirementID, UpdateUser);
        }
        #region Requirement Steps
        //get list of steps for Requirement 
        public DataSet GetRequirementsSteps(long RequirementID, long RequestID)
        {
            return objRequirements.GetRequirementsSteps(RequirementID, RequestID);
        }
        //get list of steps for all Requirements for request
        public DataSet GetRequirementsStepsForRequest(long RequestID)
        {
            return objRequirements.GetRequirementsStepsForRequest(RequestID);

        }
        //delete step in requirement
        public void DeleteRequirementsStep(long StepID)
        {
            objRequirements.DeleteRequirementsStep(StepID);
        }
        //add new  step in requirement
        public void AddRequirementsStep(dsRequirementSteps.RequirementStepsRow tmpRow, long RequestID)
        {
            objRequirements.AddRequirementsStep(tmpRow,RequestID);
        }
        //update   step in requirement
        public void UpdateRequirementsStep(dsRequirementSteps.RequirementStepsRow tmpRow)
        {
            objRequirements.UpdateRequirementsStep(tmpRow);
        }
        #endregion

        public DataSet GetInnerStatusesForRequirement(long RequirementID, string HospitalOrMahoz)
        {
            return objRequirements.GetInnerStatusesForRequirement(RequirementID, HospitalOrMahoz);
        }

        //update inner status for requirement
        public void UpdateRequirementInnerStatus(long RequirementID, int InnerStatus, string Username)
        {
            objRequirements.UpdateRequirementInnerStatus(RequirementID, InnerStatus, Username);
        }
      
        public DataSet GetRequirementsSearchDPTTables(int Mosad,int InnerStatus)
        {
            return objRequirements.GetRequirementsSearchDPTTables(Mosad,InnerStatus);
        }
        public void UpdateRejectComment(long RequirementID, string Comment)
        {
            objRequirements.UpdateRejectComment(RequirementID, Comment);
        }
        public DataSet GetRequirementDefaultValues(int Mosad, int SystemCode)
        {
            return objRequirements.GetRequirementDefaultValues(Mosad, SystemCode);
        }
        public void ChangeRequirementListStatus(string RequirementXML, int innerStatus, string UserName)
        {
            objDBML.spChangeRequirementListStatus(RequirementXML, innerStatus, UserName);
        }

        public DataSet GetRequirementInnerStatAutoChange(string HospitalOrMahoz)
        {
            return objRequirements.GetRequirementInnerStatAutoChange(HospitalOrMahoz);
        }

        public void UpdateDTMCloseStatus(int CloseStatus, int ToinnerStatus, string UserName,int DTmCode)
        {
            objDBML.spUpdateDTMCloseStatus( UserName,CloseStatus, ToinnerStatus,DTmCode);
        }

        public int GetLastDTMNumberForRequest(long RequestID)
        {
            return objRequirements.GetLastDTMNumberForRequest(RequestID);
        }
        #region Nipuk Merukaz
        public DataSet GetRequirementsForNipukMerukaz(int UnitCode, int InnerStatus)
        {
            return objRequirements.GetRequirementsForNipukMerukaz(UnitCode, InnerStatus);
        }
        public void BuildRequirementsForNipukMerukazExcel(int UnitCode, int InnerStatus, string UserName)
        {
            objRequirements.BuildRequirementsForNipukMerukazExcel(UnitCode, InnerStatus,UserName);
        }
        public long CreateRequirementsNipukMerukaz(int MosadCode, string UserName, string RequirementsIncludedXML, string RequirementsExcludedXML,int UnitCode,int DeliveryType)
        {
            return objRequirements.CreateRequirementsNipukMerukaz(MosadCode, UserName, RequirementsIncludedXML, RequirementsExcludedXML, UnitCode, DeliveryType);
        }
        public DataSet GetRequirementsFromNipukMerukaz(long RequirementMerukazID)
        {

            return objRequirements.GetRequirementsFromNipukMerukaz(RequirementMerukazID);
        }

        public DataSet GetUnitsNipukMerukaz(int MosadCode)
        {
            return objRequirements.GetUnitsNipukMerukaz(MosadCode);
        }
        public DataSet GetNipukMerukazOrdersForUnit(int UnitCode)
        {
            return objRequirements.GetNipukMerukazOrdersForUnit(UnitCode);
        }
        #endregion

        #region Reminders for requirements
        public DataSet GetRemindersForRequestandUnit(long RequestID, int UnitCode)
        {
            return objRequirements.GetRemindersForRequestandUnit(RequestID, UnitCode);
        }
        public DataSet GetRequirementsForReminder(long RequestID, int UnitCode)
        {
            return objRequirements.GetRequirementsForReminder(RequestID, UnitCode);
        }
        public DataSet GetDeliveryTypesForReminder()
        {
            return objRequirements.GetDeliveryTypesForReminder();
        }
        public int CreateReminders(string UserName, string RequirementsIncludedXML)
        {
            return objRequirements.CreateReminders(UserName, RequirementsIncludedXML);
        }
        public DataSet GetRequirementsFromRequirementReminders(int ReminderPackNumber)
        {
            return objRequirements.GetRequirementsFromRequirementReminders(ReminderPackNumber);
        }
        public DataSet GetRequirementsForOrder(long RequestID)
        {
            return objRequirements.GetRequirementsForOrder(RequestID);
        }
        public DataSet GetRequirementsRemindersDPTTables(int Mosad, byte isForMerukazOrder)
        {

            return objRequirements.GetRequirementsRemindersDPTTables(Mosad, isForMerukazOrder);
        }
        public DataSet GetRequirementsForReminderMerukaz(int UnitCode, bool isForMerukazOrders)
        {

            return objRequirements.GetRequirementsForReminderMerukaz(UnitCode, isForMerukazOrders);
        }
        public long CreateRequirementsReminderMerukaz(int MosadCode, string UserName, string RequirementsIncludedXML, int UnitCode, int DeliveryType,string Comments)
        {
            return objRequirements.CreateRequirementsReminderMerukaz(MosadCode, UserName, RequirementsIncludedXML, UnitCode, DeliveryType, Comments);
        }
        public DataSet GetRequirementsFromRequirementReminderMerukaz(int ReminderID)
        {
            return objRequirements.GetRequirementsFromRequirementReminderMerukaz(ReminderID);
        }
        public DataSet GetRequestersForPaymentReminder(int MosadCode,byte isDTMs,int RequesterGroup)
        {

            return objRequirements.GetRequestersForPaymentReminder(MosadCode, isDTMs, RequesterGroup);
        }
        public DataSet GetPacientsForPrivetRequesterPaymentReminder(int MosadCode, int RequesterRowID)
        {
            return objRequirements.GetPacientsForPrivetRequesterPaymentReminder(MosadCode, RequesterRowID);

        }
        public DataSet GetRequesterREquirementsForPaymentReminder(int RequesterRowID, int MosadCode, long TZNumber,byte isDTMs,int PayRequesterID,int RequesterGroup)
        {

            return objRequirements.GetRequesterREquirementsForPaymentReminder(RequesterRowID, MosadCode, TZNumber, isDTMs, PayRequesterID, RequesterGroup);

        }
        public DataSet GetPayRequestersForMainRequesterPaymentReminder(int MosadCode, int RequesterRowID)
        {
            return objRequirements.GetPayRequestersForMainRequesterPaymentReminder(MosadCode, RequesterRowID);
        }
        #endregion

        #region PaymentRequrements

        public DataSet GetRequirementsForPaymentSingle(long RequestID,int Mosad,string UserName)
        {
            return objRequirements.GetRequirementsForPaymentSingle(RequestID, Mosad, UserName);
        }

        public DataSet GetRequirementsForPaymentSingleHosp(long RequestID, int Mosad, string UserName)
        {
            return objRequirements.GetRequirementsForPaymentSingleHosp(RequestID, Mosad, UserName);
        }
        public DataSet GetRequirementsForDTMPaymentHosp(long RequestID, int Mosad, string UserName)
        {
            return objRequirements.GetRequirementsForDTMPaymentHosp(RequestID, Mosad, UserName);
        }
        
        public DataSet GetRequirementsForPaymentRequester(int RequesterRowID, int Mosad)
        {
            return objRequirements.GetRequirementsForPaymentRequester(RequesterRowID, Mosad);
        }
        public void AddPayment(dsRequirementsPayments.RequirementsPaymentsRow tmpRow, bool isFinish, int NewInnerStatus)
        {
            objRequirements.AddPayment(tmpRow,isFinish, NewInnerStatus);
        }
        public DataSet GetPaymentsForRequirement(long RequirementID)
        {
            return objRequirements.GetPaymentsForRequirement(RequirementID);
        }
        //get list of Requirement for discount managemnent
        public DataSet GetRequirementsListForDiscount(long RequestID, int isChangeCheckedRequirements)
        {
            return objRequirements.GetRequirementsListForDiscount(RequestID,isChangeCheckedRequirements);

        }
        //set Requirement for discount payment
        public void SetRequirementDiscountPayment(long RequirementID, int isChecked)
        {
             objRequirements.SetRequirementDiscountPayment(RequirementID, isChecked);

        }
        //update Requirement for discount payment
        public void UpdateRequirementsTaarifForRequest(long RequestID)
        {
            objRequirements.UpdateRequirementsTaarifForRequest(RequestID);
        }
        public void AddPaymentbyRequestLevel(dsRequirementsPayments.RequirementsPaymentsRow tmpRow)
        {

            objRequirements.AddPaymentbyRequestLevel(tmpRow);
        }
        public DataSet GetRequirementsListForPaymentByRequestID(long RequestID)
        {
            return objRequirements.GetRequirementsListForPaymentByRequestID(RequestID);
        }
        public void CreatePaymentForRequest(int MosadCode, string UserName, string RequirementIncludedXML, long RequestID)
        {
            objRequirements.CreatePaymentForRequest(MosadCode, UserName, RequirementIncludedXML, RequestID);
        }
        public DataSet GetRequirementsForPaymentReminder(int PayReminderMerukazID,int Mosad)
        {
            return objRequirements.GetRequirementsForPaymentReminder(PayReminderMerukazID,Mosad);
        }
        public void UpdatePaymentKabala(int PaymentRowID, string ClinicBill, string UserName)
        {
            objRequirements.UpdatePaymentKabala(PaymentRowID, ClinicBill,UserName);
        }

        public void UpdateRequirementDiscount(long RequirementID, int Discount, string UserName)
        {
            objDBML.spUpdateRequirementDiscount(RequirementID, Discount, UserName);
        }

        public DataSet GetRequirementsForPaymentReminderHosp(int PayReminderMerukazID, int Mosad)
        {
            return objRequirements.GetRequirementsForPaymentReminderHosp(PayReminderMerukazID, Mosad);
        }
        public DataSet GetRequirementsWaitgForFiles(long RequestID)
        {
            return objRequirements.GetRequirementsWaitgForFiles(RequestID);
        }

        public DataSet GetRequirementsForPaymentID( int Mosad, long PaymentID)
        {
            return objRequirements.GetRequirementsForPaymentID( Mosad, PaymentID);
        }
        #endregion

        #region DTM Managment
        //get list of Requirement by DTM
        public DataSet GetRequirementsListForDTM(long DTMCode)
        {
           return objRequirements.GetRequirementsListForDTM(DTMCode);
        }
        public DataSet GetRequirementsListLogForDTM(long DTMCode)
        {
            return objRequirements.GetRequirementsListLogForDTM(DTMCode);
        }
        public DataSet GetRequirementsListForDTMHosp(long DTMCode)
        {
            return objRequirements.GetRequirementsListForDTMHosp(DTMCode);
        }
        public DataSet GetDTMForRequester(int RequesterRowID, int Status, string SearchValue, int SearchType, int MosadCode, int DateType, DateTime FromDate, DateTime ToDate, int SumType, decimal SumFrom, decimal SumTo, int PaymentSug, int RequesterGroup,int ReportType)
        {
            return objRequirements.GetDTMForRequester(RequesterRowID, Status, SearchValue, SearchType, MosadCode, DateType, FromDate, ToDate, SumType, SumFrom, SumTo, PaymentSug, RequesterGroup,ReportType);
        }
        public DataSet GetDTMForRequesterForExcel(int RequesterRowID, int Status, string SearchValue, int SearchType, int MosadCode, int DateType, DateTime FromDate, DateTime ToDate, int SumType, decimal SumFrom, decimal SumTo, int PaymentSug, int RequesterGroup, int ReportType,string UserName)
        {
            return objRequirements.GetDTMForRequesterForExcel(RequesterRowID, Status, SearchValue, SearchType, MosadCode, DateType, FromDate, ToDate, SumType, SumFrom, SumTo, PaymentSug, RequesterGroup, ReportType,UserName);
        }
        
        //public void CreatePaymentForDTMMerukaz(int MosadCode, string UserName, string DTMIncludedXML, long DTMIDForPayment)
        //{
        //    objRequirements.CreatePaymentForDTMMerukaz(MosadCode, UserName, DTMIncludedXML, DTMIDForPayment);
        //}
        public void CreatePaymentForDTMMerukaz(int MosadCode, string UserName, DataTable DTMIncludedXML, long DTMIDForPayment)
        {
            Parallel.For(0, DTMIncludedXML.Rows.Count, i =>
              {
                  dlRequirements objReq=new dlRequirements();
                  objReq.CreatePaymentForDTMMerukaz(MosadCode, UserName, long.Parse(DTMIncludedXML.Rows[i]["DTMCode"].ToString()), DTMIDForPayment);
              });
        }
        public DataSet GetRequesterREquirementsForNewDTM(int RequesterRowID,int MosadCode,  int InnerStatus)
        {

            return objRequirements.GetRequesterREquirementsForNewDTM(RequesterRowID,MosadCode, InnerStatus);


        }
        public DataSet GetRequestersForNewDTM(int MosadCode)
        {

            return objRequirements.GetRequestersForNewDTM(MosadCode);

        }
        public int CreateDTM(int MosadCode, string UserName, string RequirementsIncludedXML, int RequesterRowID, int PaymentType)
        {
            return objRequirements.CreateDTM(MosadCode, UserName, RequirementsIncludedXML, RequesterRowID,PaymentType);
        }
        public DataSet GetDTMStatusesByRequester(int MosadCode, int RequesterRowID)
        {

            return objRequirements.GetDTMStatusesByRequester(MosadCode, RequesterRowID);
        }
        public DataSet GetDTMRequesterByStatuses(int MosadCode, int StatusCode)
        {

            return objRequirements.GetDTMRequesterByStatuses(MosadCode, StatusCode);
        }
        //get dropdown list tables
        public DataSet GetDTMGeneralDPTTables()
        {
            return objRequirements.GetDTMGeneralDPTTables();
        }

        public void AddDTMPayment(dsDTMPayments.DTMPaymentsRow tmpRow)
        {
            objRequirements.AddDTMPayment(tmpRow);
        }

        public void CreatePaymentForSingleDTM(int MosadCode, string UserName, string RequirementIncludedXML, long DTMIDForPayment)
        {
            objRequirements.CreatePaymentForSingleDTM(MosadCode,  UserName,  RequirementIncludedXML,  DTMIDForPayment);
        }
        public long CreatePayReminderMerukaz(int MosadCode, string UserName, string RequirementsIncludedXML)
        {
            return objRequirements.CreatePayReminderMerukaz(MosadCode, UserName, RequirementsIncludedXML);
        }

        public void ChangeDTMStatus(int DTmCode,int Status,string UserName)
        {
            objRequirements.ChangeDTMStatus(DTmCode, Status, UserName);
        }
        public DataSet GetRequirementsForPayReminderMerukaz(long PayReminderID)
        {
            return objRequirements.GetRequirementsForPayReminderMerukaz(PayReminderID);
        }
        public DataSet GetInnerStatusesByRequesterForNewDTM(int MosadCode, int RequesterID)
        {

            return objRequirements.GetInnerStatusesByRequesterForNewDTM(MosadCode, RequesterID);

        }
        public void ChangeStatusRequirementsForDTM(int MosadCode, string UserName, string RequirementsIncludedXML, int RequesterRowID, int NewInnerStatus)
        {
            objRequirements.ChangeStatusRequirementsForDTM(MosadCode,  UserName,  RequirementsIncludedXML,  RequesterRowID,  NewInnerStatus);
        }
        public DataSet GetRequestersForDTMPayments(int MosadCode)
        {


            return objRequirements.GetRequestersForDTMPayments(MosadCode);

        }
        public DataSet GetRequesterPaymentsForDTM(int RequesterRowID, int MosadCode, string ClinicBill)
        {
            return objRequirements.GetRequesterPaymentsForDTM(RequesterRowID, MosadCode, ClinicBill);

        }

        public void UpdateClinicBillInPayments(int RequesterRowID, int MosadCode, string ClinicBill, string PaymentsIncludedXML)
        {
            objDBML.spUpdateClinicBillInPayments(MosadCode,PaymentsIncludedXML,RequesterRowID,ClinicBill);

        }
        public void DTMCancelingWithReason(int DTmCode, short CancelReason, string CancelComments, string userName)
        {
            objDBML.spDTMCancelingWithReason(DTmCode, CancelReason, CancelComments, userName);

        }
        //get specific dtm dpt tables 
        public DataSet GetDTMSearchDPTTables(int Mosad, int RequesterGroup)
        {
            return objRequirements.GetDTMSearchDPTTables(Mosad, RequesterGroup);
        }
        public void DTmResetisChangedFlag(int DTmCode)
        {
            objDBML.spDTmResetisChangedFlag(DTmCode);

        }
        public DataSet GetDTMPayments(int DTMCode)
        {

            return objRequirements.GetDTMPayments(DTMCode);

        }
        public DataSet GetCreatorsDTMForRequester(int RequesterRowID, int MosadCode, int InnerStatus)
        {
            return objRequirements.GetCreatorsDTMForRequester(RequesterRowID,  MosadCode,  InnerStatus);
        }

        public void UpdateClinicBillInDTMPayments(int DTMNumber, string ClinicBill, string UserName)
        {
            objRequirements.UpdateClinicBillInDTMPayments(DTMNumber, ClinicBill, UserName);
        }
        public DataSet GetGetRequestersDebtReport(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow)
        {
            return objRequirements.GetGetRequestersDebtReport(tmpRow);
        }

        public void UpdateDTMGeneralComments(int PayRequirementID,string Comment)
        {
             objDBML.spUpdateDTMGeneralComments(PayRequirementID, Comment);
        }
        public void UpdateDTMTotal(int DTMCode, string UserName)
        {
            objDBML.spUpdateDTMTotal(DTMCode, UserName);

        }
        public long GetFirstRequestIDbyDTM(long DTMCode)
        {
            return objRequirements.GetFirstRequestIDbyDTM(DTMCode);
        }
        
        #endregion

        #region Birth Data Manage

        public DataSet GetBirthData(long RequirementID)
        {

            return objRequirements.GetBirthData(RequirementID);
        }

        public void CreateRequirementsFromBirthDayLetter(long RequestID, string TZList, string UserName, int UnitCode, long TZMain, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {
            char[] delimiter = new char[1] { ',' };
            objRequirements.CreateRequirementsFromBirthDayLetter(RequestID, TZList.Split(delimiter), UserName, UnitCode, TZMain,  RecieveDate,  DaysToRecieve,  UrgenTaarifPref,  UrgenType);
        }

        public void UpdateBirthDateLetter(long RequirementID, string BithDate, string BirthTime, decimal Weight, decimal Height)
        { 
            objRequirements.UpdateBirthDateLetter(RequirementID,  BithDate,  BirthTime,  Weight,  Height);
        }
        #endregion

        //get specific request general props 
        public DataSet GetRequirementSearchDPTTables(int Mosad, int RequesterGroup)
        {
            return objRequirements.GetRequirementSearchDPTTables(Mosad, RequesterGroup);
        }
        public DataSet GetRequirementList(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow, int GeneralMosad, int IsLogicalMosad)
        {
            return objRequirements.GetRequirementList(tmpRow,  GeneralMosad,  IsLogicalMosad);
        }
        public int GetRequirementListExcel(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow, int GeneralMosad, int IsLogicalMosad,string UserName)
        {
           return objRequirements.GetRequirementListExcel(tmpRow, GeneralMosad, IsLogicalMosad,UserName);
        }
        
        public DataSet GetRequirementsForMashhabat(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow)
        {
            return objRequirements.GetRequirementsForMashhabat(tmpRow);
        }
        public void GetRequirementsForMashhabatExcel(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow, string UserName)
        {
            objRequirements.GetRequirementsForMashhabatExcel(tmpRow, UserName);
        }
        public int GetStatusByInnerStatus(int InnerStatus)
        {
            return objRequirements.GetStatusByInnerStatus(InnerStatus);
        }

        public DataSet GetClinicsForDoctor(int DoctorLicense, int Mosad)
        {
            return objRequirements.GetClinicsForDoctor(DoctorLicense, Mosad);
        }


        public void CreateRequirementsFromHospitalVisits(int MosadCode, string UserName, string VisitsXML, string UnitsXML, long RequestID, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {
            objRequirements.CreateRequirementsFromHospitalVisits(MosadCode, UserName, VisitsXML, UnitsXML, RequestID, RecieveDate, DaysToRecieve, UrgenTaarifPref,UrgenType);

        }

        public void CreateRequirementsForFullHospitalVisits(int MosadCode, string UserName, string VisitsXML, long RequestID, int SystemCode, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {
            objRequirements.CreateRequirementsForFullHospitalVisits(MosadCode, UserName, VisitsXML, RequestID, SystemCode,  RecieveDate,  DaysToRecieve,  UrgenTaarifPref,UrgenType);

        }
        public int CheckTaarifForHospitals(int SystemCode, long RequestID, int TaarifCode, long RequirementID)
        {
            DataTable tblResult = objRequirements.CheckTaarifForHospitals(SystemCode, RequestID, TaarifCode,  RequirementID).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["TaarifCode"].ToString());
            else
                return 0;
        }
        public DataSet GetTaarifCostHistory(long RequirementID)
        {
            return objRequirements.GetTaarifCostHistory(RequirementID);
        }
        public void UpdateTaarifCostInRequirement(long RequirementID,decimal TaarifCost,string UserName)
        {
            objDBML.spUpdateTaarifCostInRequirement(RequirementID,TaarifCost,UserName);
        }
        public void UpdateManualDiscount(long RequirementID, decimal DiscountSum, decimal DiscountPercent, short DiscountReason,string UserName)
        {
            objDBML.spUpdateManualDiscount(RequirementID, DiscountSum,DiscountPercent, DiscountReason,UserName);
        }
        public long CreateRequirementsForLetterHospitalVisits(int MosadCode, string UserName, string FromDateSearch, string ToDateSearch, long RequestID,  DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
        {

            DataTable tblResult = objRequirements.CreateRequirementsForLetterHospitalVisits(MosadCode, UserName, FromDateSearch, ToDateSearch, RequestID, RecieveDate, DaysToRecieve, UrgenTaarifPref, UrgenType).Tables[0];
            if (tblResult.Rows.Count > 0)
                return long.Parse(tblResult.Rows[0]["NewRequirementID"].ToString());
            else
                return 0;
        }
        #region Sons reqirements
        public DataSet GetSonsForFatherRequirement(long FatherRequirementID)
        {
            return objRequirements.GetSonsForFatherRequirement(FatherRequirementID);
        }

        //get dropdown list tables
        public DataSet GetRequirementSonsDPTTables(int Mosad, int FileType,long RequirementIDSon)
        {

            return objRequirements.GetRequirementSonsDPTTables(Mosad, FileType, RequirementIDSon);
        }
        public DataSet GetInnerStatusesForRequirementSons(long RequirementID, string HospitalOrMahoz)
        {
            return objRequirements.GetInnerStatusesForRequirementSons(RequirementID, HospitalOrMahoz);
        }
        public void SaveRequirementSonData(long RequirementID, int innerStatus, int WorkerID, int copierID, int pageQty, string UpdateUser, int PhysPlacement, int PhysicalPlaceSimul, short PhysicalPlaceType)
        {
            objDBML.spSaveRequirementSonData(RequirementID, innerStatus, WorkerID, copierID, pageQty, UpdateUser, PhysPlacement, PhysicalPlaceSimul, PhysicalPlaceType);
        }

        public DataSet GetFileTypeRequested(long RequirementID)
        {
            return objRequirements.GetFileTypeRequested(RequirementID);
        }
        public void DeleteSubRequirements(string RequirementsXML)
        {
            objDBML.spDeleteSubRequirements(RequirementsXML);
        }

        public void ChangeSubRequirementsStatus(string RequirementsXML, int innerStatus,string UpdateUser)
        {
            objDBML.spChangeRequirementSonStatus(RequirementsXML, innerStatus, UpdateUser);
        }
        public DataSet GetGormimMetaplimForOrder(long RequirementFatherID)
        {
            return objRequirements.GetGormimMetaplimForOrder(RequirementFatherID);
        }
        public DataSet GetRequirementsSonsForOrder(long RequirementFatherID, int GoremType, int GoremCode)
        {
            return objRequirements.GetRequirementsSonsForOrder(RequirementFatherID,GoremType,GoremCode);
        }
        public void SaveRequirementSonPageQty(long RequirementID, int pageQty)
        {
            objDBML.spSaveRequirementSonPageQty(RequirementID,  pageQty);
        }
        //get list of Requirement by search parameters
        public DataSet GetRequirementsFatherListForRequest(long RequestID)
        {
            return objRequirements.GetRequirementsFatherListForRequest(RequestID);

        }
        public DataSet GetSonsForArchiveList(long FatherRequirementID)
        {
            return objRequirements.GetSonsForArchiveList(FatherRequirementID);
        }
        public void AddRequirementToArchive(long RequirementSonID, int ArchiveCode,int SiteCode,int Mosad)
        {
            objDBML.spAddRequirementSonToArchives(RequirementSonID, Mosad, ArchiveCode, SiteCode);
        }
        public void RemoveRequirementFromArchive(long RequirementSonID)
        {
            objDBML.spRemoveRequirementSonFromArchives(RequirementSonID);
        }
        public void UpdateRequirementSonsForArchive(long RequirementParentID, string ArchivesXML, string UserName)
        {
            objDBML.spUpdateRequirementSonsForArchive(RequirementParentID,ArchivesXML,UserName);
        }

        public void MoveRequirementsToExternalArchive(string RequirementsXML, int ArchiveSimul,long RequirementParentID, string UpdateUser)
        {
            objDBML.spMoveRequirementsToExArchive(RequirementsXML, ArchiveSimul, RequirementParentID, UpdateUser);
        }
        public DataSet GetRequirementSonsList(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow)
        {
            return objRequirements.GetRequirementSonsList(tmpRow);
        }
        public void BuildRequirementSonsListExcel(dsRequirementForSearch.RequirementForSearchParamsRow tmpRow, string UserName)
        {
            objRequirements.BuildRequirementSonsListExcel(tmpRow, UserName);
        }
        public void MoveRequirementsToNewFather(string RequirementsXML, long RequirementParentID, string UpdateUser)
        {
            objDBML.spMoveRequirementsToNewFather(RequirementsXML, RequirementParentID, UpdateUser);
        }

        public void CreateMedintechFile(DateTime FromDate, DateTime ToDate, short PopulationType, int CurrentMosad,string UserName)
        {
             objRequirements.CreateMedintechFile(FromDate, ToDate, PopulationType, CurrentMosad, UserName);
        }

        #endregion

        #region Mor Services 

        public DataSet GetMorServicesForRequrement(long RequirementID)
        {

            return objRequirements.GetMorServicesForRequrement(RequirementID);
        }
        public void RemoveMorServicesFromRequrement(long RequirementID, int ServiceCode)
        {
            objDBML.spRemoveMorServicesFromRequrement(RequirementID, ServiceCode);
        }
        public void AddMorServicesToRequrement(long RequirementID, long ServiceToRequesterID, string UserName)
        {
            objDBML.spAddMorServicesToRequrement(RequirementID, ServiceToRequesterID,UserName);
        }
        #endregion

        public void UpdateRequirementDataForReports(long RequirementId)
        {
            objRequirements.UpdateRequirementDataForReports(RequirementId);
        }

        public void UpdateUndoneRequirementsAutoStatView(long RowID,int isViewed)
        {
            objDBML.spUpdateUndoneRequirementsAutoStatView(RowID, (byte)isViewed);
        }

        public DataSet GetUndoneRequirementAutoStat(DateTime FromDate, DateTime ToDate, int Mosad,int Viewed)
        {
            return objRequirements.GetUndoneRequirementAutoStat(FromDate, ToDate, Mosad,Viewed);
        }

        #region ATD Archive Data 
        public DataSet GetPatientMizurData(int MosadMF, long TZNumber, string VisitNumber)
        {
            return objRequirements.GetPatientMizurData(MosadMF,  TZNumber,  VisitNumber);
        }
        //public DataSet GetPatientVisitsStatuses(int MosadMF, long TZNumber, string VisitNumber)
        //{
        //    return objRequirements.GetPatientVisitsStatuses(MosadMF, TZNumber, VisitNumber);
        //}
        public bool CheckIfISHSystem(int MosadMF)
        {
            DataTable tblResult=objRequirements.CheckIfISHSystem(MosadMF).Tables[0];
            if (tblResult.Rows.Count > 0)
            {
                return tblResult.Rows[0]["ISH_Switch"].ToString().ToLower().Equals("y");
               
            }

            return false;
        }
        
        #endregion
    }
}
