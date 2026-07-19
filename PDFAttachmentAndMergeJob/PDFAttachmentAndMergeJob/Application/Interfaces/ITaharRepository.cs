using PDFAttachmentAndMergeJob.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDFAttachmentAndMergeJob.Application.Interfaces
{
    public interface ITaharRepository
    {
        Task<List<PdfJobRow>> GetPdfList();
        Task UpdatePdfListByGovJob(long pdfRowId, byte pdfStatus, string newPath);
        Task Add(Tbl_PDFlist_StagingRow entity);
        Task DeleteTblStagingByRowId(long pdfRowId);
        Task<List<Tbl_PDFlist_StagingRow>> GetTbl_PDFlist_Staging();
    }
}
