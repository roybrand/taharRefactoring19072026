using Microsoft.Extensions.Options;
using PDFAttachmentAndMergeJob.Application.Interfaces;
using PDFAttachmentAndMergeJob.Configuration;
using PDFAttachmentAndMergeJob.Domain;

namespace PDFAttachmentAndMergeJob.Application.Services
{
    public class GovProcessFilesService
    {
        #region Private Members
        private readonly ILogger<GovProcessFilesService> _logger;
        private readonly ITaharRepository _taRepo;
        private readonly IOptions<PdfListGovJobApiSettings> _config;
        #endregion


        #region Init
        public GovProcessFilesService(ILogger<GovProcessFilesService> logger,
            ITaharRepository taRepo,
            IOptions<PdfListGovJobApiSettings> config)
        {

            _logger = logger;
            _taRepo = taRepo;
            _config = config;   
        } 
        #endregion


        #region methods

        public async Task Execute()
        {
            _logger.LogInformation("=== Tahar Government PDF Transfer Job - start");
            List<PdfJobRow> pdfRows = await _taRepo.GetPdfList();
            _logger.LogInformation($"Total rows found: {pdfRows.Count}");
            string currDestArchiveFolder =  await CreateDailyGovArchiveFolders();
            foreach (PdfJobRow row in pdfRows)
            {
                try
                {
                    string sourceFile = Path.Combine(_config.Value.GovernmentSourceRoot, row.FileName.TrimStart('\\'));
                    string newFileName = await GetOrCreateNewFileName(row);
                    string destFileVault = Path.Combine(_config.Value.GovernmentDestRootVault, newFileName);
                    string destFileArchive = Path.Combine(currDestArchiveFolder, newFileName);
                    if (!File.Exists(sourceFile))
                    {
                        await _taRepo.UpdatePdfListByGovJob(row.PDFRowID, 100, "");

                        _logger.LogError("PDFRowID =" +row.PDFRowID + "  Source file missing " + sourceFile
                                            + "  pdfStatus was changed to 100");
                       await _taRepo.DeleteTblStagingByRowId(row.PDFRowID);
                        continue;
                    }
                    if (row.PdfStatus == 6)
                    {
                        File.Copy(sourceFile, destFileVault, overwrite: true);
                        if (File.Exists(destFileVault))
                        {
                            await _taRepo.UpdatePdfListByGovJob(row.PDFRowID, 108, "");
                            _logger.LogInformation(
                                "PDFRowID {PDFRowID} pdfStatus updated to {Status}",
                                row.PDFRowID,
                                108
                            );
                        }
                        else
                        {
                            try
                            {
                                File.Move(sourceFile, destFileArchive, overwrite: true);
                            }
                            catch (Exception e)
                            {
                                await _taRepo.UpdatePdfListByGovJob(row.PDFRowID, 108, "");
                                _logger.LogError("PDFRowID =" + row.PDFRowID + "  FILE.MOVE has failed. pdfStatus is 108  " 
                                    +" sourceFile ="+sourceFile + "   destFileArchive = "+ destFileArchive
                                    + "---- exception = " +e.ToString() + " stack trace = " + e.StackTrace
                                        + "  try next run ");
                                continue;
                            }
                            try
                            {
                                // MOVE SUCCESS
                                await _taRepo.UpdatePdfListByGovJob(row.PDFRowID, 13, destFileArchive);
                               await  _taRepo.DeleteTblStagingByRowId(row.PDFRowID);
                                _logger.LogInformation("PDFRowID =" + row.PDFRowID + "  pdfStatus updated to 13 SUCCESS ");
                            }
                            catch (Exception e)
                            {
                                // Roolback- move back file to source from archive and update status to 108
                                File.Move(destFileArchive, sourceFile, overwrite: true);
                                await _taRepo.UpdatePdfListByGovJob(row.PDFRowID, 108, "");
                                _logger.LogError("PDFRowID =" + row.PDFRowID +
                                    "   spUpdatePdfListByJob update status  has failed."
                                    + "  Roolback. file was moved back from archive to source "
                                    + "  current pdfStatus is 108  "
                                    + "--- exception = " + e.ToString() + " stack trace = " + e.StackTrace);
                            }
                        }
                    }
                    else if (row.PdfStatus == 108)
                    {
                        if (!File.Exists(destFileVault))
                        {
                            try
                            {
                                File.Move(sourceFile, destFileArchive, overwrite: true);
                            }
                            catch (Exception e)
                            {
                                _logger.LogError("PDFRowID =" + row.PDFRowID + "  FILE.MOVE has failed. pdfStatus is 108  "
                                    + " sourceFile =" + sourceFile + "   destFileArchive = " + destFileArchive
                                    + "---- exception = " + e.ToString() + " stack trace = " + e.StackTrace
                                    + "  try next run ");
                                continue;
                            }
                            try
                            {
                                // success
                                await _taRepo.UpdatePdfListByGovJob(row.PDFRowID, 13, destFileArchive);
                               await _taRepo.DeleteTblStagingByRowId(row.PDFRowID);
                                _logger.LogInformation("PDFRowID =" + row.PDFRowID + "  pdfStatus updated to 13 SUCCESS ");
                            }
                            catch (Exception e)
                            {
                                // Rollback- move back file to source from archive
                                File.Move(destFileArchive, sourceFile, overwrite: true);
                                _logger.LogError("PDFRowID =" + row.PDFRowID +
                                    "   spUpdatePdfListByJob update status  has failed."
                                    + "  Roolback. file was moved back from archive to source "
                                    + "  current pdfStatus is 108  "
                                    + "--- exception = " + e.ToString() + " stack trace = " + e.StackTrace);
                            }
                        }
                    }

                }
                catch (Exception e)
                {
                    _logger.LogError("PDFRowID =" + row.PDFRowID 
                                    + " pdfStatus = " +row.PdfStatus  
                                    + "  try next run "
                                    + "--- exception = " + e.ToString() + " stack trace = " + e.StackTrace);
                    continue;
                }

            }
            _logger.LogInformation("=== Job Completed  ===");
        }
        private async Task<string> CreateDailyGovArchiveFolders()
        {
            string baseFolder = _config.Value.GovernmentDestRootArchive;
            if (!Directory.Exists(baseFolder))
                throw new DirectoryNotFoundException($"GovernmentDestRootArchive does not exist: {baseFolder}");
            string subFolder1 = DateTime.Now.ToString("yyyyMM");
            string subFolder2 = DateTime.Now.ToString("yyyyMMdd")+"-1";
            return Directory.CreateDirectory(Path.Combine(baseFolder, subFolder1, subFolder2)).FullName;
        }

