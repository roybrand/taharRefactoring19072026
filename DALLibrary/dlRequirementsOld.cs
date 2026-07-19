using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using DALLibrary.DataSets;


namespace DALLibrary
{
    public class dlRequirementsOld
    { 
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlRequirementsOld()
        {
            objConnect = new DBConnect();
        }
        // create new Requirement 
        public long    CreateRequirement(dsRequirements.RequirementsRow tmpRow)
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
           

            SQLComm = "insert into Requirements (RequestID, RequirementNumber,Date4PaymentLetter," +
                    " UnitCode, DoctorLicenseNumber, FileType, DeliveryType, PaymentType, Status, InnerStatus, PrintOptionCode," +
                       " Comments, isAutoLetterDevelope, DaysToClinicRecieve, ClientRecievingDate, UpdateUser, CreateUser,MainTarifCost,CommentToUnit,CommentToRequester,FileFromDate,FileToDate,SystemCode,CopierCode,PDFContactPerson,PageQty,DiscountPersent,UrgenTaarifType,DoctorID,FromClinicReceiveDate,isInternal,SugMirpaaMikumFileGroup,PagesCost,FreePagesQy) values (" +
                       tmpRow.RequestID + ",(select isnull(max(RequirementNumber),0)+1 from Requirements where RequestID=" + tmpRow.RequestID + "  and RequirementParentID=0)," +
                       strDate4PaymentLetter + "," + tmpRow.UnitCode + "," + tmpRow.DoctorLicenseNumber + "," + tmpRow.FileType +
                       "," + tmpRow.DeliveryType + "," + tmpRow.PaymentType + "," + tmpRow.Status + "," + tmpRow.InnerStatus + "," + tmpRow.PrintOptionCode +
                       ",'" + tmpRow.Comments.Replace("'", "''") + "'," + tmpRow.isAutoLetterDevelope + "," + tmpRow.DaysToClinicRecieve +
                       "," + strClientRecievingDate + ",'" + tmpRow.UpdateUser.Replace("'", "''") + "','" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.MainTarifCost +
                       ",'" + tmpRow.CommentToUnit.Replace("'", "''") + "','" + tmpRow.CommentToRequester.Replace("'", "''") + "'," + strFileFromDate + "," + strFileToDate + "," + tmpRow.SystemCode + "," + tmpRow.CopierCode + ",'" + tmpRow.PDFContactPerson.Replace("'", "''") + "',"+tmpRow.PageQty+","+tmpRow.DiscountPersent+","+tmpRow.UrgenTaarifType+","+tmpRow.DoctorID+","+strClinicReceiveDate+","+tmpRow.isInternal+","+tmpRow.SugMirpaaMikumFileGroup+","+tmpRow.PagesCost+","+tmpRow.FreePagesQy+") ; " +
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
                    ",PagesCost=" + tmpRow.PagesCost +",FreePagesQy=" + tmpRow.FreePagesQy +" where RequirementID=" + tmpRow.RequirementID +" ; " +
                    " exec spChangeRequirementStatus @RequirementID=" + tmpRow.RequirementID +
                                ",@InnerStatus=" + tmpRow.InnerStatus + ",@UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") + "'";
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
                      ",@RequirementID=" + tmpRow.RequirementID+
                      ",@PageCost="+tmpRow.PagesCost;

            //SQLComm = "update Requirements set PaymentType=" + tmpRow.PaymentType +
            //         ", UpdateUser='" + tmpRow.UpdateUser.Replace("'", "''") +
            //        "',MainTarifCost=" + tmpRow.MainTarifCost +
            //       ",PageQty=" + tmpRow.PageQty + ",UrgenTaarifType=" + tmpRow.UrgenTaarifType + " where RequirementID=" + tmpRow.RequirementID;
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

