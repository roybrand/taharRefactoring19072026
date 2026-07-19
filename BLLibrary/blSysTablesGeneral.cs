using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary;
using DALLibrary.DataSets;
using System.Configuration;
using System.Web;
using System.Web.UI;
using System.IO;

namespace BLLibrary
{
    public class blSysTablesGeneral
    {
        public static dsTbl_SugTaarif Tbl_SugTaarifDS = new dsTbl_SugTaarif();
        public static dsTbl_SugTaarif.Tbl_SugTaarifDataTable Tbl_SugTaarifTable = new dsTbl_SugTaarif.Tbl_SugTaarifDataTable();
        public static dsTbl_SugTaarif.Tbl_SugTaarifRow Tbl_SugDeliveryRow = Tbl_SugTaarifTable.NewTbl_SugTaarifRow();

        public static dsTbl_Taarifim Tbl_TaarifimDS=new dsTbl_Taarifim();
        public static dsTbl_Taarifim.Tbl_TaarifimDataTable Tbl_TaarifimTable = new dsTbl_Taarifim.Tbl_TaarifimDataTable();
        public static dsTbl_Taarifim.Tbl_TaarifimRow Tbl_TaarifimRow = Tbl_TaarifimTable.NewTbl_TaarifimRow();
        

        private dlSysTablesGeneral objSysTablesGeneral;
        private dlSysTablesGeneralDBMLDataContext objDBML;
        public blSysTablesGeneral()
        {
            objSysTablesGeneral = new dlSysTablesGeneral();
            objDBML = new dlSysTablesGeneralDBMLDataContext(ConfigurationManager.AppSettings["SqlServer"]);
        }
        #region Tbl_Cities Manage
        public DataSet GetCities()
        {

            return objSysTablesGeneral.GetCities();
        }
        public void UpdateCity(int CityID, string CityName)
        {
            objSysTablesGeneral.UpdateCity(CityID, CityName);
        }
        public DataSet GetCitiesForSearch(string SearchText, int RowCount)
        {
            return objSysTablesGeneral.GetCitiesForSearch(SearchText, RowCount);
        }
        public DataView GetCitiesForSearch(DataView vResult,string SearchText)
        {
            vResult.RowFilter = "CityName like '%" + SearchText.Replace("'", "''") + "%' ";
            vResult.Sort = "CityName";
            return vResult;
        }
        public int GetCityCodeByName(string CityName)
        {

            return objSysTablesGeneral.GetCityCodeByName(CityName);
        }
        #endregion

        #region Tbl_GlobalParameters Manage
        public DataSet GetParamProps(string ParamCode)
        {
            return objSysTablesGeneral.GetParamProps(ParamCode);
        }
        public DataSet GetAllParams()
        {
            return objSysTablesGeneral.GetAllParams();
        }
        public void CreateParam(string ParamName, string ParamValue, int ParamType, int ValueSize, int DecimalSize)
        {
            objSysTablesGeneral.CreateParam(ParamName,ParamValue,ParamType,ValueSize,DecimalSize);
        }
        public void DeleteParam(int ParamCode)
        {
            objSysTablesGeneral.DeleteParam(ParamCode);
        }
        public void UpdateParam(int ParamCode, string ParamName, string ParamValue, int ParamType, int ValueSize, int DecimalSize)
        {
            objSysTablesGeneral.UpdateParam(ParamCode, ParamName, ParamValue, ParamType, ValueSize, DecimalSize);
        }
        #endregion

        #region Tbl_Indications Manage

        public DataSet GetAllIndications()
        {
            return objSysTablesGeneral.GetAllIndications();
        }
        public void AddIndication(int Code, string Name)
        {
            objSysTablesGeneral.AddIndication(Code, Name);
        }
        public void DeleteIndication(int Code)
        {
            objSysTablesGeneral.DeleteIndication(Code);
        }
        public void UpdateIndication(int Code, string Name)
        {
            objSysTablesGeneral.UpdateIndication(Code, Name);
        }
        #endregion

        #region Tbl_Mosadot Manage
        public DataSet GetAllMosadot()
        {
            return objSysTablesGeneral.GetAllMosadot();
        }
        public DataSet GetMosadProps(int Mosad)
        {
            return objSysTablesGeneral.GetMosadProps(Mosad);
        }
        public DataSet GetAllMosadotLogical()
        {
            return objSysTablesGeneral.GetAllMosadotLogical();
        }
        public DataSet GetAllMosadotAD()
        {
            return objSysTablesGeneral.GetAllMosadotAD();
        }
        #endregion

