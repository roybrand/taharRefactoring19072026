using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using System.Data;

namespace BLLibrary
{
    public class blOTProcess
    {
        private dlOTProcess objHTMLFiles;
        public blOTProcess()
        {
            objHTMLFiles = new dlOTProcess();
        }
        public DataSet GetDocDataForPDFConverting(long DocRowID, string DocTableName)
        {
            return objHTMLFiles.GetDocDataForPDFConverting(DocRowID, DocTableName);
        }
        public void UpdateDocsPropsinDB(DataRow CurrentDocRow, string FileName, long OT_GUID)
        {
            objHTMLFiles.UpdateDocsPropsinDB(CurrentDocRow, FileName, OT_GUID);
        }

        public bool isFileNameBelongsToOT_GUID(int TableCode, string FileName, long OT_GUID)
        {
           DataSet dsResult= objHTMLFiles.isFileNameBelongsToOT_GUID(TableCode, FileName, OT_GUID);
           return dsResult.Tables[0].Rows.Count > 0;
        }
        public DataSet GetMedDocPDFToOT(long DocRowID,long RequirementRowID)
        {
            return objHTMLFiles.GetMedDocPDFToOT(DocRowID, RequirementRowID);
        }
    }
}
