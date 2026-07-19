using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary.DataSets;
using System.Data.SqlClient;

namespace DALLibrary
{
    public class dlSysTablesGeneral
    {
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlSysTablesGeneral()
        {
            objConnect = new DBConnect();
        }
       
        #region Tbl_Cities Manage 
        public DataSet GetCities()
        {
            SQLComm = "select * from Tbl_Cities ";
            return objConnect.GetProps(SQLComm);
        }
        public void UpdateCity(int CityID, string CityName)
        {
            SQLComm = "update  Tbl_Cities set  CityName='" + CityName.Trim().Replace("'", "''") + "' where  CityCode=" + CityID;
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetCitiesForSearch(string SearchText, int RowCount)
        {
            SQLComm = "select top " + RowCount + " * from Tbl_Cities where CityName like '%" + SearchText.Replace("'", "''") + "%' order by CityName";
            return objConnect.GetProps(SQLComm);
        }
        public int GetCityCodeByName(string CityName)
        {
            SQLComm = "select * from Tbl_Cities where CityName='"+CityName.Replace("'","''")+"'";
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return int.Parse(tblResult.Rows[0]["CityCode"].ToString());
            else
                return 0;
        }
        #endregion

        #region Tbl_GlobalParameters Manage
        public DataSet GetParamProps(string ParamCode)
        {
            SQLComm = "select * from Tbl_GlobalParameters where ParamCode='"+ParamCode.Replace("'","''")+"'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetAllParams()
        {
            SQLComm = "select * from Tbl_GlobalParameters ";
            return objConnect.GetProps(SQLComm);
        }
        public void CreateParam(string ParamName,string ParamValue,int ParamType,int ValueSize,int DecimalSize)
        {
            SQLComm = "insert into Tbl_GlobalParameters (ParamName, ParamValue, ParamType, ValueSize, DecimalSize) " +
                    " select '" + ParamName.Trim().Replace("'", "''") + "','" + ParamValue.Trim().Replace("'", "''") + "'," + ParamType
                    + "," + ValueSize + "," + DecimalSize + " where not exists ( select * from Tbl_GlobalParameters where ParamName='" + ParamName.Trim().Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteParam(int ParamCode)
        {
            SQLComm = "delete from Tbl_GlobalParameters  where ParamCode="+ParamCode;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateParam(int ParamCode, string ParamName, string ParamValue, int ParamType, int ValueSize, int DecimalSize)
        {
            SQLComm = "update Tbl_GlobalParameters set  ParamName='" + ParamName.Trim().Replace("'", "''") +
                        "', ParamValue='" + ParamValue.Trim().Replace("'", "''") + "', ParamType=" + ParamType
                        + ", ValueSize=" + ValueSize + ", DecimalSize=" + DecimalSize + " where ParamCode=" + ParamCode;
                  
            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_Indications Manage

        public DataSet GetAllIndications()
        {
            SQLComm = "select * from Tbl_Indications ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddIndication(int Code ,string Name)
        {
            SQLComm = "insert into Tbl_Indications (IndicationCode, IndicationDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_Indications where IndicationCode=" + Code +")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteIndication(int Code)
        {
            SQLComm = "delete from Tbl_Indications  where Code=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateIndication(int Code, string Name)
        {
            SQLComm = "update Tbl_Indications set  IndicationDesc='" + Name.Trim().Replace("'", "''") +
                        " where IndicationCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_Mosadot Manage
        public DataSet GetAllMosadot()
        {
            SQLComm = "select * from vTbl_Mosadot order by MosadName";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetMosadProps(int Mosad)
        {
            SQLComm = "select * from vTbl_Mosadot where Mosad="+Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetAllMosadotLogical()
        {
            SQLComm = "select * from Tbl_MosadotToLogicalMosad ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetAllMosadotAD()
        {
            SQLComm = "select MosadName, MosadAD from vTbl_Mosadot order by MosadName";
            return objConnect.GetProps(SQLComm);
        }

        #endregion

        #region Tbl_Units Manage
        public DataSet GetAllUnits()
        {
            SQLComm = "select * from vTbl_Units ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetAllUnitsPerMosadForSearch(int MosadCode, string SearchText,int RowCount)
        {
            int Code = 0;
            int.TryParse(SearchText, out Code);
            if(Code==0)   // string 
                SQLComm = "select top " + RowCount + " * from vTbl_Units where Mosad=" + MosadCode + " and UnitDesc like '%" + SearchText.Replace("'", "''") + "%' order by UnitDesc";
            else
                SQLComm = "select  top " + RowCount + " * from vTbl_Units where Mosad=" + MosadCode + " and cast(UnitCode as varchar(10)) like '%" + SearchText + "%' order by UnitCode";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetUnitProps(int UnitCode)
        {
            SQLComm = "select * from vTbl_Units where UnitCode=" + UnitCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetUnitForUser(string UserName)
        {
            SQLComm = "select * from vTbl_UsersUnits where UserName='" + UserName.Replace("'", "''") + "'";
            return objConnect.GetProps(SQLComm);
           

        }

        public DataSet GetAllUnitsPerMosadForMails(int MosadCode, int UnitCode, int UpdateType, bool isLogical)
        {
            if(!isLogical)
                SQLComm = "select * from vTbl_Units where Mosad=" + MosadCode;
            else
                SQLComm = "select * from vTbl_Units where Mosad in ( select Mosad from Tbl_MosadotToLogicalMosad where LogicalMosad="+ MosadCode+") " ;
            if(UnitCode>0)
                 SQLComm +=" and UnitCode="+UnitCode;
            
            if (UpdateType == 1)
            {
                SQLComm += " and UpdateUser='AutoUpdate'";
            }
            else if (UpdateType == 2)
            {
                SQLComm += " and UpdateUser<>'AutoUpdate'";
            }
            return objConnect.GetProps(SQLComm);
        }


        public void UpdateUnitForMail(int UnitCode, string Email, string ContactPerson, string Fax, string FaxPref, string Phone1, string PhonePrefix1, string Phone2, string PhonePrefix2, string UserName)
        {
            SQLComm = "update Tbl_Units set Email='" + Email.Replace("'", "''") + "',ContactPerson='" + ContactPerson.Replace("'", "''") + "',Fax='" + Fax.Replace("'", "''") + "',FAxPrefix='"
                      + FaxPref.Replace("'", "''") + "', Phone1='" + Phone1.Replace("'", "''") + "', PhonePrefix1='"
                      + PhonePrefix1.Replace("'", "''") + "', Phone2='" + Phone2.Replace("'", "''") + "', PhonePrefix2='"
                      + PhonePrefix2.Replace("'", "''")
                      + "',UpdateUser='" + UserName.Replace("'", "''") + "' where UnitCode=" + UnitCode;
            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_StatusDebt Manage

        public DataSet GetAllDebtStatuses()
        {
            SQLComm = "select * from Tbl_StatusDebt ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddDebtStatus(int Code, string Name)
        {
            SQLComm = "insert into Tbl_StatusDebt (DebtCode, DebtDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_StatusDebt where DebtCode=" + Code +")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteDebtStatus(int Code)
        {
            SQLComm = "delete from Tbl_StatusDebt  where DebtCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateDebtStatus(int Code, string Name)
        {
            SQLComm = "update Tbl_StatusDebt set  DebtDesc='" + Name.Trim().Replace("'", "''") +
                        " where DebtCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_StatusDTM Manage

        public DataSet GetAllDTMStatuses()
        {
            SQLComm = "select * from Tbl_StatusDTM ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddDTMStatus(int Code, string Name)
        {
            SQLComm = "insert into Tbl_StatusDTM (DTMStatus, DTMStatusDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_StatusDTM where DTMStatus=" + Code+ ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteDTMStatus(int Code)
        {
            SQLComm = "delete from Tbl_StatusDTM  where DTMStatus=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateDTMStatus(int Code, string Name)
        {
            SQLComm = "update Tbl_StatusDTM set  DTMStatusDesc='" + Name.Trim().Replace("'", "''") +
                        " where DTMStatus=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugFixedPayment Manage

        public DataSet GetAllFixedPaymentTypes()
        {
            SQLComm = "select * from Tbl_SugFixedPayment ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFixedPaymentType(int Code, string Name)
        {
            SQLComm = "insert into AddFixedPayment (PaymentCode, PaymentDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from AddFixedPayment where PaymentCode=" + Code +")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFixedPaymentType(int Code)
        {
            SQLComm = "delete from AddFixedPayment  where PaymentCode=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFixedPaymentType(int Code, string Name)
        {
            SQLComm = "update AddFixedPayment set  PaymentDesc='" + Name.Trim().Replace("'", "''") +
                        " where PaymentCode=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugPayment Manage

        public DataSet GetAllPaymentTypes()
        {
            SQLComm = "select * from Tbl_SugPayment ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddPaymentType(int Code, string Name)
        {
            SQLComm = "insert into Tbl_SugPayment (PaymentType, PaymentDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugPayment where PaymentType=" + Code +")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeletePaymentType(int Code)
        {
            SQLComm = "delete from Tbl_SugPayment  where PaymentType=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdatePaymentType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugPayment set  PaymentDesc='" + Name.Trim().Replace("'", "''") +
                        " where PaymentType=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugPersons Manage

        public DataSet GetAllPersonTypes()
        {
            SQLComm = "select * from Tbl_SugPersons ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddPersonType(int Code, string Name)
        {
            SQLComm = "insert into Tbl_SugPersons (PersonType, PersonDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugPersons where PersonType=" + Code +")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeletePersonType(int Code)
        {
            SQLComm = "delete from Tbl_SugPersons  where PersonType=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdatePersonType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugPersons set  PersonDesc='" + Name.Trim().Replace("'", "''") +
                        " where PersonType=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugTaarif Manage

        public DataSet GetAllTaarifTypes()
        {
            SQLComm = "select * from Tbl_SugTaarif ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetTaarifTypeProps(int TarifCode)
        {
            SQLComm = "select * from Tbl_SugTaarif where TarifCode=" + TarifCode;
            return objConnect.GetProps(SQLComm);
        }
        public void AddTaarifType(dsTbl_SugTaarif.Tbl_SugTaarifRow tmpRow)
        {
            SQLComm = "insert into Tbl_SugTaarif (TarifCode, TarifName, UserName, DayNumbers, isCanceled, Zakaut) " +
                    " select (select isnull(max(TarifCode),0)+1 from Tbl_SugTaarif),'" + tmpRow.TarifName.Trim().Replace("'", "''") + "' " +
                    ",'" + tmpRow.UserName.Trim().Replace("'", "''") + "'," + tmpRow.DayNumbers + "," + tmpRow.isCanceled + "," + tmpRow.Zakaut;
                    
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteTaarifType(int TarifTypeCode)
        {
            SQLComm = "delete from Tbl_SugTaarif  where TarifCode=" + TarifTypeCode;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateTaarifType(dsTbl_SugTaarif.Tbl_SugTaarifRow tmpRow)
        {
            SQLComm = "update Tbl_SugTaarif set  TarifName='" + tmpRow.TarifName.Trim().Replace("'", "''") + "', UserName='" + tmpRow.UserName.Trim().Replace("'", "''") +
                       "', DayNumbers=" + tmpRow.DayNumbers + ", isCanceled=" + tmpRow.isCanceled + ", Zakaut= " +tmpRow.Zakaut +
                        ",UpdateDate=getdate() where TarifCode=" + tmpRow.TarifCode;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_Taarifim Manage

        public DataSet GetAllTaarifs()
        {
            SQLComm = "select * from vTbl_Taarifim ; select * from vTbl_TaarifimExceptionalCosts ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetTaarifProps(int TarifCode)
        {
            SQLComm = "select * from vTbl_Taarifim where TarifType=" + TarifCode;
            return objConnect.GetProps(SQLComm);
        }
        public void AddTaarif(dsTbl_Taarifim.Tbl_TaarifimRow tmpRow)
        {
            SQLComm = "insert into Tbl_Taarifim (Mosad, TaarifType, ValidSince, TotalCost, ToPageNumber, OverPageCost, UserName) " +
                    " values ( " + tmpRow.Mosad + ","+tmpRow.TaarifType+",'" + tmpRow.ValidSince.ToString("MM/dd/yyyy") + "' " +
                    ","+tmpRow.TotalCost+","+tmpRow.ToPageNumber+","+tmpRow.OverPageCost +",'" + tmpRow.UserName.Trim().Replace("'", "''") + "')";
                    
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteTaarif(int TarifID)
        {
            SQLComm = "delete from Tbl_Taarifim  where TaarifID=" + TarifID;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateTaarif(dsTbl_Taarifim.Tbl_TaarifimRow tmpRow)
        {
            SQLComm = "update Tbl_Taarifim set Mosad=" + tmpRow.Mosad + ", TaarifType=" + tmpRow.TaarifType +
                       ", ValidSince='" + tmpRow.ValidSince.ToString("MM/dd/yyyy") + "', TotalCost=" + tmpRow.TotalCost +
                       ", ToPageNumber=" + tmpRow.ToPageNumber + ", OverPageCost=" + tmpRow.OverPageCost +
                       ", UserName='" + tmpRow.UserName.Trim().Replace("'", "''") + "' ,UpdateDate=getdate() " +
                        " where TaarifID=" + tmpRow.TaarifID;

            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetCurrentTarifInfo(long RequestID,int TarifType)
        {
            SQLComm = "exec spGetRequirementCurrentTarifs @RequestID=" + RequestID+",@TarifType="+TarifType;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Tbl_PhoneAreas Manage
        public DataSet GetPhoneAreas()
        {
            SQLComm = "select * from Tbl_PhoneAreas ";
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Tbl_SugPayAccordingTo Manage

        public DataSet GetAllPayAccordingToTypes()
        {
            SQLComm = "select * from Tbl_SugPayAccordingTo ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddPayAccordingToType(int Code, string Name)
        {
            SQLComm = "insert into Tbl_SugPayAccordingTo (Code, CodeDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugPayAccordingTo where Code=" + Code + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeletePayAccordingToType(int Code)
        {
            SQLComm = "delete from Tbl_SugPayAccordingTo  where Code=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdatePayAccordingToType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugPayAccordingTo set  Code='" + Name.Trim().Replace("'", "''") +
                        " where CodeDesc=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugSubject Manage

        public DataSet GetAllSubjectTypes()
        {
            SQLComm = "select * from Tbl_SugSubject ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddSubjectType(int Code, string Name)
        {
            SQLComm = "insert into Tbl_SugSubject (Code, CodeDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugSubject where Code=" + Code + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteSubjectType(int Code)
        {
            SQLComm = "delete from Tbl_SugSubject  where Code=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateSubjectType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugSubject set  Code='" + Name.Trim().Replace("'", "''") +
                        " where CodeDesc=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugAction Manage

        public DataSet GetAllActionTypes()
        {
            SQLComm = "select * from Tbl_SugAction ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddActionType(int Code, string Name)
        {
            SQLComm = "insert into Tbl_SugAction (Code, CodeDesc) " +
                    " select " + Code + ",'" + Name.Trim().Replace("'", "''") + "' where not exists ( select * from Tbl_SugAction where Code=" + Code + ")";
            objConnect.NonQuery(SQLComm);
        }
        public void DeleteActionType(int Code)
        {
            SQLComm = "delete from Tbl_SugAction  where Code=" + Code;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateActionType(int Code, string Name)
        {
            SQLComm = "update Tbl_SugAction set  CodeDesc='" + Name.Trim().Replace("'", "''") +
                        "' where Code=" + Code;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region TiudRafuiPages Manage

        public DataSet GetAllSitePages()
        {
            SQLComm = "select * from TiudRafuiPages ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddSitePage(dsTiudRafuiPages.TiudRafuiPagesRow tmpRow)
        {
            SQLComm = "insert into TiudRafuiPages (PageCode, PageName, ToolTip, PageType, isActive) " +
                    " select '" + tmpRow.PageCode.Trim().Replace("'", "''") + "','" + tmpRow.PageName.Trim().Replace("'", "''") + 
                    "','" + tmpRow.ToolTip.Trim().Replace("'", "''") +
                    "','" + tmpRow.PageType.Trim().Replace("'", "''") + "',"+tmpRow.isActive+
                    " where not exists ( select * from TiudRafuiPages where PageCode='" + tmpRow.PageCode.Trim().Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateSitePage(dsTiudRafuiPages.TiudRafuiPagesRow tmpRow)
        {
            SQLComm = "update TiudRafuiPages set PageName='" + tmpRow.PageName.Trim().Replace("'", "''") +
                        "',ToolTip='" + tmpRow.ToolTip.Trim().Replace("'", "''") + "',PageType='" + tmpRow.PageType.Trim().Replace("'", "''") + 
                        "',isActive="+tmpRow.isActive+"  where PageCode='" + tmpRow.PageCode + "')";

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region TiudRafuiPageFields Manage

        public DataSet GetFieldsForPage(string PageCode)
        {
            SQLComm = "select * from vTiudRafuiPageFields where PageCode='" + PageCode + "'";
            return objConnect.GetProps(SQLComm);
        }
        public void AddFieldToPage(dsTiudRafuiPages.TiudRafuiPageFieldsRow tmpRow)
        {
            SQLComm = "insert into TiudRafuiPageFields (PageCode, FieldCode, FieldName, RealFieldName, ToolTip, isActive,"+
                                                    "isRequired, DefaultValue, FieldNameRequired, FieldValueRequired) " +
                    " select '" + tmpRow.PageCode.Trim().Replace("'", "''") + "','" + tmpRow.FieldCode.Trim().Replace("'", "''") +
                    "','" + tmpRow.FieldName.Trim().Replace("'", "''") + "','" + tmpRow.RealFieldName.Trim().Replace("'", "''") +
                    "','" + tmpRow.ToolTip.Trim().Replace("'", "''") + "'," + tmpRow.isActive +
                    "," + tmpRow.isRequired + ",'" + tmpRow.DefaultValue.Trim().Replace("'", "''") +
                    "','" + tmpRow.FieldNameRequired.Trim().Replace("'", "''") + "','" + tmpRow.FieldValueRequired.Trim().Replace("'", "''") + 
                    "' where not exists ( select * from TiudRafuiPageFields where PageCode='" + tmpRow.PageCode.Trim().Replace("'", "''") + "' and FieldCode='" + tmpRow.FieldCode.Trim().Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateFieldOnPage(dsTiudRafuiPages.TiudRafuiPageFieldsRow tmpRow)
        {
            SQLComm = "update TiudRafuiPageFields set FieldName='" + tmpRow.FieldName.Trim().Replace("'", "''") +
                        "',RealFieldName='" + tmpRow.RealFieldName.Trim().Replace("'", "''") +"',ToolTip='" + tmpRow.ToolTip.Trim().Replace("'", "''") +
                        "',isActive=" + tmpRow.isActive + ",isRequired=" + tmpRow.isRequired + ", DefaultValue='" + tmpRow.DefaultValue.Trim().Replace("'", "''") +
                        "',FieldNameRequired='" + tmpRow.FieldNameRequired.Trim().Replace("'", "''") + "',FieldValueRequired='" + tmpRow.FieldValueRequired.Trim().Replace("'", "''") + 
                        "'  where PageCode='" + tmpRow.PageCode.Trim().Replace("'", "''") + "' and FieldCode='" + tmpRow.PageCode.Trim().Replace("'", "''") + "')";

            objConnect.NonQuery(SQLComm);
        }
        public void DeleteFieldFromPage(string PageCode, string FieldCode)
        {
            SQLComm = "delete from TiudRafuiPageFields where PageCode='" + PageCode.Trim().Replace("'", "''") + "' and FieldCode='" + PageCode.Trim().Replace("'", "''") + "'";
            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Small Sys Tables manage
        public DataSet GetAllDataFromSingleTable(string TableName)
        {
            SQLComm = "select * from " + TableName.Replace("'", "''");

            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetAllDataFromSingleTable(string TableName, string UserRightsList)
        {                        
            SQLComm =   "select * from " + TableName.Replace("'", "''");
            SQLComm += " inner join " + TableName + "Rights on " +
                        TableName + ".TableCode = " + TableName + "Rights.TableCode" +
                        " where " + TableName + "Rights.RightCode in (" + UserRightsList + ")";
                       
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDataForSysTable(string TableName)
        {
            SQLComm = "select Column_Name from vAllSysTablesColumns where Table_name='" + TableName.Trim() + "' order by Ordinal_Position";
            SQLComm += ";  select * from " + TableName + " order by 1 ";
            SQLComm += ";  select * from SysTables where TableCode='" + TableName.Trim() + "'";

            return objConnect.GetProps(SQLComm);
        }
        public void AddRowToSysTable(string TableName, string Code, string Desc, bool isNumeric, bool isIncrement)
        {
            SQLComm = "select Column_Name from vAllSysTablesColumns where Table_name='" + TableName.Trim() + "' order by Ordinal_Position";
            DataTable tblFields = objConnect.GetProps(SQLComm).Tables[0];
            if (tblFields.Rows.Count > 1)
            {
                SQLComm = "insert into " + TableName + " (";
                SQLComm += tblFields.Rows[0]["Column_Name"].ToString() + ",";
                SQLComm += tblFields.Rows[1]["Column_Name"].ToString() + ") select ";
                if (!isNumeric)
                    Code = "'" + Code.Trim().Replace("'", "''") + "'";
                else if (isIncrement)
                    Code = "(select isnull(max(" + tblFields.Rows[0]["Column_Name"].ToString() + "),0)+1 from " + TableName + ")";
                SQLComm += Code + ",";
                SQLComm += "'" + Desc.Trim().Replace("'", "''") + "' ";

                if (!isIncrement)
                {
                    SQLComm += " where not exists (select * from " + TableName + " where " + tblFields.Rows[0]["Column_Name"].ToString() + "=" + Code + ")";
                }

                objConnect.NonQuery(SQLComm);
            }
        }
        public void UpdateRowInSysTable(string TableName, string Code, string Desc, bool isNumeric)
        {
            SQLComm = "select Column_Name from vAllSysTablesColumns where Table_name='" + TableName.Trim() + "' order by Ordinal_Position";
            DataTable tblFields = objConnect.GetProps(SQLComm).Tables[0];
            if (tblFields.Rows.Count > 1)
            {
                SQLComm = "update " + TableName + " set " + tblFields.Rows[1]["Column_Name"].ToString() + "='" + Desc.Trim().Replace("'", "''") + "' ";
                if (!isNumeric)
                    Code = "'" + Code.Trim().Replace("'", "''") + "'";
                SQLComm += " where " + tblFields.Rows[0]["Column_Name"].ToString() + "=" + Code;
                objConnect.NonQuery(SQLComm);
            }
        }
        public bool DeleteRowFromSysTable(string TableName, string Code, bool isNumeric)
        {
            SQLComm = "select top 1 Column_Name from vAllSysTablesColumns where Table_name='" + TableName.Trim() + "' order by Ordinal_Position";  //get field code
            DataTable tblCodeField = objConnect.GetProps(SQLComm).Tables[0];
            if (tblCodeField.Rows.Count > 0)
            {
                if (!isNumeric)
                    Code = "'" + Code.Replace("'", "''") + "'";
                SQLComm = "select * from Events where " + tblCodeField.Rows[0]["Column_Name"].ToString() + "=" + Code;
                if (objConnect.GetProps(SQLComm).Tables[0].Rows.Count > 0) //exists in events
                    return false;
                else
                    SQLComm = "delete from " + TableName + " where " + tblCodeField.Rows[0]["Column_Name"].ToString() + "=" + Code;
            }

            return true;
        }
        #endregion

        #region Tbl_SugLetters Manage

        public DataSet GetLetters(string LetterName)
        {
            SQLComm = "select * from Tbl_SugLetters  where isdeleted=0";
            if (LetterName.Trim().Length > 0)
                SQLComm += " and LetterName like '%" + LetterName + "%'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetLetterProps(int LetterID)
        {
            SQLComm = "select * from Tbl_SugLetters where LetterID=" + LetterID + " ; " +   //realtable
                      "select * from Tbl_SugLettersTemp where LetterID=" + LetterID;     //temptable
            return objConnect.GetProps(SQLComm);
        }
        public int AddLetter(string LetterName,string Body,string UserName)
        {
            SQLComm = "insert into Tbl_SugLetters (LetterName,LetterBody,UpdateUser) " +
                    " values ('" + LetterName.Replace("'", "''") + "',N'" + Body.Trim().Replace("'", "''") + "','" + UserName + "') ; "+
                    " select @@IDENTITY as LetterID ";
           DataTable tblResult=objConnect.GetProps(SQLComm).Tables[0];
           if (tblResult.Rows.Count > 0)
               return int.Parse(tblResult.Rows[0]["LetterID"].ToString());
           else
               return 0;
        }
        public void UpdateLetterName(int LetterID, string LetterName,string UserName)
        {
            SQLComm = "update Tbl_SugLetters set LetterName='" + LetterName.Replace("'","''")+ "',UpdateUser='" + UserName.Replace("'", "''") +
                       "',UpdateDate=getdate()  where LetterID=" + LetterID;
            objConnect.NonQuery(SQLComm);
        }
        public void UpdateLetterBody(int LetterID, string Body, string UserName)
        {
            SQLComm = "insert into Tbl_SugLettersTemp(LetterID, LetterBody, UpdateDate, UpdateUser) " +
                    " select LetterID, LetterBody, UpdateDate, UpdateUser from Tbl_SugLetters where Tbl_SugLetters.LetterID="+LetterID+
                    " and not exists( select * from Tbl_SugLettersTemp where Tbl_SugLettersTemp.LetterID="+LetterID+") ; ";
            SQLComm += " update Tbl_SugLettersTemp set  LetterBody=N'" + Body.Trim().Replace("'", "''") +"',UpdateUser='"+UserName.Replace("'","''")+
                       "',UpdateDate=getdate()  where LetterID=" + LetterID;

            objConnect.NonQuery(SQLComm);
        }
        public void PublishLetter(int LetterID,string UserName)
        {
            SQLComm = "exec spLetterPublishing " + LetterID + ",'" + UserName.Replace("'", "''") +"'";
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetLetterPropsWithTemplate(int LetterID,bool isPreview,int MosadCode)
        {
            if (isPreview)
            {
                SQLComm = "select * from Tbl_SugLettersTemp where LetterID=" + LetterID + " ; " +   //realtable
                          "select * from Tbl_SugLettersParameters where LetterID=" + LetterID + " ; " +   //paramsTable
                         " select * from Tbl_SugLettersHeadersFooters where MosadCode=" + MosadCode;   // header and footer   
            }
            else
            {
                SQLComm = "select * from Tbl_SugLetters where LetterID=" + LetterID + " ; " +   //realtable
                          "select * from Tbl_SugLettersParameters where LetterID=" + LetterID + " ; " +   //paramsTable
                         " select * from Tbl_SugLettersHeadersFooters where MosadCode=" + MosadCode;   // header and footer   
            }
            return objConnect.GetProps(SQLComm);
        }

        public void AddHeaderFooter(int MosadCode,string HeaderBody,string FooterBody ,string UserName)
        {
            SQLComm = "insert into Tbl_SugLettersHeadersFooters (MosadCode, LetterHeader, LetterFooter,UpdateUser) " +
                    " select " + MosadCode + ",N'" + HeaderBody.Trim().Replace("'", "''") + "',N'" + FooterBody.Trim().Replace("'", "''") + "','" + UserName +
                    "' where not exists (select * from Tbl_SugLettersHeadersFooters where MosadCode="+MosadCode+")  ";
                   
           objConnect.NonQuery(SQLComm);
          
        }
        public void UpdateHeaderFooter(int MosadCode, string HeaderBody, string FooterBody, string UserName)
        {
            SQLComm = "update Tbl_SugLettersHeadersFooters set LetterHeader=N'" + HeaderBody.Replace("'", "''") + "',LetterFooter=N'" + FooterBody.Replace("'", "''") + 
                        "',UpdateUser='" + UserName.Replace("'", "''") + "',UpdateDate=getdate()  where MosadCode=" + MosadCode;
            objConnect.NonQuery(SQLComm);
        }
        public DataSet GetHeaderFooterForMosad(int MosadCode)
        {
            SQLComm = "select * from Tbl_SugLettersHeadersFooters where MosadCode=" + MosadCode; 
            return objConnect.GetProps(SQLComm);

        }
        public DataSet GetLettersForAction(string ActionCode)
        {
            SQLComm = "select * from Tbl_ActionToSugLetter where ActionCode='" + ActionCode + "'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetParamValuesForLetter(string ResultViewName, string [] whereCase)
        {
            string Where="";
            if (whereCase.Length > 0)
            {
                Where = " where ";
                for (int i = 0; i < whereCase.Length; i++)
                {
                    if (whereCase[i].ToLower().IndexOf("printtype")==-1)
                    {
                        Where += i == 0 ? whereCase[i] : " and " + whereCase[i];
                    }
                }
            }
            SQLComm = "select * from "+ResultViewName+Where;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

       

        #region WS Tables manage
        public DataSet GetFileTypesForArchive()
        {
            SQLComm = "select * from Tbl_WSFilesLocationSugFile order by FileTypeDesc";
            return objConnect.GetProps(SQLComm);

        }
        public DataSet GetArchives(int HospitalCode)
        {
            SQLComm = "select distinct SiteCode, SiteName from Tbl_WSFilesLocationSites where HospitalCode=" + HospitalCode + " order by SiteName";
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region File Types Manage
        public DataSet GetFileTypesForSystem(int SystemCode)
        {
            SQLComm = "select * from Tbl_SugFile where SystemCode="+SystemCode;

            return objConnect.GetProps(SQLComm);
        }
        public void AddFileType(int SystemCode, int Code, string Desc)
        {
            SQLComm = "insert into Tbl_SugFile (SystemCode,FileType, FileTypeDesc ) select " + SystemCode + "," + Code + ",'" + Desc.Replace("'", "''") + "'";
                SQLComm += " where not exists (select * from Tbl_SugFile  where FileType=" + Code + " and SystemCode="+SystemCode+")";
                objConnect.NonQuery(SQLComm);
           
        }
        public void UpdateFileType(int SystemCode, int Code, string Desc)
        {
              SQLComm = "update Tbl_SugFile set FileTypeDesc='" + Desc.Trim().Replace("'", "''") + "' ";
              SQLComm += " where FileType=" + Code + " and SystemCode="+SystemCode;
                objConnect.NonQuery(SQLComm);
        }
        public void DeleteFileType(int SystemCode, int Code)
        {
            SQLComm = "delete from Tbl_SugFile  where FileType=" + Code + " and SystemCode=" + SystemCode;
        }
        #endregion

        #region Tbl_RequirementsCopiers Manage

        public DataSet GetAllCopierForMosad(int Mosad)
        {
            SQLComm = "select * from Tbl_RequirementsCopiers where mosad="+Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public void AddCopier(int Mosad, string Name,int isActive)
        {
            SQLComm = "insert into Tbl_RequirementsCopiers (CopierName, Mosad, isActive) " +
                    " values( '" + Name.Trim().Replace("'", "''") + "',"+Mosad+","+isActive+")";
            objConnect.NonQuery(SQLComm);
        }

        public void UpdateCopier(int CopierCode, string Name, int isActive)
        {
            SQLComm = "update Tbl_RequirementsCopiers set  CopierName='" + Name.Trim().Replace("'", "''") +
                        "' , isActive="+isActive+" where CopierCode=" + CopierCode;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_SugRequestReason Manage

        public DataSet GetAllReasons()
        {
            SQLComm = "select * from vTbl_SugRequestReason ";
            return objConnect.GetProps(SQLComm);
        }
        public void AddReason(string ReasonDesc, int RequestStatus, int isManual, string ReasonDescLetter)
        {
            SQLComm = "insert into Tbl_SugRequestReason (ReasonCode,ReasonDesc, RequestStatus,  isManual,  ReasonDescLetter) " +
                    " values((select max(ReasonCode)+1 from Tbl_SugRequestReason), '" + ReasonDesc.Trim().Replace("'", "''") + "'," + RequestStatus + "," + isManual + ",'" + ReasonDescLetter.Trim().Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }

        public void UpdateReason(int ReasonCode, string ReasonDesc, int RequestStatus, int isManual, string ReasonDescLetter)
        {
            SQLComm = "update Tbl_SugRequestReason set  ReasonDesc='" + ReasonDesc.Trim().Replace("'", "''") +
                        "' ,ReasonDescLetter='" + ReasonDescLetter.Trim().Replace("'", "''") +
                        "' , RequestStatus=" + RequestStatus + ", isManual=" + isManual + " where ReasonCode=" + ReasonCode;

            objConnect.NonQuery(SQLComm);
        }
        #endregion

        #region Tbl_Doctors Manage
        public DataSet GetAllDoctors()
        {
            SQLComm = "select * from vTbl_DoctorsMain order by DoctorName ";
            return objConnect.GetProps(SQLComm);
        }
        
        //public DataSet GetDoctorProps(int DoctorCode)
        //{
        //    SQLComm = "select * from vTbl_DoctorsMain where DoctorID=" + DoctorCode;
        //    return objConnect.GetProps(SQLComm);
        //}
        #endregion

        public DataSet GetDPTTables()
        {
            SQLComm = "select * from vAllDPTTables";
            return objConnect.GetProps(SQLComm);

        }

        public DataSet GetAccidentTypes()
        {
            SQLComm = "select * from Tbl_SugAccidents";
            return objConnect.GetProps(SQLComm);
        }

        #region Tbl_WServicesUrlsForMosad Manage
        public DataSet GetAllWsUrls()
        {
            SQLComm = "select * from vTbl_WServicesUrlsForMosad";
            return objConnect.GetProps(SQLComm);
        }

        #endregion
        public DataSet GetStatusGilayonTypes()
        {
            SQLComm = "select StatusGilaion,StatusGilaionDesc from Tbl_SugStatusGilayon";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetStatusHavhanotTypes()
        {
            SQLComm = "select StatusHavhanot,StatusHavhanotDesc from Tbl_SugStatusHavhanot";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetLogicalPlacement(int MosadDemog)
        {
            SQLComm = "select  * from vTbl_FileLogicPlacementHosp where MosadDemogCode=" + MosadDemog;
            return objConnect.GetProps(SQLComm);
        }
        public bool IsHoliday(DateTime date)
        {
            SqlCommand cmd = new SqlCommand("spCheckHoliday", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("Date", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = date;

            DataSet dsResult = objConnect.Execute(cmd);
            return int.Parse(dsResult.Tables[0].Rows[0][0].ToString()) == 1;
        }
        public DataSet GetHolidays()
        {
            SqlCommand cmd = new SqlCommand("spGetHolidays", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);
          
        }

        #region TZ black List manage
        public string CheckTZInBlackList(long TZNumber)
        {
            SQLComm = "exec spCheckTZNumberInBlackList @TZNumber=" + TZNumber;
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            return tblResult.Rows[0]["Message"].ToString();
        }

        public DataSet GetTZInBlackListProps(long TZNumber)
        {
            SQLComm = "exec spGetTZInBlackListProps @TZNumber=" + TZNumber;
            return objConnect.GetProps(SQLComm);
        }
        #endregion
        #region Tbl_FileManagementWorkers Manage

        public DataSet GetAllFileManageWorkersForMosad(int Mosad)
        {
            SQLComm = "select RowID, Mosad, WorkerName, Email, Phone, PhonePrefix, Fax, FaxPrefix, UserName, isActive, case when isActive=1 then 'פעיל' else 'לא פעיל' end as  isActiveDesc from Tbl_FileManagementWorkers where mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public void AddFileManageWorkers(int Mosad, string Name, string Mail, string Phone, string PhonePref, string Fax, string FaxPref,string UserName)
        {
            SQLComm = "insert into Tbl_FileManagementWorkers (Mosad, WorkerName, Email, Phone, PhonePrefix, Fax, FaxPrefix,isActive,username) " +
                    " values( " + Mosad + ",'" + Name.Trim().Replace("'", "''") + "','" + Mail.Trim().Replace("'", "''") + "','" + Phone.Trim().Replace("'", "''") +
                     "','" + PhonePref.Trim().Replace("'", "''") + "','" + Fax.Trim().Replace("'", "''") + "','" + FaxPref.Trim().Replace("'", "''") + "',1,'" + UserName.Trim().Replace("'", "''") + "')";
            objConnect.NonQuery(SQLComm);
        }

        public void UpdateFileManageWorkers(int RowID, string WorkerName, string Mail, string Phone, string PhonePref, string Fax, string FaxPref,int isActive,string userName)
        {
            SQLComm = "update Tbl_FileManagementWorkers set WorkerName='" + WorkerName.Trim().Replace("'", "''") + "', Email='" + Mail.Trim().Replace("'", "''") +
                                      "', Phone='" + Phone.Trim().Replace("'", "''") + "', PhonePrefix='" + PhonePref.Trim().Replace("'", "''") + "', Fax='" + Fax.Trim().Replace("'", "''") +
                                      "', FaxPrefix='" + FaxPref.Trim().Replace("'", "''") + "',isActive=" + isActive + " ,username='" + userName.Trim().Replace("'", "''") + "' where RowID=" + RowID;

            objConnect.NonQuery(SQLComm);
        }


        public DataSet GetAllFileTypesForWorkers(int WorkerID)
        {
            SQLComm = "exec spGetAllFileTypesForWorkers @WorkerRowID=" + WorkerID;
            return objConnect.GetProps(SQLComm);
        }
        public void AddFileTypesToWorker(int WorkerID, int FileType)
        {
            SQLComm = "insert into Tbl_FileManagementWorkersToSugFiles (WorkerRowID, FileType) " +
                    " select " + WorkerID + "," + FileType + " where not exists (select * from Tbl_FileManagementWorkersToSugFiles A where A.WorkerRowID=" + WorkerID + " and A.FileType=" + FileType + ")";
            objConnect.NonQuery(SQLComm);
        }

        public void RemoveFileTypeFromWorker(int WorkerID, int FileType)
        {
            SQLComm = "delete from  Tbl_FileManagementWorkersToSugFiles where WorkerRowID=" + WorkerID +" and FileType="+FileType;

            objConnect.NonQuery(SQLComm);
        }
        #endregion
        
        #region Mor Services Manage
        public DataSet GetMorServices()
        {
            SQLComm = "exec spGetMorServices ";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetMorServicesHistory(int ServiceCode)
        {
            SQLComm = "exec spGetMorServicesHistory @ServiceCode="+ServiceCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetMorServicesForRequester(long RequesterID)
        {
            SQLComm = "exec spGetMorServicesForRequester @RequesterID="+RequesterID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetMorMahozotForRequester(long RequesterID,int ServiceCode,int LogicMosad)
        {
            SQLComm = "exec spGetMorMahozotForRequester @RequesterID=" + RequesterID+" , @ServiceCode="+ServiceCode+",@LogicMosad="+LogicMosad;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetMorServicesTaarifimForRequester(long RequesterID, int ServiceCode)
        {
            SQLComm = "exec spGetMorServicesTaarifimForRequester @RequesterID=" + RequesterID + " , @ServiceCode=" + ServiceCode;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetMorMahozotForRequesterHistory(long RequesterID, int ServiceCode, int Mosad)
        {
            SQLComm = "exec spGetMorMahozotForRequesterHistory @RequesterID=" + RequesterID + " , @ServiceCode=" + ServiceCode + ",@Mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetMorServicesRequesterHistory(int ServiceCode, long RequesterID)
        {
            SQLComm = "exec spGetMorServicesRequesterHistory @ServiceCode=" + ServiceCode+",@RequesterID="+RequesterID;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region Tbl_HospArchiveList Manage
        public DataSet GetAllHospArchives()
        {
            SQLComm = "select * from vTbl_HospArchiveList order by ArchiveName";
            return objConnect.GetProps(SQLComm);
        }
       
        #endregion

        public DataSet GetSugDeleteReasons()
        {
            SqlCommand cmd = new SqlCommand("select 0 as DeleteReasonCode, '' as DeleteReasonDesc union select DeleteReasonCode, DeleteReasonDesc from Tbl_SugDeleteReasons order by DeleteReasonDesc", objConnect.GetConn());
                             
            return objConnect.Execute(cmd);
        }

        #region Tbl_VAT

        public DataSet GetVATList()
        {
            SqlCommand cmd = new SqlCommand("spGetVATList", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            
            return objConnect.Execute(cmd);
        }

        public void AddVAT(float VAT, DateTime EntryDate, string UpdateUser)
        {
            SqlCommand cmd = new SqlCommand("spAddVAT", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("VAT", SqlDbType.Decimal);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = VAT;
            cmd.Parameters.Add("EntryDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = EntryDate;
            cmd.Parameters.Add("UpdateDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DateTime.Now;
            cmd.Parameters.Add("UpdateUser", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UpdateUser;

            objConnect.Execute(cmd);
        }

        public void UpdateVAT(int RecordId, float VAT, DateTime EntryDate, string UpdateUser)
        {
            SqlCommand cmd = new SqlCommand("spUpdateVAT", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RecordId", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RecordId;
            cmd.Parameters.Add("VAT", SqlDbType.Decimal);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = VAT;
            cmd.Parameters.Add("EntryDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = EntryDate;
            cmd.Parameters.Add("UpdateDate", SqlDbType.DateTime);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DateTime.Now;
            cmd.Parameters.Add("UpdateUser", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UpdateUser;

            objConnect.Execute(cmd);
        }

        public void DeleteVAT(int RecordId)
        {
            SqlCommand cmd = new SqlCommand("spDeleteVAT", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("RecordId", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RecordId;            

            objConnect.Execute(cmd);
        }

        #endregion

        #region Demography Data
            public DataSet GetPatientProperties(long TZNumber)
            {
                SQLComm = "select TZNumber,FirstName, LastName from DemographyData where TZNumber=" + TZNumber;
                return objConnect.GetProps(SQLComm);
            }
        #endregion

        #region Tbl_Requesters Manage

            public DataSet GetAllRequesters()
            {
                SQLComm = "select * from vTbl_Requesters where RequesterGroup in (2,5,9) and isDeleted = 0";
                return objConnect.GetProps(SQLComm);
            }
            public DataSet GetAllRequestersPerMosadAndGroupForSearch(int MosadCode, byte RequesterGroup, string SearchText, int RowCount)
            {
                int Code = 0;
                int.TryParse(SearchText, out Code);
                if (Code == 0)   // string 
                    SQLComm = "select top " + RowCount + " * from vTbl_Requesters where Mosad=" + MosadCode + " and RequesterGroup=" + RequesterGroup + " and RequesterName like '%" + SearchText.Replace("'", "''") + "%' order by RequesterName";
                else
                    SQLComm = "select  top " + RowCount + " * from vTbl_Requesters where Mosad=" + MosadCode + " and RequesterGroup=" + RequesterGroup + " and cast(RequesterCode as varchar(10)) like '%" + SearchText + "%' order by RequesterCode";
                return objConnect.GetProps(SQLComm);
            }                        
            public void UpdateRequester(int RequesterRowID, string RequesterName)
            {
                SQLComm = "update  Tbl_Requesters set  RequesterName='" + RequesterName.Trim().Replace("'", "''") + "' where  RequesterRowID=" + RequesterRowID;
                objConnect.NonQuery(SQLComm);
            }
            public DataSet GetRequestersForSearch(string SearchText, int RowCount)
            {
                SQLComm = "select top " + RowCount + " * from Tbl_Requesters where RequesterName like '%" + SearchText.Replace("'", "''") + "%' order by RequesterName";
                return objConnect.GetProps(SQLComm);
            }
            public int GetRequesterRowIdByName(string RequesterName)
            {
                SQLComm = "select * from Tbl_Requesters where RequesterName='" + RequesterName.Replace("'", "''") + "'";
                DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
                if (tblResult.Rows.Count > 0)
                    return int.Parse(tblResult.Rows[0]["RequesterRowID"].ToString());
                else
                    return 0;
            }
            public DataSet GetRequesterByCode(int Mosad, int RequesterCode)
            {
                SqlCommand cmd = new SqlCommand("spGetRequesterByCode", objConnect.GetConn());
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("MosadCode", SqlDbType.Int);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
                cmd.Parameters.Add("RequesterCode", SqlDbType.Int);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = RequesterCode;                

                return objConnect.Execute(cmd);
            }
            public DataSet GetRequesterForCheck(int Mosad, int RequesterCode)
            {
                SQLComm = "select  RequesterRowID, RequesterName   from Tbl_Requesters   where  Mosad = " + Mosad + " and RequesterCode =" + RequesterCode;
                return objConnect.GetProps(SQLComm);
            }
        #endregion

        #region TZ Mator manage
            public string CheckTZInMator(long TZNumber)
            {
                SQLComm = "exec spCheckTZNumberInMator @TZNumber=" + TZNumber;
                DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
                return tblResult.Rows[0]["Message"].ToString();
            }
        #endregion

            #region Tbl_RequestersSub Manage

            public DataSet GetAllRequestersSub()
            {
                SQLComm = "select * from vTbl_RequestersSub where isDeleted = 0";
                return objConnect.GetProps(SQLComm);
            }
            public DataSet GetAllRequestersSubPerRequesterForSearch(int RequesterRowID, string SearchText, int RowCount)
            {
                int Code = 0;
                int.TryParse(SearchText, out Code);
                if (Code == 0)   // string 
                    SQLComm = "select top " + RowCount + " * from vTbl_RequestersSub where RequesterRowID = " + RequesterRowID + " and RequesterSubName like '%" + SearchText.Replace("'", "''") + "%' and isDeleted = 0 order by RequesterSubName";
                else
                    SQLComm = "select  top " + RowCount + " * from vTbl_RequestersSub where RequesterRowID = " + RequesterRowID + " and cast(RequesterSubRowID as varchar(10)) like '%" + SearchText + "%' and isDeleted = 0 order by RequesterSubRowID";
                return objConnect.GetProps(SQLComm);
            }
            public void UpdateRequesterSub(int RequesterSubRowID, string RequesterSubName)
            {
                SQLComm = "update  Tbl_RequestersSub set  RequesterSubName='" + RequesterSubName.Trim().Replace("'", "''") + "' where  RequesterSubRowID=" + RequesterSubRowID;
                objConnect.NonQuery(SQLComm);
            }
            public DataSet GetRequestersSubForSearch(string SearchText, int RowCount)
            {
                SQLComm = "select top " + RowCount + " * from Tbl_RequestersSub where RequesterSubName like '%" + SearchText.Replace("'", "''") + "%' and isDeleted = 0 order by RequesterSubName";
                return objConnect.GetProps(SQLComm);
            }
            public int GetRequesterSubRowIdByName(string RequesterSubName)
            {
                SQLComm = "select * from Tbl_RequestersSub where RequesterSubName='" + RequesterSubName.Replace("'", "''") + "' and isDeleted = 0";
                DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
                if (tblResult.Rows.Count > 0)
                    return int.Parse(tblResult.Rows[0]["RequesterSubRowID"].ToString());
                else
                    return 0;
            }
            public DataSet GetRequesterSubByCode(int RequesterSubRowID)
            {
                SqlCommand cmd = new SqlCommand("spGetRequesterSubByCode", objConnect.GetConn());
                cmd.CommandType = CommandType.StoredProcedure;
                
                cmd.Parameters.Add("RequesterSubRowID", SqlDbType.Int);
                cmd.Parameters[cmd.Parameters.Count - 1].Value = RequesterSubRowID;

                return objConnect.Execute(cmd);
            }
        #endregion

        #region Entity Locking Module
        public bool CheckIfEntityLocked(int EntityType,long EntityID, string UpdateUser,out string Message)
        {
            Message = "";
            SqlCommand cmd = new SqlCommand("spEntityLockingCheckStatus", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("EntityType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = EntityType;
            cmd.Parameters.Add("EntityID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = EntityID;
            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UpdateUser;

            DataSet dsResult= objConnect.Execute(cmd);
            if (dsResult.Tables.Count > 0)
                if(dsResult.Tables[0].Rows[0]["Locked"].ToString().Equals("1"))
                {
                    Message = dsResult.Tables[0].Rows[0]["ErrMessage"].ToString();
                    return true;
                }
                else
                    return false ;
            else
                return false;
        }
        public void UnlockEntity( string UpdateUser)
        {
            SqlCommand cmd = new SqlCommand("spEntityLockingUnlock", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("UserName", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = UpdateUser;

            objConnect.Execute(cmd);
        }
        //public void UnlockEntity(int EntityType, long EntityID, string UpdateUser)
        //{
        //    SqlCommand cmd = new SqlCommand("spEntityLockingUnlock", objConnect.GetConn());
        //    cmd.CommandType = CommandType.StoredProcedure;

        //    cmd.Parameters.Add("EntityType", SqlDbType.Int);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = EntityType;
        //    cmd.Parameters.Add("EntityID", SqlDbType.BigInt);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = EntityID;
        //    cmd.Parameters.Add("UserName", SqlDbType.VarChar);
        //    cmd.Parameters[cmd.Parameters.Count - 1].Value = UpdateUser;

        //    objConnect.Execute(cmd);
        //}
        #endregion

        public DataSet GetAllSystemErrorMessages()
        {
            SqlCommand cmd = new SqlCommand("spGetAllSystemErrorMessages", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);

        }


        public DataSet GetSystemsForUser(string UserName)
        {
            SqlCommand cmd = new SqlCommand("spGetSystemsForUser", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@UserName", UserName);
             return objConnect.Execute(cmd);
        }

        public void AddDemogRequestToLog(string MosadName,string UserName,short DemogDataType , long TZNumber ,int CheckDigit)
        {
            SqlCommand cmd = new SqlCommand("spAddDemogRequestToLog", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@MosadName", MosadName);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@DemogDataType", DemogDataType);
            cmd.Parameters.AddWithValue("@TZNumber", TZNumber);
            cmd.Parameters.AddWithValue("@CheckDigit", CheckDigit);
            objConnect.ExecuteNonQuery(cmd);
        }

    }
}