        #region Tbl_Units Manage
        public DataSet GetAllUnits()
        {
            return objSysTablesGeneral.GetAllUnits();
        }
        public DataView GetAllUnitsPerMosadForSearch(DataView vResult, string ContextKey, string SearchText, bool isLogical, DataView vMosdotLogic)
        {
            int Code = 0;
            int.TryParse(SearchText, out Code);

            string[]ContextKeys =  ContextKey.Split(':');
            int MosadCode = int.Parse(ContextKeys[0]);


            // take real mosad code from unit code 
            vResult.RowFilter = "unitcode=" + MosadCode;
            if (vResult.Count > 0)
                MosadCode = int.Parse(vResult[0]["Mosad"].ToString());

            vResult.RowFilter = "";

            string MosadFilter = "";
            string MinheletFilter = "";

            if (MosadCode > 0 && !isLogical)
            {
                MosadFilter = "Mosad=" + MosadCode + " and ";                
            }

            if (MosadCode > -1)
            {
                if (Code == 0 && !isLogical)
                {// string 
                    vResult.RowFilter = MosadFilter + "UnitDesc like '%" + SearchText.Replace("'", "''") + "%'";
                    vResult.Sort = "UnitDesc";
                }
                else if (!isLogical)
                {

                    vResult.RowFilter = MosadFilter + "convert(UnitCode,System.String) like '%" + SearchText.Replace("'", "''") + "%'";
                    vResult.Sort = "UnitCode";
                }
                else
                {
                    MosadFilter = "(";
                    vMosdotLogic.RowFilter = "LogicalMosad=" + MosadCode;
                    for (int i = 0; i < vMosdotLogic.Count; i++)
                    {
                        if (int.Parse(vMosdotLogic[i]["Mosad"].ToString()) != 998000)
                        {
                            MosadFilter += i == 0 ? "Mosad=" + vMosdotLogic[i]["Mosad"].ToString() : " or Mosad=" + vMosdotLogic[i]["Mosad"].ToString();
                        }
                    }

                    MosadFilter += ") and ";
                    if (Code == 0)
                    {
                        vResult.RowFilter = MosadFilter + "UnitDesc like '%" + SearchText.Replace("'", "''") + "%'";
                        vResult.Sort = "UnitDesc";
                    }
                    else
                    {
                        vResult.RowFilter = MosadFilter + "convert(UnitCode,System.String) like '%" + SearchText.Replace("'", "''") + "%'";
                        vResult.Sort = "UnitCode";
                    }

                    
                }
            }
            else
            {
                switch (MosadCode)
                {
                    case -1: if (Code == 0)
                        {
                            vResult.RowFilter = "UnitDesc like '%" + SearchText.Replace("'", "''") + "%' and SugSimul=87 and TatSugSimul=2 and isActive=1 and Teken=3";
                            vResult.Sort = "UnitDesc";
                        }
                        else
                        {

                            vResult.RowFilter = "convert(UnitCode,System.String) like '%" + SearchText.Replace("'", "''") + "%' and SugSimul=87 and TatSugSimul=2 and isActive=1 and Teken=3";
                            vResult.Sort = "UnitCode";
                        }
                        break;

                    case -2:  MinheletFilter = int.Parse(ContextKeys[2]) > 0 ? " and KodMinhelet=" + int.Parse(ContextKeys[2]) : "";

                    if (Code == 0 && !isLogical)
                    {
                        vResult.RowFilter = "Mosad=" + int.Parse(ContextKeys[1]) + MinheletFilter + " and UnitDesc like '%" + SearchText.Replace("'", "''") + "%'";
                        vResult.Sort = "UnitDesc";
                    }
                    else if (!isLogical)
                    {

                        vResult.RowFilter = "Mosad=" + int.Parse(ContextKeys[1]) + MinheletFilter + " and convert(UnitCode,System.String) like '%" + SearchText.Replace("'", "''") + "%'";
                        vResult.Sort = "UnitCode";
                    }
                    else
                    {
                        MosadFilter = "(";
                        vMosdotLogic.RowFilter = "LogicalMosad=" + int.Parse(ContextKeys[1]);
                        for (int i = 0; i < vMosdotLogic.Count; i++)
                        {
                            if(int.Parse(vMosdotLogic[i]["Mosad"].ToString()) != 998000)
                            {
                                MosadFilter += i == 0 ? "Mosad=" + vMosdotLogic[i]["Mosad"].ToString() : " or Mosad=" + vMosdotLogic[i]["Mosad"].ToString();
                            }
                        }

                        MosadFilter += ") and ";
                        if (Code == 0)
                        {
                            vResult.RowFilter = MosadFilter + "UnitDesc like '%" + SearchText.Replace("'", "''") + "%'";
                            vResult.Sort = "UnitDesc";
                        }
                        else
                        {
                            vResult.RowFilter = MosadFilter + "convert(UnitCode,System.String) like '%" + SearchText.Replace("'", "''") + "%'";
                            vResult.Sort = "UnitCode";
                        }
                    }
                        break;

                    case -3: 
                        if (Code == 0)
                        {
                            vResult.RowFilter = " Mosad=998000 and UnitDesc like '%" + SearchText.Replace("'", "''") + "%'";
                            vResult.Sort = "UnitDesc";
                        }
                        else
                        {
                            vResult.RowFilter = " Mosad=998000 and convert(UnitCode,System.String) like '%" + SearchText.Replace("'", "''") + "%'";
                            vResult.Sort = "UnitCode";
                        }
                        break;
                    default:
                        break;
                }


            }
            return vResult;
        }
        public DataSet GetAllUnitsPerMosadForSearch(int MosadCode,string SearchText,int RowCount)
        {
            return objSysTablesGeneral.GetAllUnitsPerMosadForSearch(MosadCode, SearchText,RowCount);
        }
        public DataSet GetUnitProps(int UnitCode)
        {
            return objSysTablesGeneral.GetUnitProps(UnitCode);
        }
        public DataSet GetUnitForUser(string UserName)
        {
            return objSysTablesGeneral.GetUnitForUser(UserName);
        }
        public DataSet GetAllUnitsPerMosadForMails(int MosadCode,int UnitCode,int UpdateType,bool isLogical)
        {
            return objSysTablesGeneral.GetAllUnitsPerMosadForMails(MosadCode,UnitCode, UpdateType, isLogical);
        }
        public void UpdateUnitForMail(int UnitCode, string Email, string ContactPerson, string Fax, string FaxPref, string Phone1, string PhonePrefix1, string Phone2, string PhonePrefix2, string UserName)
        {
            objSysTablesGeneral.UpdateUnitForMail(UnitCode, Email, ContactPerson, Fax,FaxPref, Phone1, PhonePrefix1, Phone2, PhonePrefix2, UserName);
        }
        #endregion