        private async Task<string> BuildMorFileName(PdfJobRow row)
        {
            string asmachta = string.IsNullOrWhiteSpace(row.Asmachta)
                ? "0"
                : row.Asmachta.Replace("/", "_").Replace("\"", "").Replace(" ", "");
            // IMPORTANT: use row.CreateDate (not DateTime.Now)
            string formattedCreatedDateTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            string fullTZNumber = row.ClientId + row.CheckDigit.ToString();
            return
                $"morInstMedDoc_{row.RequestNumber}_{row.RequestYear}_{fullTZNumber}_{row.RequesterGroup}_{row.RequesterCode}_{asmachta}_{row.RequirementNumber}_{formattedCreatedDateTime}.pdf";
        }
        private async Task<string> GetOrCreateNewFileName(PdfJobRow row)
        {
            string newFileName;
            List<Tbl_PDFlist_StagingRow> stagingRows = await _taRepo.GetTbl_PDFlist_Staging();

            Tbl_PDFlist_StagingRow stageRow = stagingRows.FirstOrDefault(stage => stage.PDFRowID == row.PDFRowID); if (stageRow != null && !string.IsNullOrEmpty(stageRow.NewFileNameForVault))
                return stageRow.NewFileNameForVault;
            else
            {
                newFileName = await BuildMorFileName(row);
                await _taRepo.Add(new Tbl_PDFlist_StagingRow { PDFRowID= row.PDFRowID ,NewFileNameForVault= newFileName });
                return newFileName;
            }
        }
        
        #endregion
    }
}
