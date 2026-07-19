
using System.IO;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Outbox;
using PdfRequirementAssignment.Infrastructure.Repositories;
using Xunit;

namespace xUnitTest.Steps
{
    public class MoveFileStepTests
    {
        private static AppDbContext CreateDb()
        {            
            return TestBase.CreateContext("MoveFileStepDb_" + System.Guid.NewGuid());
        }

        /// <summary>
        /// ReadyForOpenText -> מעביר קובץ ל-TargetOtPath, מעדכן הקשר בקונטקסט וב-Outbox.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ReadyForOpenText_ShouldMove_ToTargetOtPath()
        {
            // Arrange
            using var db = CreateDb();
            var root = Path.Combine(Path.GetTempPath(), "PdfReqAssignTests", Path.GetRandomFileName());
            var src = Path.Combine(root, "src");
            var ot = Path.Combine(root, "ot");
            Directory.CreateDirectory(src);
            Directory.CreateDirectory(ot);

            var fileName = "doc1.pdf";
            var relative = fileName; // בקוד: context.FilePath נחשב יחסית ל-SourcePath
            var srcFile = Path.Combine(src, fileName);
            await File.WriteAllTextAsync(srcFile, "dummy");

            db.OutboxMessages.Add(new OutboxMessage { Payload = "guid1" });
            db.PdfFiles.Add(new PdfRequirementAssignment.Domain.Entities.PdfFile { RowID = 1, PdfFilepath = relative });
            db.SaveChanges();

            var settings = Options.Create(new PdfSettings
            {
                SourcePath = src,
                TargetOtPath = ot,
                TargetBlPath = Path.Combine(root, "bl")
            });

            var logger = Mock.Of<ILogger<MoveFileStep>>();
            var pdfRepo = new PdfFileRepository(db);
            var step = new MoveFileStep(db, settings, logger, pdfRepo);

            var ctx = new PdfContext
            {
                OBMsgGuid = "guid1",
                RowId = 1,
                FilePath = relative,
                PdfStatus = EPdfStatus.ReadyForOpenText
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeTrue();
            var dest = Path.Combine(ot, fileName);
            File.Exists(dest).Should().BeTrue();
            ctx.isMoved.Should().BeTrue();
            ctx.FilePath.Should().Be(dest);

            // Cleanup
            Directory.Delete(root, true);
        }

        /// <summary>
        /// ReadyForNationalInsurance -> העברה ל-TargetBlPath בתוך תיקיית OrderRow{OrderRowId}.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ReadyForNationalInsurance_ShouldMove_ToTargetBlPathWithOrderFolder()
        {
            using var db = CreateDb();
            var root = Path.Combine(Path.GetTempPath(), "PdfReqAssignTests", Path.GetRandomFileName());
            var src = Path.Combine(root, "src");
            var bl = Path.Combine(root, "bl");
            Directory.CreateDirectory(src);
            Directory.CreateDirectory(bl);

            var fileName = "bl.pdf";
            var srcFile = Path.Combine(src, fileName);
            await File.WriteAllTextAsync(srcFile, "dummy");

            db.OutboxMessages.Add(new OutboxMessage { Payload = "guid2" });
            db.PdfFiles.Add(new PdfRequirementAssignment.Domain.Entities.PdfFile { RowID = 2, PdfFilepath = fileName });
            db.SaveChanges();

            var settings = Options.Create(new PdfSettings
            {
                SourcePath = src,
                TargetOtPath = Path.Combine(root, "ot"),
                TargetBlPath = bl
            });

            var logger = Mock.Of<ILogger<MoveFileStep>>();
            var pdfRepo = new PdfFileRepository(db);
            var step = new MoveFileStep(db, settings, logger, pdfRepo);

            var ctx = new PdfContext
            {
                OBMsgGuid = "guid2",
                RowId = 2,
                FilePath = fileName,
                PdfStatus = EPdfStatus.ReadyForNationalInsurance,
                OrderRowId = 777
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeTrue();
            var dest = Path.Combine(bl, "OrderRow777", fileName);
            File.Exists(dest).Should().BeTrue();
            ctx.FilePath.Should().Be(dest);
            ctx.isMoved.Should().BeTrue();

            Directory.Delete(root, true);
        }

        /// <summary>
        /// No move required (לפי ברירת המחדל בקוד עבור ToTransfer) -> אין הזזה; מתעדכן הנתיב המלא בבסיס הנתונים.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_NoMoveRequired_ShouldNotMove_AndShouldPersistFullPath()
        {
            using var db = CreateDb();
            var root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            var src = Path.Combine(root, "src");
            Directory.CreateDirectory(src);

            db.OutboxMessages.Add(new OutboxMessage { Payload = "guid3" });
            db.PdfFiles.Add(new PdfRequirementAssignment.Domain.Entities.PdfFile { RowID = 3, PdfFilepath = "a.pdf" });
            db.SaveChanges();

            var settings = Options.Create(new PdfSettings
            {
                SourcePath = src,
                TargetOtPath = Path.Combine(root, "ot"),
                TargetBlPath = Path.Combine(root, "bl")
            });

            var logger = Mock.Of<ILogger<MoveFileStep>>();
            var pdfRepo = new PdfFileRepository(db);
            var step = new MoveFileStep(db, settings, logger, pdfRepo);

            var ctx = new PdfContext
            {
                OBMsgGuid = "guid3",
                RowId = 3,
                FilePath = "a.pdf",
                PdfStatus = EPdfStatus.ToTransfer
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeTrue();
            ctx.isMoved.Should().BeFalse();
            ctx.FilePath.Should().Be(Path.Combine(src, "a.pdf"));

            Directory.Delete(root, true);
        }

        /// <summary>
        /// קובץ המקור לא קיים -> שגיאה (FileNotFoundException) -> LogicResult(false).
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_SourceFileMissing_ShouldFail()
        {
            using var db = CreateDb();
            var src = Path.Combine(Path.GetTempPath(), "no-exists-" + Path.GetRandomFileName());
            var settings = Options.Create(new PdfSettings
            {
                SourcePath = src,
                TargetOtPath = Path.Combine(src, "ot"),
                TargetBlPath = Path.Combine(src, "bl")
            });

            db.OutboxMessages.Add(new OutboxMessage { Payload = "guid4" });
            db.PdfFiles.Add(new PdfRequirementAssignment.Domain.Entities.PdfFile { RowID = 4, PdfFilepath = "missing.pdf" });
            db.SaveChanges();

            var logger = Mock.Of<ILogger<MoveFileStep>>();
            var pdfRepo = new PdfFileRepository(db);
            var step = new MoveFileStep(db, settings, logger, pdfRepo);

            var ctx = new PdfContext
            {
                OBMsgGuid = "guid4",
                RowId = 4,
                FilePath = "missing.pdf",
                PdfStatus = EPdfStatus.ReadyForOpenText
            };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeFalse();
            res.message.Should().Contain("הקובץ לא קיים");
            res.privateMsg.Should().Contain("MovePdfFile failed");
        }
    }
}