        #region Tbl_StatusDebt Manage

        public DataSet GetAllDebtStatuses()
        {
            return objSysTablesGeneral.GetAllDebtStatuses();
        }
        public void AddDebtStatus(int Code, string Name)
        {
            objSysTablesGeneral.AddDebtStatus(Code, Name);
        }
        public void DeleteDebtStatus(int Code)
        {
            objSysTablesGeneral.DeleteDebtStatus(Code);
        }
        public void UpdateDebtStatus(int Code, string Name)
        {
            objSysTablesGeneral.UpdateDebtStatus(Code, Name);
        }
        #endregion

        #region Tbl_StatusDTM Manage

        public DataSet GetAllDTMStatuses()
        {
            return objSysTablesGeneral.GetAllDTMStatuses();
        }
        public void AddDTMStatus(int Code, string Name)
        {
            objSysTablesGeneral.AddDTMStatus(Code, Name);
        }
        public void DeleteDTMStatus(int Code)
        {
            objSysTablesGeneral.DeleteDTMStatus(Code);
        }
        public void UpdateDTMStatus(int Code, string Name)
        {
            objSysTablesGeneral.UpdateDTMStatus(Code, Name);
        }
        #endregion

        #region Tbl_SugFixedPayment Manage

        public DataSet GetAllFixedPaymentTypes()
        {
            return objSysTablesGeneral.GetAllFixedPaymentTypes();
        }
        public void AddFixedPaymentType(int Code, string Name)
        {
            objSysTablesGeneral.AddFixedPaymentType(Code, Name);
        }
        public void DeleteFixedPaymentType(int Code)
        {
            objSysTablesGeneral.DeleteFixedPaymentType(Code);
        }
        public void UpdateFixedPaymentType(int Code, string Name)
        {
            objSysTablesGeneral.UpdateFixedPaymentType(Code, Name);
        }
        #endregion

        #region Tbl_SugPayment Manage

        public DataSet GetAllPaymentTypes()
        {
            return objSysTablesGeneral.GetAllPaymentTypes();
        }
        public void AddPaymentType(int Code, string Name)
        {
            objSysTablesGeneral.AddPaymentType(Code, Name);
        }
        public void DeletePaymentType(int Code)
        {
            objSysTablesGeneral.DeletePaymentType(Code);
        }
        public void UpdatePaymentType(int Code, string Name)
        {
            objSysTablesGeneral.UpdatePaymentType(Code, Name);
        }
        #endregion

        #region Tbl_SugPersons Manage

