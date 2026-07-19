
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PdfRequirementAssignment.Application.DTOs;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Outbox;
using Xunit;

namespace xUnitTest.Steps
{
    public class RunOtProcessStepTests
    {
        private static AppDbContext CreateDb()
        {            
            return TestBase.CreateContext("RunOtProcessDb_" + System.Guid.NewGuid());
        }

        /// <summary>
        /// החזרת רשומה תקינה וקובץ קיים -> נוצרת הודעת Outbox מסוג OpenTextRequest.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldCreate_OpenText_Outbox_OnValidRowAndExistingFile()
        {
            using var db = CreateDb();
            var logger = Mock.Of<ILogger<RunOtProcessStep>>();

            var tmp = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName() + ".pdf");
            await File.WriteAllTextAsync(tmp, "content");

            var dto = new OTProcedureRowRecord(
                SourceTableName: "Tbl_PDFlist",
                RowID: 1,
                RequestID: 10,
                TZnumber: 123456789,
                SifratBikoret: 0,
                FirstName: "A",
                LastName: "B",
                Discipline: 1,
                MedProfession: 2,
                LetterTypeGroup: 14,
                isHTMLConvert: 0,
                LetterGroupDesc: "desc",
                ClinicCode: 100,
                ClinicName: "Clinic",
                HTMLBODY: "",
                FullTZNumber: "1234567890",
                OTFileName: tmp,
                isProtected: 0,
                FileCreateDate: System.DateTime.UtcNow,
                RequestNumber: 999
            );

            var repo = new Mock<IPdfFileRepository>();
            repo.Setup(r => r.GetAssinedPdfWithRqrmnt(1, 10)).ReturnsAsync(dto);

            var otSettings = Options.Create(new OpenTextSettings
            {
                DemographyAppCode = 430,
                OpenTextUrl = "https://example.com/ot",
                MaximumRetryNum = 3,
                LastUpdateMaximumRetry = System.DateTime.UtcNow.Date
            });

            var step = new RunOtProcessStep(db, otSettings, repo.Object, logger);

            var ctx = new PdfContext
            {
                RowId = 1,
                RequirementId = 10,
                FilePath = tmp,
                OriginalFilePath = tmp,
                SystemName = "Tahar",
                UpdateUser = "Taharsvc",
                OBMsgGuid = "saga-guid"
            };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeTrue();
            var outbox = await db.OutboxMessages.SingleAsync(m => m.Type == "OpenTextRequest");
            outbox.Status.Should().Be(PdfRequirementAssignment.Domain.Enums.EOutBoxStatus.PENDING);

            var payload = JsonSerializer.Deserialize<OpenTextPayload>(outbox.Payload!);
            payload!.fileName.Should().Contain("_14_1_");
            payload.catAttrs.fileExGuid.Should().Be("TAHAR-PDF-1-REQ-10");

            var additionalInfo = JsonSerializer.Deserialize<OBAdditionalInfoOT>(outbox.AdditionalInfo!);
            additionalInfo!.OpenTextExternalGuid.Should().Be("TAHAR-PDF-1-REQ-10");
            additionalInfo.OpenTextFileName.Should().Be(payload.fileName);

            File.Delete(tmp);
        }

        /// <summary>
        /// קובץ חסר בנתיב שהוחזר -> כישלון.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenFileMissingOnDisk()
        {
            using var db = CreateDb();
            var logger = Mock.Of<ILogger<RunOtProcessStep>>();

            var dto = new OTProcedureRowRecord(
                SourceTableName: "Tbl_PDFlist",
                RowID: 1,
                RequestID: 10,
                TZnumber: 123456789,
                SifratBikoret: 0,
                FirstName: "A",
                LastName: "B",
                Discipline: 1,
                MedProfession: 2,
                LetterTypeGroup: 14,
                isHTMLConvert: 0,
                LetterGroupDesc: "desc",
                ClinicCode: 100,
                ClinicName: "Clinic",
                HTMLBODY: "",
                FullTZNumber: "1234567890",
                OTFileName: @"C:\missing\no.pdf",
                isProtected: 0,
                FileCreateDate: System.DateTime.UtcNow,
                RequestNumber: 999
            );

            var repo = new Mock<IPdfFileRepository>();
            repo.Setup(r => r.GetAssinedPdfWithRqrmnt(1, 10)).ReturnsAsync(dto);

            var otSettings = Options.Create(new OpenTextSettings
            {
                DemographyAppCode = 430,
                OpenTextUrl = "https://example.com/ot",
                MaximumRetryNum = 3,
                LastUpdateMaximumRetry = System.DateTime.UtcNow.Date
            });

            var step = new RunOtProcessStep(db, otSettings, repo.Object, logger);

            var ctx = new PdfContext
            {
                RowId = 1,
                RequirementId = 10,
                FilePath = dto.OTFileName,
                OriginalFilePath = dto.OTFileName,
                SystemName = "Tahar",
                UpdateUser = "Taharsvc",
                OBMsgGuid = "saga-guid"
            };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeFalse();
            res.message.Should().Contain("The file is not found");
        }

        /// <summary>
        /// ה-SP מחזיר null (אין תוצאה) -> לא נכשלים (בהתאם לקוד), אך מחזירים הודעת כשלון לוגית.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldReturnInformativeMessage_WhenSpReturnsNull()
        {
            using var db = CreateDb();
            var logger = Mock.Of<ILogger<RunOtProcessStep>>();
            var repo = new Mock<IPdfFileRepository>();
            repo.Setup(r => r.GetAssinedPdfWithRqrmnt(1, 10)).ReturnsAsync((OTProcedureRowRecord)null);

            var otSettings = Options.Create(new OpenTextSettings
            {
                DemographyAppCode = 430,
                OpenTextUrl = "https://example.com/ot",
                MaximumRetryNum = 3,
                LastUpdateMaximumRetry = System.DateTime.UtcNow.Date
            });

            var step = new RunOtProcessStep(db, otSettings, repo.Object, logger);
            var ctx = new PdfContext { RowId = 1, RequirementId = 10, OBMsgGuid = "g" };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeFalse();
            res.message.Should().Contain("spGetMedDocPDFToOT return null");
        }
    }
}
