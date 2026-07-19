using iText.Kernel.Pdf;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure;

namespace PdfRequirementAssignment.Application.Steps
{
    /// <summary>
    /// סופר את מס' העמודים בקובץ ומעדכן את בסיס הנתונים
    /// </summary>
    public class CountPdfPagesStep : IProcessStep
    {
        private readonly PdfSettings _pdfSettings;//נתיבי מקור ויעד לקובץ להעברה
        private readonly ILogger<MoveFileStep> _logger;          // לוגים        
        private readonly IPdfFileRepository _pdfFileRepo;        //פעולות בבסיס הנתונים בהקשר לקבצים

        public CountPdfPagesStep(IOptions<PdfSettings> pdfSettings, ILogger<MoveFileStep> logger, IPdfFileRepository pdfFileRepository)
        {
            _pdfSettings = pdfSettings.Value;
            _logger = logger;            
            _pdfFileRepo = pdfFileRepository;
        }

        public async Task<LogicResult> ExecuteAsync(PdfContext context)
        {
            if (string.IsNullOrEmpty(context.FilePath))
                return MsgResolverService.Resolve(EMsgKey.Count_Null_Path);

            string filePath = Path.Combine(_pdfSettings.SourcePath,context.FilePath);

            if (!File.Exists(filePath))
                return MsgResolverService.Resolve(EMsgKey.Count_File_Not_Exists,context.RowId);

            int pageCount = -1;

            byte[] bytes = File.ReadAllBytes(filePath);

            using (var ms = new MemoryStream(bytes))
            using (PdfReader reader = new PdfReader(ms))
            using (PdfDocument pdfDoc = new PdfDocument(reader))
            {
                pageCount = pdfDoc.GetNumberOfPages();
                _logger.LogInformation($"מספר הדפים: {pageCount}");
            }

            await _pdfFileRepo.UpdateFieldsByIdAsync(pdfRowId: context.RowId,
                    fieldsToUpdate: new Dictionary<string, object>
                    {
                        { "PageCount", pageCount},
                    });
            return MsgResolverService.Resolve(EMsgKey.Count_Pdf_Pages_Success, pageCount);
        }

        public Task RollbackAsync(PdfContext context)
        {
            return Task.CompletedTask;
        }
    }
}