        public DataSet GetAllPersonTypes()
        {
            return objSysTablesGeneral.GetAllPersonTypes();
        }
        public void AddPersonType(int Code, string Name)
        {
            objSysTablesGeneral.AddPersonType(Code, Name);
        }
        public void DeletePersonType(int Code)
        {
            objSysTablesGeneral.DeletePersonType(Code);
        }
        public void UpdatePersonType(int Code, string Name)
        {
            objSysTablesGeneral.UpdatePersonType(Code, Name);
        }
        #endregion

        #region Tbl_SugTaarif Manage

        public DataSet GetAllTaarifTypes()
        {
            return objSysTablesGeneral.GetAllTaarifTypes();
        }
        public DataSet GetTaarifTypeProps(int TarifCode)
        {
            return objSysTablesGeneral.GetTaarifTypeProps(TarifCode);
        }
        public void AddTaarifType(dsTbl_SugTaarif.Tbl_SugTaarifRow tmpRow)
        {
            objSysTablesGeneral.AddTaarifType(tmpRow);
        }
        public void DeleteTaarifType(int TarifTypeCode)
        {
            objSysTablesGeneral.DeleteTaarifType(TarifTypeCode);
        }
        public void UpdateTaarifType(dsTbl_SugTaarif.Tbl_SugTaarifRow tmpRow)
        {
            objSysTablesGeneral.UpdateTaarifType(tmpRow);
        }
        #endregion

        #region Tbl_Taarifim Manage

        public DataSet GetAllTaarifs()
        {
            return objSysTablesGeneral.GetAllTaarifs();
        }
        public DataSet GetTaarifProps(int TarifCode)
        {
            return objSysTablesGeneral.GetTaarifProps(TarifCode);
        }
        public void AddTaarif(dsTbl_Taarifim.Tbl_TaarifimRow tmpRow)
        {
            objSysTablesGeneral.AddTaarif(tmpRow);
        }
        public void DeleteTaarif(int TarifID)
        {
            objSysTablesGeneral.DeleteTaarif(TarifID);
        }
        public void UpdateTaarif(dsTbl_Taarifim.Tbl_TaarifimRow tmpRow)
        {
            objSysTablesGeneral.UpdateTaarif(tmpRow);
        }
        public DataSet GetCurrentTarifInfo(long RequestID,int TarifType)
        {

            return objSysTablesGeneral.GetCurrentTarifInfo(RequestID, TarifType);
        }
        public DataView GetCurrentTarifInfo(DataView vResult,string RequestCreateDate, int TarifType,int Mosad,int ZakautCode,int MosadMF,int GoremMeshalem)
        {
            vResult.Sort = "ValidSince desc";
            vResult.RowFilter = "TaarifType=" + TarifType + " and ValidSince<='" + RequestCreateDate + "' and PopulationSubCode=" + MosadMF + " and PopulationCode=" + ZakautCode;
            if (vResult.Count == 0 && GoremMeshalem>0)
                vResult.RowFilter = "TaarifType=" + TarifType + " and ValidSince<='" + RequestCreateDate + "' and GoremMeshalem="+GoremMeshalem+" and PopulationCode=" + ZakautCode;
            if (vResult.Count == 0)
                vResult.RowFilter = "TaarifType=" + TarifType + " and ValidSince<='" + RequestCreateDate + "' and PopulationSubCode=0 and PopulationCode=" + ZakautCode;
            else if (vResult[0]["isCanceled"].ToString().Equals("1"))
                     vResult.RowFilter = "TaarifType=" + TarifType + " and ValidSince<='" + RequestCreateDate + "' and PopulationSubCode=0 and PopulationCode=" + ZakautCode;
            return vResult; 

        }
        #endregion

        #region Tbl_PhoneAreas Manage
        public DataSet GetPhoneAreas()
        {
          return objSysTablesGeneral.GetPhoneAreas();
        }
        #endregion

        #region Tbl_SugPayAccordingTo Manage

        public DataSet GetAllPayAccordingToTypes()
        {
            return objSysTablesGeneral.GetAllPayAccordingToTypes();
        }
        public void AddPayAccordingToType(int Code, string Name)
        {
            objSysTablesGeneral.AddPayAccordingToType(Code, Name);
        }
        public void DeletePayAccordingToType(int Code)
        {
            objSysTablesGeneral.DeletePayAccordingToType(Code);
        }
        public void UpdatePayAccordingToType(int Code, string Name)
        {
            objSysTablesGeneral.UpdatePayAccordingToType(Code, Name);
        }
        #endregion

        #region Tbl_SugSubject Manage

        public DataSet GetAllSubjectTypes()
        {
            return objSysTablesGeneral.GetAllSubjectTypes();
        }
        public void AddSubjectType(int Code, string Name)
        {
            objSysTablesGeneral.AddSubjectType(Code, Name);
        }
        public void DeleteSubjectType(int Code)
        {
            objSysTablesGeneral.DeleteSubjectType(Code);
        }
        public void UpdateSubjectType(int Code, string Name)
        {
            objSysTablesGeneral.UpdateSubjectType(Code, Name);
        }
        #endregion

