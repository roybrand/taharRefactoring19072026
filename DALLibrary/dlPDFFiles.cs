using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary.DataSets;
using System.Data;
using System.Data.SqlClient;

namespace DALLibrary
{
    public class dlPDFFiles
    {
        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlPDFFiles()
        {
            objConnect = new DBConnect();
        }

        //get specific request general info tab 
        public DataSet GetPDFList(int Mosad, int RequesterGroup, int RequesterRowID, long TZNumber, byte RowStatus, byte isHistory)
        {
            SQLComm = "exec spGetPDFForSearch @Mosad=" + Mosad + ",@RequesterGroup=" + RequesterGroup + ",@RequesterRowID=" + RequesterRowID +
                       ",@TZNumber=" + TZNumber + ",@RowStatus=" + RowStatus + ",@isHistory=" + isHistory;
             return objConnect.GetProps(SQLComm);
        }
        public void UpdatePDFRowStatus(long RowID,int Status,long RequirementID)
        {
            SQLComm = "exec spUpdatePDFListData @PDFStatus=" + Status + ",@RequirementID=" + RequirementID + ",@RowID="+RowID;
            objConnect.NonQuery(SQLComm);
        }

        public DataSet GetPDFForRequirement(string RequirementID)
        {
            SQLComm = "exec spGetPDFForRequirement @RequirementID=" + RequirementID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetRequirementsForPDFList(long TZNumber,long PDFRowID, long RequirementID)
        {
            SQLComm = "exec spGetRequirementsPDFForPerson @TZNumber=" + TZNumber + ",@PDFRowID=" + PDFRowID + ",@RequirementID=" + RequirementID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet GetPDFSearchDPTTables(int Mosad, int RequestGroup)
        {
            SQLComm = "exec spGetPDFSearchDPTTables @Mosad=" + Mosad + ",@RequesterGroup=" + RequestGroup;
            DataSet dsResult = objConnect.GetProps(SQLComm);
            dsResult.Tables[0].TableName = "RequesterGroup";
            dsResult.Tables[1].TableName = "Requester";
            dsResult.Tables[2].TableName = "RowStatus";
           
            return dsResult;
        }

        public DataSet OTUpdatePDFSourceDir(long PDFRowID)
        {
            SQLComm = "exec spOTUpdatePDFSourceDir @PDFRowID=" + PDFRowID;
            return objConnect.GetProps(SQLComm);
        }

        public DataSet OTCreatePDFRejectLetter(long RequirementID,string PDFFilePath)
        {
            SQLComm = "exec spOTCreatePDFRejectLetter @RequirementID=" + RequirementID+ ",@PDFFileName='"+ PDFFilePath.Replace("'","''") + "'";
            return objConnect.GetProps(SQLComm);
        }
        public DataSet BLUpdatePDFSourceDir(long PDFRowID, long OrderRowID)
        {
            SQLComm = "exec spBLUpdatePDFSourceDir @PDFRowID=" + PDFRowID + ",@OrderRowID=" + OrderRowID;
            return objConnect.GetProps(SQLComm);
        }

        public int GetInnerStatusByREquirmentid(long RequirementID)
        {
            int InnerStatus = 0;

            SqlCommand cmd = new SqlCommand("spGetInnerStatusByREquirmentid", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@RequirementID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequirementID;
            


            DataTable tblResult = objConnect.Execute(cmd).Tables[0];
            if (tblResult.Rows.Count > 0)
                int.TryParse(tblResult.Rows[0]["InnerStatus"].ToString(), out InnerStatus);
            return InnerStatus;
        }

        public long AttachPDFFileManualBySource(int InnerStatus, int requestergroup, int UserMosad, long FullTZNumber, long RequestID, long RequirementID, string PDFFullPath, byte PDFStatus, int kodmahoz)
        {
            long PDFRowID = 0;

            SqlCommand cmd = new SqlCommand("spAttachPDFFileManualBySource", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@InnerStatus", SqlDbType.Int).Value = InnerStatus;
            cmd.Parameters.Add("@requestergroup", SqlDbType.Int).Value = requestergroup;
            cmd.Parameters.Add("@UserMosad", SqlDbType.Int).Value = UserMosad;
            cmd.Parameters.Add("@FullTZNumber", SqlDbType.BigInt).Value = FullTZNumber;
            cmd.Parameters.Add("@RequestID", SqlDbType.BigInt).Value = RequestID;
            cmd.Parameters.Add("@RequirementID", SqlDbType.BigInt).Value = RequirementID;
            cmd.Parameters.Add("@PDFFullPath", SqlDbType.VarChar, 500).Value = PDFFullPath;
            cmd.Parameters.Add("@PDFStatus", SqlDbType.TinyInt).Value = PDFStatus;
            cmd.Parameters.Add("@SystemCode", SqlDbType.Int).Value = 430; // Fixed value
            cmd.Parameters.Add("@isNewPDFName", SqlDbType.Bit).Value = 1; // Fixed value
            cmd.Parameters.Add("@RealMachoz", SqlDbType.Int).Value = kodmahoz;
           

            DataTable tblResult = objConnect.Execute(cmd).Tables[0];
        if(tblResult.Rows.Count > 0)
        long.TryParse(tblResult.Rows[0]["NewPDFRowID"].ToString(), out PDFRowID);

            return PDFRowID;
        }


        public long AttachPDFFileManual(long RequirementID, string PDFFullPath)
        {
            long PDFRowID = 0;

            SqlCommand cmd = new SqlCommand("spAttachPDFFileManual", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@RequirementID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequirementID;
            cmd.Parameters.Add("@PDFFullPath", SqlDbType.VarChar,500);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = PDFFullPath;


           DataTable tblResult= objConnect.Execute(cmd).Tables[0];
            if (tblResult.Rows.Count > 0)
                long.TryParse(tblResult.Rows[0]["NewPDFRowID"].ToString(), out PDFRowID);
            return PDFRowID;
        }

        public DataSet GetPDFErrorList(int Mosad,  long TZNumber, DateTime FromDate, DateTime ToDate, int ErrorType)
        {
          
            SqlCommand cmd = new SqlCommand("spGetPDFFilesErrorLog", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@MainMosad", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = Mosad;
            cmd.Parameters.Add("@TZNumber", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = TZNumber;
            cmd.Parameters.Add("@FromDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FromDate;
            cmd.Parameters.Add("@ToDate", SqlDbType.Date);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ToDate;
            cmd.Parameters.Add("@ErrorType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ErrorType;


            return objConnect.Execute(cmd);
           
        }
        public DataSet GetPDFErrorDPTTables()
        {
            SqlCommand cmd = new SqlCommand("spGetPDFErrorDPTTables", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            DataSet dsresult = objConnect.Execute(cmd);
            dsresult.Tables[0].TableName = "ErrorType";
            return dsresult;
        }

        public void DeletePDFFileManual(long PDFRowID)
        {
            SqlCommand cmd = new SqlCommand("spDeletePDFFileManual", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;


            cmd.Parameters.Add("@PDFRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = PDFRowID;
          
        }
    }

}
