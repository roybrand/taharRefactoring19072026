using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;


namespace BL_MergePDFFilesForOrders
{

    public class dlPDFManage
    {
        protected DBConnect objConnect;

        protected string SQLComm = "";
        public dlPDFManage()
        {
            objConnect = new DBConnect();
        }
        // create new Requirement 
        public DataSet GetPDFilesForMerge()
        {
            SqlCommand cmd = new SqlCommand("spBL_GetPDFFilesForMerge", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            return objConnect.Execute(cmd);
        }
        public long WriteToLog(int ProccessAction,long LogID)
        {
            DataTable tblResult;
            SqlCommand cmd = new SqlCommand("spBL_PDfMergeWriteToLog", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@ProccessAction", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = ProccessAction;
            cmd.Parameters.Add("@ProccessType", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = 2; //  merge files 
            cmd.Parameters.Add("@LogID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = LogID;
            if (ProccessAction == 2) // end proccess
            {
                objConnect.ExecuteNonQuery(cmd);
                return LogID;
            }
            else
            {
                tblResult = objConnect.Execute(cmd).Tables[0];
                if (tblResult.Rows.Count > 0)
                    return long.Parse(tblResult.Rows[0]["NewLogID"].ToString());
                else
                    return 0;
            }
            
        }
        public void UpdateMergedFileForOrder(long OrderRowID,string FinalPDFFile)
        {
            SqlCommand cmd = new SqlCommand("spBL_UpdateMergedPDFFileForOrder", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@OrderRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OrderRowID;
            cmd.Parameters.Add("@MergedPDFFile", SqlDbType.VarChar);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FinalPDFFile; 
            objConnect.ExecuteNonQuery(cmd);
        }
        public void UpdateDocsPropsinDB(DataRow CurrentDocRow, string FileName, long OT_GUID)
        {
            SqlCommand cmd = new SqlCommand("spOTUpdateFileNameAndGUIDinDoc", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SourceRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = CurrentDocRow["OrderRowID"].ToString();
            cmd.Parameters.Add("@SourceTableName", SqlDbType.VarChar, 50);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = CurrentDocRow["SourceTableName"].ToString();
            cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 100);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FileName;
            cmd.Parameters.Add("@OT_GUID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OT_GUID;

            objConnect.ExecuteNonQuery(cmd);
        }
    }
}
