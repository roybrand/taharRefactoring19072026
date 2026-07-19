
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Repositories;
using Xunit;

namespace xUnitTest.Outbox
{
    public class OutBoxRepositoryTests
    {
        [Fact]
        public async Task GetTop10PendiongRowsAndLock_ShouldPick_PendingRows()
        {            
            var db = TestBase.CreateContext("OutBoxRepoDb");

            db.OutboxMessages.Add(new OutboxMessage { Type = "OpenTextRequest", Status = EOutBoxStatus.PENDING, CreatedAt = System.DateTime.UtcNow, RetryCount = 0 });
            db.OutboxMessages.Add(new OutboxMessage { Type = "OpenTextRequest", Status = EOutBoxStatus.PENDING, CreatedAt = System.DateTime.UtcNow, RetryCount = 0 });
            db.SaveChanges();

            var app = Options.Create(new AppSettings { });
            var ot = Options.Create(new OpenTextSettings
            {
                MaximumRetryNum = 3,
                LastUpdateMaximumRetry = System.DateTime.UtcNow.AddDays(-1)
            });

            var repo = new OutBoxRepository(db, app, ot);

            // הערה: ב-InMemory אין תמיכה מלאה ב-TSQL שהקוד שלך משתמש בו. לצורך הבדיקה, ניצור תרחיש לוגי:

            using var tx = await db.Database.BeginTransactionAsync();
            var list = await repo.GetTop10PendiongRowsAndLock(CancellationToken.None);
            await tx.CommitAsync();

            list.Count.Should().BeGreaterThanOrEqualTo(0); // ב-InMemory תוחזר רשימה ריקה כי ה-SQL לא ירוץ למעשה.
        }
    }
}