        #region Tbl_SugAction Manage

        public DataSet GetAllActionTypes()
        {
            return objSysTablesGeneral.GetAllActionTypes();
        }
        public void AddActionType(int Code, string Name)
        {
            objSysTablesGeneral.AddActionType(Code, Name);
        }
        public void DeleteActionType(int Code)
        {
            objSysTablesGeneral.DeleteActionType(Code);
        }
        public void UpdateActionType(int Code, string Name)
        {
            objSysTablesGeneral.UpdateActionType(Code, Name);
        }
        #endregion

        #region Small Sys Tables manage
        public DataSet GetAllDataFromSingleTable(string TableName)
        {
            return objSysTablesGeneral.GetAllDataFromSingleTable(TableName);
        }

        public DataSet GetAllDataFromSingleTable(string TableName, string UserRightsList)
        {
            return objSysTablesGeneral.GetAllDataFromSingleTable(TableName, UserRightsList);
        }
        public DataSet GetDataForSysTable(string TableName)
        {
            return objSysTablesGeneral.GetDataForSysTable(TableName);
        }
        public void AddRowToSysTable(string TableName, string Code, string Desc, bool isNumeric, bool isIncrement)
        {
            objSysTablesGeneral.AddRowToSysTable(TableName,Code,Desc,isNumeric,isIncrement);
        }
        public void UpdateRowInSysTable(string TableName, string Code, string Desc, bool isNumeric)
        {
            objSysTablesGeneral.UpdateRowInSysTable(TableName, Code,Desc,isNumeric);
        }
        public bool DeleteRowFromSysTable(string TableName, string Code, bool isNumeric)
        {
            return objSysTablesGeneral.DeleteRowFromSysTable(TableName, Code, isNumeric);

        }
        #endregion

        #region Tbl_SugLetters Manage

        public DataSet GetLetters(string LetterName)
        {
           return objSysTablesGeneral.GetLetters(LetterName);
        }
        public DataSet GetLetterProps(int LetterID)
        {
            return objSysTablesGeneral.GetLetterProps(LetterID);
        }
        public int AddLetter(string LetterName, string Body, string UserName)
        {
            return objSysTablesGeneral.AddLetter(LetterName, Body, UserName);
        }
        public void UpdateLetterName(int LetterID, string LetterName, string UserName)
        {
            objSysTablesGeneral.UpdateLetterName(LetterID, LetterName, UserName);
        }
        public void UpdateLetterBody(int LetterID, string Body, string UserName)
        {
            objSysTablesGeneral.UpdateLetterBody(LetterID, Body, UserName);
        }
        public void PublishLetter(int LetterID, string UserName)
        {
            objSysTablesGeneral.PublishLetter(LetterID, UserName);
        }
        public DataSet GetLetterPropsWithTemplate(int LetterID,bool isPreview,int MosadCode)
        {
            return objSysTablesGeneral.GetLetterPropsWithTemplate(LetterID, isPreview,MosadCode);
        }
        public void AddHeaderFooter(int MosadCode, string HeaderBody, string FooterBody, string UserName)
        {
            objSysTablesGeneral.AddHeaderFooter(MosadCode, HeaderBody, FooterBody, UserName);
        }
        public void UpdateHeaderFooter(int MosadCode, string HeaderBody, string FooterBody, string UserName)
        {
            objSysTablesGeneral.UpdateHeaderFooter(MosadCode, HeaderBody, FooterBody, UserName);
        }
        public DataSet GetHeaderFooterForMosad(int MosadCode)
        {
            return objSysTablesGeneral.GetHeaderFooterForMosad(MosadCode);
        }
        public DataSet GetLettersForAction(string ActionCode)
        {
            return objSysTablesGeneral.GetLettersForAction(ActionCode);
        }
        public DataSet GetParamValuesForLetter(string ResultViewName, string[] whereCase)
        {
            return objSysTablesGeneral.GetParamValuesForLetter(ResultViewName, whereCase);
        }
     
        #endregion

        #region WS Tables manage
        public DataSet GetFileTypesForArchive()
        {
           return  objSysTablesGeneral.GetFileTypesForArchive();
        }
        public DataSet GetArchives(int HospitalCode)
        {
            return objSysTablesGeneral.GetArchives(HospitalCode);
        }
        #endregion

