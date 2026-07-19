using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using PDFAttachmentAndMergeJob.Application.Interfaces;
using PDFAttachmentAndMergeJob.Domain;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PDFAttachmentAndMergeJob.Infrastructure
{
    public  class TaharRepository: ITaharRepository
    {
        #region members
        private readonly TaharDBContext _context;
        #endregion

        #region Initialization
        public TaharRepository(TaharDBContext context)
        {
            _context = context;
        }
        #endregion
        public async Task<List<PdfJobRow>> GetPdfList()
        {
            return await _context.PdfListFields
             .FromSqlRaw(
                 "EXEC spGetPdfListForGovernmentTransfer"                 
             )
             .AsNoTracking()
             .ToListAsync() ?? new List<PdfJobRow>();
        }
        public async Task UpdatePdfListByGovJob(long pdfRowId, byte pdfStatus, string newPath)
        {
            await _context.Database.ExecuteSqlRawAsync(
                 "EXEC spUpdatePdfListByGovJob  @PDFRowID, @PDFStatus,@PDFFilepath",
                 new SqlParameter("@PDFRowID", pdfRowId),
                 new SqlParameter("@PDFStatus", pdfStatus),
                 new SqlParameter("@PDFFilepath", newPath)
             );
        }
        public async Task Add(Tbl_PDFlist_StagingRow entity)
        {
            await _context.Tbl_PDFlist_StagingRow.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public async Task DeleteTblStagingByRowId(long pdfRowId)
        {
            await _context.Tbl_PDFlist_StagingRow
                    .Where(x => x.PDFRowID == pdfRowId)
                    .ExecuteDeleteAsync();
        }
        public async Task<List<Tbl_PDFlist_StagingRow>> GetTbl_PDFlist_Staging()
        {
            return await _context.Tbl_PDFlist_StagingRow.AsNoTracking().ToListAsync();
        }
    }
}
