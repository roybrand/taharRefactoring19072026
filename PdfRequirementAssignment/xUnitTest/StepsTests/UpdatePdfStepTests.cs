
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Repositories;
using Xunit;

namespace xUnitTest.Steps
{
    public class UpdatePdfStepTests
    {
        private static AppDbContext CreateDb()
        {            
            return TestBase.CreateContext("UpdatePdfStepDb_" + System.Guid.NewGuid());
        }

        /// <summary>
        /// RowId לא תקין -> נכשל.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenRowIdInvalid()
        {
            using var db = CreateDb();
            var repo = new PdfFileRepository(db);
            var step = new UpdatePdfStep(db, repo);
            var ctx = new PdfContext { RowId = 0, OBMsgGuid = "s1" };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeFalse();
            res.message.Should().Contain("RowId is missing");
        }

        /// <summary>
        /// עדכון PdfFilepath + AssignPdfToRqrmnt (SP) — מאמתים שהנתיב התעדכן.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldUpdate_PdfPath_AndCallAssign()
        {
            using var db = CreateDb();
            db.OutboxMessages.Add(new OutboxMessage { Payload = "saga-guid" });
            db.PdfFiles.Add(new PdfRequirementAssignment.Domain.Entities.PdfFile
            {
                RowID = 100,
                PdfFilepath = "old.pdf",
                PDFStatus = EPdfStatus.ToTransfer
            });
            db.SaveChanges();

            
            IPdfFileRepository repo = new HybridPdfFileRepository(db);
            var step = new UpdatePdfStep(db, repo);            

            var ob = new OutboxMessage
            {
                Payload = "g1",
                Type = "SagaPdfRqrAssgn",
                Status = EOutBoxStatus.START,
                CreatedAt = DateTime.UtcNow
            };


            var ctx = new PdfContext
            {
                RowId = 100,
                RequirementId = 1,      // ערך כלשהו
                FilePath = @"C:\temp\new.pdf",
                PdfStatus = EPdfStatus.ReadyForOpenText,
                OBMsgGuid = "g1"
            };

            db.OutboxMessages.Add(ob);
            await db.SaveChangesAsync();


            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeTrue();
            var entity = await db.PdfFiles.FirstAsync(e => e.RowID == 100);
            entity.PdfFilepath.Should().Be(@"C:\temp\new.pdf");
        }
    }
}
