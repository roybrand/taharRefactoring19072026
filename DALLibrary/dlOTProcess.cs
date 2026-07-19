using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;

namespace DALLibrary
{
    public class dlOTProcess
    {

        protected DBConnect objConnect;
        protected string SQLComm = "";
        public dlOTProcess()
        {
            objConnect = new DBConnect();
        }

        public DataSet GetDocDataForPDFConverting(long DocRowID,string DocTableName)
        {
            


            SqlCommand cmd = new SqlCommand("spGetDocDataForPDFConverting", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("DocRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DocRowID;
            cmd.Parameters.Add("DocTableName", SqlDbType.VarChar,50);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DocTableName;
          

            return objConnect.Execute(cmd);
        }
        public  void UpdateDocsPropsinDB(DataRow CurrentDocRow, string FileName, long OT_GUID)
        {
            SqlCommand cmd = new SqlCommand("spOTUpdateFileNameAndGUIDinDoc", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("@SourceRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = CurrentDocRow["RowID"].ToString();
            cmd.Parameters.Add("@SourceTableName", SqlDbType.VarChar, 50);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = CurrentDocRow["SourceTableName"].ToString();
            cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 100);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FileName;
            cmd.Parameters.Add("@OT_GUID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OT_GUID;
           
            objConnect.ExecuteNonQuery(cmd);
        }
        public DataSet isFileNameBelongsToOT_GUID(int TableCode, string FileName, long OT_GUID)
        {



            SqlCommand cmd = new SqlCommand("spisFileNameBelongsToOT_GUID", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("@SourceTableCode", SqlDbType.Int);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = TableCode;
            cmd.Parameters.Add("@FileName", SqlDbType.VarChar, 100);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = FileName;
            cmd.Parameters.Add("@OT_GUID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = OT_GUID;


            return objConnect.Execute(cmd);
        }
        public DataSet GetMedDocPDFToOT(long DocRowID,long RequirementRowID)
        {

            SqlCommand cmd = new SqlCommand("spGetMedDocPDFToOT", objConnect.GetConn());
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("DocRowID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = DocRowID;
            cmd.Parameters.Add("CurrentRequiremntID", SqlDbType.BigInt);
            cmd.Parameters[cmd.Parameters.Count - 1].Value = RequirementRowID;


            return objConnect.Execute(cmd);
        }
    }
}
