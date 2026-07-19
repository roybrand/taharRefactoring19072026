using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DALLibrary;
using System.Data;

namespace BLLibrary
{
    public class blPDFFiles
    {
        private dlPDFFiles objPDFFiles;
        public blPDFFiles()
        {
            objPDFFiles = new dlPDFFiles();
        }
        //get specific request general info tab 
        public DataSet GetPDFList(int Mosad, int RequesterGroup, int RequesterRowID, long TZNumber, byte RowStatus, byte isHistory)
        {
            return objPDFFiles.GetPDFList(Mosad, RequesterGroup, RequesterRowID, TZNumber, RowStatus, isHistory);
        }

        public void UpdatePDFRowStatus(long RowID, int Status, long RequirementID)
        {
            objPDFFiles.UpdatePDFRowStatus(RowID, Status, RequirementID);
        }

        public DataSet GetRequirementsForPDFList(long TZNumber, long PDFRowID, long RequirementID)
        {
            return objPDFFiles.GetRequirementsForPDFList(TZNumber, PDFRowID, RequirementID);
        }

        public DataSet GetPDFForRequirement(string RequirementID)
        {
            return objPDFFiles.GetPDFForRequirement( RequirementID);
        }

        public DataSet GetPDFSearchDPTTables(int Mosad, int RequestGroup)
        {
            return objPDFFiles.GetPDFSearchDPTTables(Mosad, RequestGroup);
        }

        public DataSet OTUpdatePDFSourceDir(long PDFRowID)
        {
            return objPDFFiles.OTUpdatePDFSourceDir(PDFRowID);

        }

        public DataSet OTCreatePDFRejectLetter(long RequirementID, string PDFFilePath)
        {
            return objPDFFiles.OTCreatePDFRejectLetter(RequirementID, PDFFilePath);

        }

        public DataSet BLUpdatePDFSourceDir(long PDFRowID, long OrderRowID)
        {
            return objPDFFiles.BLUpdatePDFSourceDir(PDFRowID, OrderRowID);

        }
        public int GetInnerStatusByREquirmentid(long RequirementID)
        {
            return objPDFFiles.GetInnerStatusByREquirmentid(RequirementID);
        }
        public long AttachPDFFileManualBySource(int InnerStatus, int requestergroup,int UserMosad, long FullTZNumber, long RequestID, long RequirementID, string PDFFullPath,byte PDFStatus,int kodmahoz)
        {
            return objPDFFiles.AttachPDFFileManualBySource( InnerStatus,  requestergroup,  UserMosad,  FullTZNumber,  RequestID,  RequirementID, PDFFullPath, PDFStatus, kodmahoz);
        }

        public long AttachPDFFileManual(long RequirementID, string PDFFullPath)
        {
            return objPDFFiles.AttachPDFFileManual(RequirementID, PDFFullPath);
        }
        public DataSet GetPDFErrorList(int Mosad, long TZNumber, DateTime FromDate, DateTime ToDate, int ErrorType)
        {
            return objPDFFiles.GetPDFErrorList(Mosad, TZNumber, FromDate, ToDate, ErrorType);
        }

        public DataSet GetPDFErrorDPTTables()
        {
            return objPDFFiles.GetPDFErrorDPTTables();
        }
        public void DeletePDFFileManual(long PDFRowID)
        {
             objPDFFiles.DeletePDFFileManual(PDFRowID);
        }
    }
}