        #region File Types Manage
        public DataSet GetFileTypesForSystem(int SystemCode)
        {
            return objSysTablesGeneral.GetFileTypesForSystem(SystemCode);
        }
        public void AddFileType(int SystemCode, int Code, string Desc)
        {
            objSysTablesGeneral.AddFileType(SystemCode,  Code,  Desc);
        }
        public void UpdateFileType(int SystemCode, int Code, string Desc)
        {
            objSysTablesGeneral.UpdateFileType(SystemCode,Code,  Desc);
        }
        public void DeleteFileType(int SystemCode, int Code)
        {
            objSysTablesGeneral.DeleteFileType(SystemCode, Code);
        }
        #endregion

        #region Tbl_RequirementsCopiers Manage

        public DataSet GetAllCopierForMosad(int Mosad)
        {

            return objSysTablesGeneral.GetAllCopierForMosad(Mosad);
        }
        public void AddCopier(int Mosad, string Name, int isActive)
        {
            objSysTablesGeneral.AddCopier(Mosad, Name, isActive);
        }

        public void UpdateCopier(int CopierCode, string Name, int isActive)
        {
            objSysTablesGeneral.UpdateCopier(CopierCode, Name, isActive);
        }
        #endregion
        #region Tbl_SugRequestReason Manage

        public DataSet GetAllReasons()
        {

            return objSysTablesGeneral.GetAllReasons();
        }
        public void AddReason(string ReasonDesc, int RequestStatus, int isManual, string ReasonDescLetter)
        {
            objSysTablesGeneral.AddReason(ReasonDesc,  RequestStatus,  isManual,  ReasonDescLetter);
        }

        public void UpdateReason(int ReasonCode, string ReasonDesc, int RequestStatus, int isManual, string ReasonDescLetter)
        {
            objSysTablesGeneral.UpdateReason( ReasonCode,  ReasonDesc,  RequestStatus,  isManual,  ReasonDescLetter);
        }
        #endregion

        #region Tbl_Doctors Manage
        public DataSet GetAllDoctors()
        {
            return objSysTablesGeneral.GetAllDoctors();
        }
        public DataView GetAllDoctorsForSearch(DataView vResult,string SearchText)
        {
           vResult.RowFilter = " Doctorname like '%" + SearchText.Replace("'", "''") + "%'";
           vResult.Sort = "Doctorname";
           
            return vResult;
        }

        //public DataSet GetDoctorProps(int DoctorCode)
        //{
        //    return objSysTablesGeneral.GetDoctorProps(DoctorCode);
        //}
        #endregion

        #region Tbl_FileManagementWorkers Manage

        public DataSet GetAllFileManageWorkersForMosad(int Mosad)
        {

            return objSysTablesGeneral.GetAllFileManageWorkersForMosad(Mosad);
        }
        public void AddFileManageWorkers(int Mosad,string Name, string Mail,string Phone,string PhonePref,string Fax,string FaxPref,string Username)
        {
           
            objSysTablesGeneral.AddFileManageWorkers( Mosad, Name,  Mail, Phone, PhonePref, Fax, FaxPref,Username);
        }

        public void UpdateFileManageWorkers(int RowID, string WorkerName, string Mail,string Phone,string PhonePref,string Fax,string FaxPref,int isActive,string userName)
        {
            objSysTablesGeneral.UpdateFileManageWorkers(RowID, WorkerName, Mail, Phone, PhonePref, Fax, FaxPref,isActive,userName);
        }
        public DataSet GetAllFileTypesForWorkers(int WorkerID)
        {
            return objSysTablesGeneral.GetAllFileTypesForWorkers(WorkerID);
        }
        public void AddFileTypesToWorker(int WorkerID, int FileType)
        {
            objSysTablesGeneral.AddFileTypesToWorker(WorkerID, FileType);
        }

        public void RemoveFileTypeFromWorker(int WorkerID, int FileType)
        {
            objSysTablesGeneral.RemoveFileTypeFromWorker(WorkerID, FileType);
        }
        #endregion
        #region Mor Services Manage
        public DataSet GetMorServices()
        {
            return objSysTablesGeneral.GetMorServices();
        }
        public void UpdateMorServices(int ServiceCode, string ServiceName, string UserName, int isActive)
        {
            objDBML.spUpdateMorServices(ServiceCode, ServiceName, UserName, (byte)isActive);
        }
        public DataSet GetMorServicesHistory(int ServiceCode)
        {
            return objSysTablesGeneral.GetMorServicesHistory(ServiceCode);
        }
        public DataSet GetMorServicesForRequester(long RequesterID)
        {
            return objSysTablesGeneral.GetMorServicesForRequester(RequesterID);
        }
        public DataSet GetMorMahozotForRequester(long RequesterID, int ServiceCode,int LogicMosad)
        {
            return objSysTablesGeneral.GetMorMahozotForRequester(RequesterID,ServiceCode,LogicMosad);
        }

