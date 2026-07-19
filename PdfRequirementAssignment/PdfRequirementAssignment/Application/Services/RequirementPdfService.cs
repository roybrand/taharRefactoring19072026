using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Domain.Enums.PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;

namespace PdfRequirementAssignment.Application.Services
{

    /// <summary>
    /// שירות לניהול תהליך שיוך קובץ לדרישה.
    /// </summary>

    public class RequirementPdfService
    {
        private readonly ISagaRunner _sagaRunner;                        //מנהל מעבר על הצעדים ורולבק בנסיון כישלון
        private readonly IRequirementRepository _requirementRepository; //פונק' גישה לבסיס הנתונים בנושא דרישות
        private readonly IPdfFileRepository _pdfFileRepository;         //פונק' גישה לבסיס הנתונים בנושא קבצים
        private readonly AppSettings _appSettings;                      //הגדרות מערכת

        public RequirementPdfService(ISagaRunner sagaRunner, IRequirementRepository requirementRepository, IPdfFileRepository pdfFileRepository, IOptions<AppSettings> appSettings)
        {
            _sagaRunner = sagaRunner;
            _requirementRepository = requirementRepository;
            _pdfFileRepository = pdfFileRepository;
            _appSettings = appSettings.Value;
        }


        /// <summary>
        /// מבצע את תהליך השיוך של PDF לדרישה באמצעות Saga.
        /// </summary>
        /// <param name="requirementId">מזהה הדרישה</param>
        /// <param name="pdfId">מזהה ה-PDF</param>
        /// <returns>True אם הצליח, אחרת False</returns>
        public async Task<LogicResult> AssignPdfToRequirement(long requirementId, long pdfId, byte innerStatus = 0)
        {
            // שליפת הדרישה והקובץ מהמאגר
            var requirement = await _requirementRepository.GetById(requirementId);
            var pdfFile = await _pdfFileRepository.GetById(pdfId);
            if (requirement == null || pdfFile == null)
                return MsgResolverService.Resolve(EMsgKey.Assign_Missing_Entities, requirementId, pdfId);

            var requestedInnerStatus = innerStatus == 0
                ? requirement.InnerStatus
                : innerStatus.ConvertByteToRequirementInnerStatus();

            // בניית הקונטקסט לתהליך
            var context = new PdfContext
            {
                RowId = pdfFile.RowID,
                FilePath = pdfFile.PdfFilepath,
                PdfStatus = pdfFile.PDFStatus,
                OTFileName = pdfFile.OTFileName ?? "",
                RequirementId = requirement.RequirementID,
                RequirementInnerStatus = requestedInnerStatus,
                PrintOptionCode = (EPrintOptionCode)requirement.PrintOptionCode,
                RequestGroup = (ERequestGroup)pdfFile.RequesterType,
                UpdateUser = _appSettings.ApplicationUser,
                SystemName = _appSettings.SystemName,
                OrderRowId = requirement.OrderRowID,
                ClinicCode=pdfFile.ClinicCode
            };
            // הרצת ה-Saga
            return await _sagaRunner.RunAsync(context);
        }
    }
}