        public void UpdateRequestedFileTypes(long RequirementID, string[] FileList)
        {
            SQLComm = "delete from RequirementRequestedFileTypes where RequirementID=" + RequirementID+" ; ";
            for (int i = 0; i < FileList.Length; i++)
            {
                SQLComm += "insert into RequirementRequestedFileTypes (RequirementID, FileType) values (" + RequirementID + "," + FileList[i] + ") ; ";
            }
            objConnect.NonQuery(SQLComm);
        }
        public void CreateRequirementsFromPhysioTherapy(long RequestID, string[] Units, string UserName, string FromDate, string Todate, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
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
                    "' ,@RecieveDate=" + strRecieveDate + ", @DaysToRecieve=" + DaysToRecieve + ",@UrgenTaarifPref=" + UrgenTaarifPref + ",@UrgenTaarifType=" + UrgenType; 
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

        public void CreateRequirementsFromCommunityVisits(long RequestID, DataTable UnitVisits, string UserName, string FromDate, string Todate, DateTime RecieveDate, int DaysToRecieve, decimal UrgenTaarifPref, int UrgenType)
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

            foreach (DataRow myRow in UnitVisits.Rows)
            {
                SQLComm += "exec spCreateRequirementsFromCommunityVisits @RequestID=" + RequestID + ", @UnitCode=" + myRow["UnitCode"].ToString() + ",@DoctorName='" + myRow["DoctorName"].ToString().Replace("'", "''") +
                                  "',@DoctorProfesion='" + myRow["DoctorProfesion"].ToString().Replace("'", "''") + "',@FromDate=" + FromDate + ",@ToDate=" + Todate + ",@UserName='" + UserName.Replace("'", "''") + "',@DoctorLicense=" + myRow["DoctorLicense"].ToString() + ",@DoctorProfesionCode=" + myRow["DoctorProfesionCode"].ToString() + 
                                  ",@RecieveDate=" + strRecieveDate+", @DaysToRecieve="+DaysToRecieve+",@UrgenTaarifPref="+UrgenTaarifPref+",@UrgenTaarifType=" + UrgenType + " "; 
               
            }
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
        #region Nipuk Merukaz 
        public DataSet GetRequirementsForNipukMerukaz(int UnitCode, int InnerStatus)
        {
            SQLComm = "exec spGetRequirementsForNipukMerukaz @UnitCode=" + UnitCode + ",@InnerStatus=" + InnerStatus;
            //SQLComm = "select * from vRequirements where UnitCode=" + UnitCode +" and InnerStatus=" + InnerStatus;
            return objConnect.GetProps(SQLComm);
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

         public DataSet GetRequestersForPaymentReminder(int MosadCode,byte isDTMs)
         {
             SQLComm = "exec spGetRequestersForPaymentReminder  @Mosad=" + MosadCode+",@isDTMs="+isDTMs;
             return objConnect.GetProps(SQLComm);

         }
         public DataSet GetPacientsForPrivetRequesterPaymentReminder(int MosadCode,int RequesterRowID)
          {
             SQLComm = "exec spGetPacientsForPrivetRequesterPaymentReminder  @Mosad=" + MosadCode + ",@RequesterRowID=" + RequesterRowID;
             return objConnect.GetProps(SQLComm);

         }
         public DataSet GetRequesterREquirementsForPaymentReminder(int RequesterRowID, int MosadCode, long TZNumber, byte isDTMs,int PayRequesterID)
         {

             SQLComm = "exec spGetRequesterREquirementsForPaymentReminder @RequesterRowID=" + RequesterRowID + ", @Mosad=" + MosadCode + ",@TZNumber=" + TZNumber + ",@isDTMs=" + isDTMs + ",@PayRequesterID=" + PayRequesterID;
             return objConnect.GetProps(SQLComm);

         }
         public DataSet GetPayRequestersForMainRequesterPaymentReminder(int MosadCode, int RequesterRowID)
         {
             SQLComm = "exec spGetPayRequestersForMainRequesterPaymentReminder  @Mosad=" + MosadCode + ",@RequesterRowID=" + RequesterRowID;
             return objConnect.GetProps(SQLComm);

         }
        #endregion


        #region PaymentRequrements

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
                case 1: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) "+
                                  " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'"+tmpRow.CreateUser.Replace("'","''")+"'," + tmpRow.PaymentStepType+ ")";
                    break;
                case 2: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, BankNumber, BranchNumber, CheckNumber, CheckDate, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.BankNumber + "," + tmpRow.BranchNumber + "," + tmpRow.CheckNumber + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 3: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, CardType, CardNumber, CardValidTo, CardHolderTZ, CardHolderName, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                    " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.CardType + "," + tmpRow.CardNumber + ",'" + tmpRow.CardValidTo.Replace("'", "''") + "'," + tmpRow.CardHolderTZ + ",'" + tmpRow.CardHolderName.Replace("'","''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 4: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 5: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, PostBank,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.PostBank.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                case 6: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, ClinicBill, Sum, CreateUser,  PaymentStepType) " +
                                " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ")";
                    break;
                case 7: SQLComm = " insert into  RequirementsPayments (RequirementID, PaymentType, BankAsmahta,  Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                   " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + ",'" + tmpRow.BankAsmahta.Replace("'", "''") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
                    break;
                default: break;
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
                case 2: SQLComm = " insert into  RequirementsPayments (RequestIDLevel, PaymentType, BankNumber, BranchNumber, CheckNumber, CheckDate, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.RequirementID + "," + tmpRow.PaymentType + "," + tmpRow.BankNumber + "," + tmpRow.BranchNumber + "," + tmpRow.CheckNumber + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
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
                default: break;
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
        public void UpdatePaymentKabala(int PaymentRowID, string ClinicBill)
        {
            SQLComm = "exec spUpdatePaymentKabala @PaymentRowID=" + PaymentRowID + ",@ClinicBill='" + ClinicBill+"'";
            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetRequirementsForPaymentReminderHosp(int PayReminderMerukazID, int Mosad)
        {
            SQLComm = "exec spGetRequirementsForPayReminderHosp @PayReminderMerukazID=" + PayReminderMerukazID + ",@Mosad=" + Mosad;
            return objConnect.GetProps(SQLComm);
        }
        #endregion

        #region DTM Managment
        //get list of Requirement by DTM
        public DataSet GetRequirementsListForDTM(long DTMCode)
        {
            SQLComm = "exec spGetRequirementsListForDTM @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetRequirementsListForDTMHosp(long DTMCode)
        {
            SQLComm = "exec spGetRequirementsListForDTMHosp @DTMCode=" + DTMCode;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDTMForRequester(int RequesterRowID, int Status, int DTMNumber,int MosadCode,string ClinicBill)
        {
            SQLComm = "select * from vDTM4RequirementsMerukaz where Mosad=" + MosadCode + " and RequesterRowID=" + RequesterRowID;  //DTMNumberMosad
            if (DTMNumber > 0)
                SQLComm = "select * from vDTM4RequirementsMerukaz where  Mosad=" + MosadCode + " and DTMNumberMosad=" + DTMNumber;
            else if (ClinicBill.Trim().Length > 0)
            {
                SQLComm = "select * from vDTM4RequirementsMerukaz where  Mosad=" + MosadCode + " and ClinicBill='" + ClinicBill.Replace("'","''") + "'";
            }
            else
            {
                SQLComm = "select * from vDTM4RequirementsMerukaz where  Mosad=" + MosadCode + " and RequesterRowID=" + RequesterRowID;  //DTMNumberMosad
                if (Status > 0)
                    SQLComm += " and DTMStatus=" + Status;
                else if (Status == -1 && ClinicBill.Trim().Length==0)   // all statuses for payment
                    SQLComm += " and DTMStatus not in (3,5)";   // payed canceled
            }
            return objConnect.GetProps(SQLComm);
        }
       
        //public void CreatePaymentForDTMMerukaz(int MosadCode, string UserName, string DTMIncludedXML,long DTMIDForPayment)
        //{
        //    SQLComm = "exec spCreateDTMPayment @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
        //                "',@DTMIncludedXML =N'" + DTMIncludedXML.Replace("'", "''") + "',@DTMIDForPayment=" + DTMIDForPayment;
        //    objConnect.NonQuery(SQLComm);
           
        //}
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
        public long CreateDTM(int MosadCode, string UserName, string RequirementsIncludedXML, int RequesterRowID)
        {
            SQLComm = "exec spCreateDTM @Mosad=" + MosadCode + ",@UserName='" + UserName.Replace("'", "''") +
                        "',@RequirementsIncludedXML =N'" + RequirementsIncludedXML.Replace("'", "''") +
                        "',@RequesterRowID=" + RequesterRowID;
            DataTable tblResult = objConnect.GetProps(SQLComm).Tables[0];
            if (tblResult.Rows.Count > 0)
                return long.Parse(tblResult.Rows[0]["NewDTMID"].ToString());
            else
                return 0;
        }
        public DataSet GetDTMStatusesByRequester(int MosadCode, int RequesterRowID)
        {
            SQLComm = " select -1 as DTMStatus,'כל הסטטוסים לתשלום' as DTMStatusDesc  union all select distinct DTMStatus, DTMStatusDesc from  dbo.vDTM4RequirementsMerukaz where Mosad=" + MosadCode;
            if (RequesterRowID > 0)
                SQLComm += " and 	RequesterRowID=" + RequesterRowID;
            return objConnect.GetProps(SQLComm);
        }
        public DataSet GetDTMRequesterByStatuses(int MosadCode, int StatusCode)
        {
            SQLComm = " select distinct RequesterRowID,RequesterName from  dbo.vDTM4RequirementsMerukaz where Mosad=" + MosadCode;
            if(StatusCode>0)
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
                case 2: SQLComm = " insert into  DTMPayments (DTMID, PaymentType, BankNumber, BranchNumber, CheckNumber, CheckDate, Sum, CreateUser,  PaymentStepType,ClinicBill) " +
                     " values (" + tmpRow.DTMID + "," + tmpRow.PaymentType + "," + tmpRow.BankNumber + "," + tmpRow.BranchNumber + "," + tmpRow.CheckNumber + ",'" + tmpRow.CheckDate.ToString("MM/dd/yyyy") + "'," + tmpRow.Sum + ",'" + tmpRow.CreateUser.Replace("'", "''") + "'," + tmpRow.PaymentStepType + ",'" + tmpRow.ClinicBill.Replace("'", "''") + "')";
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
                default: break;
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
            SQLComm = "exec spGetRequirementSearchDPTTablesOld @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            dsResult.Tables[1].TableName = "Requester";
            dsResult.Tables[2].TableName = "Status";
            dsResult.Tables[3].TableName = "StatusInner";
            dsResult.Tables[4].TableName = "Nohal";

            return dsResult;
        }

        //get list of request by search parameters
        public DataSet GetRequirementList(dsRequirementForSearchOld.RequirementForSearchParamsRow tmpRow)
        {
            if (tmpRow.ViewType == 1)
                SQLComm = "select * from vRequirements where RequirementParentID=0 and Mosad=" + tmpRow.Mosad;
            else
            {
                if (tmpRow.RequesterType == 2)
                {
                    SQLComm = "select RequesterName,count(*) as RowQty from vRequirements where Mosad=" + tmpRow.Mosad;
                }
                else
                {
                    SQLComm = "select UnitDesc,count(*) as RowQty from vRequirements where Mosad=" + tmpRow.Mosad;
                }
                
            }

            if(tmpRow.DateType==1)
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
            if (tmpRow.NohalType >0)
            {
                SQLComm += " and UrgenTaarifType=" + tmpRow.NohalType;
            }
            if (tmpRow.Status > 0)
            {
                SQLComm += " and Status=" + tmpRow.Status;
            }
            if (tmpRow.StatusInner > 0)
            {
                SQLComm += " and innerStatus=" + tmpRow.StatusInner;
            }

            if (tmpRow.ViewType == 2)
            {
                if (tmpRow.RequesterType == 2)
                {
                    SQLComm += "group by RequesterName";
                }
                else
                { SQLComm += "group by UnitDesc"; }
            }


            return objConnect.GetProps(SQLComm);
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
        public DataSet GetRequirementSonsList(dsRequirementForSearchOld.RequirementForSearchParamsRow tmpRow)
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
            if (tmpRow.NohalType > 0)
            {
                switch (tmpRow.NohalType)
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
                SQLComm += " and innerStatus=" + tmpRow.StatusInner;
            }

           

            return objConnect.GetProps(SQLComm);
        }
        #endregion

    }

}