        public DataSet GetMorServicesTaarifimForRequester(long RequesterID, int ServiceCode)
        {
            return objSysTablesGeneral.GetMorServicesTaarifimForRequester(RequesterID,ServiceCode);
        }
        public DataSet GetMorMahozotForRequesterHistory(long RequesterID, int ServiceCode, int Mosad)
        {
            return objSysTablesGeneral.GetMorMahozotForRequesterHistory(RequesterID, ServiceCode, Mosad);
        }
        public void AddMorServicesCostForRequester(int ServiceCode, long RequesterID,DateTime FromDate, string UserName, decimal ServiceCost)
        {
            objDBML.spAddMorServicesCostForRequester(ServiceCode, RequesterID,FromDate,ServiceCost, UserName);
        }
        public void DeleteMorServicesCostForRequester(long CostRowID, string UserName)
        {
            objDBML.spDeleteMorServicesCostForRequester(CostRowID, UserName);
        }

        public void AddMOrServicesMosadToRequester(int ServiceCode, long RequesterID, int Mosad, string UserName)
        {
            objDBML.spAddMOrServicesMosadToRequester(RequesterID, ServiceCode,  Mosad,  UserName);
        }
        public void RemoveMorServicesMosadFromRequester(int ServiceCode, long RequesterID, int Mosad, string UserName)
        {
            objDBML.spRemoveMorServicesMosadFromRequester(RequesterID, ServiceCode, Mosad, UserName);
        }
        public DataSet GetMorServicesRequesterHistory(int ServiceCode, long RequesterID)
        {
            return objSysTablesGeneral.GetMorServicesRequesterHistory(ServiceCode, RequesterID);
        }
        #endregion 

        public DataSet GetAccidentTypes()
        {
            return objSysTablesGeneral.GetAccidentTypes();
        }
        public void OpenTZInBlackList(long TZNUmber, string UpdateUser)
        {
            objDBML.spOpenTZInBlackList(TZNUmber, UpdateUser);
        }
        public bool IsHoliday(DateTime date)
        {
            dlSysTablesGeneral obj = new dlSysTablesGeneral();
            return obj.IsHoliday(date);
        }
        public DataSet GetHolidays()
        {
            dlSysTablesGeneral obj = new dlSysTablesGeneral();
            return obj.GetHolidays();

        }
        #region TZ black List manage
        public string CheckTZInBlackList(long TZNumber)
        {
            return objSysTablesGeneral.CheckTZInBlackList(TZNumber);
        }
        public DataSet GetTZInBlackListProps(long TZNumber)
        {
            return objSysTablesGeneral.GetTZInBlackListProps(TZNumber);
        }
        #endregion
        public DataSet GetStatusGilayonTypes()
        {
            return objSysTablesGeneral.GetStatusGilayonTypes();
        }
        public DataSet GetStatusHavhanotTypes()
        {
            return objSysTablesGeneral.GetStatusHavhanotTypes();
        }
        public DataSet GetLogicalPlacement(int MosadDemog)
        {
            return objSysTablesGeneral.GetLogicalPlacement(MosadDemog);
        }
        #region Tbl_WServicesUrlsForMosad Manage
        public DataSet GetAllWsUrls()
        {
       
            return objSysTablesGeneral.GetAllWsUrls();
        }

        #endregion

        #region Tbl_HospArchiveList Manage
        public DataSet GetAllHospArchives()
        {
            return objSysTablesGeneral.GetAllHospArchives();
        }
       
        #endregion

        public DataSet GetSugDeleteReasons()
        {
            return objSysTablesGeneral.GetSugDeleteReasons();
        }

       

        #region Tbl_VAT

        public DataSet GetVATList()
        {
            return objSysTablesGeneral.GetVATList();
        }

        public void AddVAT(float VAT, DateTime EntryDate, string UpdateUser)
        {
            objSysTablesGeneral.AddVAT(VAT, EntryDate, UpdateUser);
        }

        public void UpdateVAT(int RecordId, float VAT, DateTime EntryDate, string UpdateUser)
        {
            objSysTablesGeneral.UpdateVAT(RecordId, VAT, EntryDate, UpdateUser);
        }

        public void DeleteVAT(int RecordId)
        {
            objSysTablesGeneral.DeleteVAT(RecordId);
        }

        #endregion        

        #region Demography Data

        public DataSet GetPatientProperties(long TZNumber)
        {
            return objSysTablesGeneral.GetPatientProperties(TZNumber);
        }
        #endregion

        #region Tbl_Requesters Manage
        public DataSet GetAllRequesters()
        {
            return objSysTablesGeneral.GetAllRequesters();
        }
        public DataView GetAllRequestersPerMosadAndGroupForSearch(DataView vResult, string ContextKey, string SearchText)
        {
            int Code = 0;
            int.TryParse(SearchText, out Code);

            string[] ContextKeys = ContextKey.Split(':');
            int MosadCode = int.Parse(ContextKeys[0]);
            byte IsLogicalMosad = byte.Parse(ContextKeys[1]);    
            byte RequesterGroup = byte.Parse(ContextKeys[2]);

            string MosadFilter = "";
            string RequesterGroupFilter = "";

            if (MosadCode > 0)
            {
                if(IsLogicalMosad > 0)
                    MosadFilter = "Mosad=" + MosadCode + " and ";
                else
                    MosadFilter = "Mosad IN (0," + MosadCode + ") and ";
            }

            if (RequesterGroup > 0)
            {
                RequesterGroupFilter = "RequesterGroup=" + RequesterGroup + " and ";
            }
            
            vResult.RowFilter = MosadFilter + RequesterGroupFilter + "RequesterName like '%" + SearchText.Replace("'", "''") + "%'";
            //add check for debts
            if (ContextKey.ToLower().IndexOf("debt") > -1)
                vResult.RowFilter += " and isMustPay=1";

            vResult.Sort = "RequesterName";
            return vResult;
        }        
        public DataSet GetAllRequestersPerMosadAndGroupForSearch(int MosadCode, byte RequesterGroup, string SearchText, int RowCount)
        {
            return objSysTablesGeneral.GetRequestersForSearch(SearchText, RowCount);
        }
        public DataSet GetRequesterByCode(int Mosad, int RequesterCode)
        {
            return objSysTablesGeneral.GetRequesterByCode(Mosad, RequesterCode);
        }
        #endregion

        public string CheckTZInMator(long TZNumber)
        {
            return objSysTablesGeneral.CheckTZInMator(TZNumber);
        }

        public DataSet GetRequesterForCheck(int Mosad, int RequesterCode)
        {
            return objSysTablesGeneral.GetRequesterForCheck(Mosad, RequesterCode);
        }

        #region Tbl_RequestersSub Manage
        public DataSet GetAllRequestersSub()
        {
            return objSysTablesGeneral.GetAllRequestersSub();
        }
        public DataView GetAllRequestersSubPerRequesterForSearch(DataView vResult, string ContextKey, string SearchText)
        {
            int Code = 0;
            int.TryParse(SearchText, out Code);

            string[] ContextKeys = ContextKey.Split(':');
            int RequesterRowID = int.Parse(ContextKeys[0]);

            string RequesterRowIDFilter = "";
            

            if (RequesterRowID > 0)
            {            
                RequesterRowIDFilter = "RequesterRowID=" + RequesterRowID;                
            }

            vResult.RowFilter = RequesterRowIDFilter + " and RequesterSubName like '%" + SearchText.Replace("'", "''") + "%'";
            vResult.Sort = "RequesterSubName";
            return vResult;
        }
        public DataSet GetAllRequestersSubPerRequesterForSearch(int RequesterRowID, string SearchText, int RowCount)
        {
            return objSysTablesGeneral.GetRequestersSubForSearch(SearchText, RowCount);
        }
        public DataSet GetRequesterSubByCode(int RequesterSubRowID)
        {
            return objSysTablesGeneral.GetRequesterSubByCode(RequesterSubRowID);
        }
        #endregion
        #region Entity Locking Module
        public bool CheckIfEntityLocked(int EntityType, long EntityID, string UpdateUser,out string Message)
        {
            // 1-Request,2-Requirement,3-DTM
            return objSysTablesGeneral.CheckIfEntityLocked(EntityType, EntityID, UpdateUser,out Message);
        }
        public void UnlockEntity(string UpdateUser)
        {
            objSysTablesGeneral.UnlockEntity( UpdateUser);
        }
        //public void UnlockEntity(int EntityType, long EntityID, string UpdateUser)
        //{
        //    objSysTablesGeneral.UnlockEntity(EntityType, EntityID, UpdateUser);
        //}
        #endregion

        public DataSet GetAllSystemErrorMessages()
        {
            return objSysTablesGeneral.GetAllSystemErrorMessages();
        }

        public DataSet GetSystemsForUser(string UserName)
        {
            return objSysTablesGeneral.GetSystemsForUser(UserName);
        }
        public void AddDemogRequestToLog(string MosadName, string UserName, short DemogDataType, long TZNumber, int CheckDigit)
        {
            objSysTablesGeneral.AddDemogRequestToLog( MosadName,  UserName,  DemogDataType,  TZNumber,  CheckDigit);
        }
    }
}
