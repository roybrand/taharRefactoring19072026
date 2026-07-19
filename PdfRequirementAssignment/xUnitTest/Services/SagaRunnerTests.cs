
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Outbox;
using Xunit;

namespace xUnitTest.Services
{
    public class SagaRunnerTests
    {
        private AppDbContext CreateDb()
        {
            return TestBase.CreateContext("SagaRunnerDb");
        }

        [Fact]
        public async Task RunAsync_ShouldRollback_WhenStepFails()
        {
            var db = CreateDb();
            var logger = Mock.Of<ILogger<SagaRunner>>();

            // שני צעדים: הראשון מצליח, השני נכשל
            var okStep = new Mock<IProcessStep>();
            okStep.Setup(s => s.ExecuteAsync(It.IsAny<PdfContext>()))
                  .ReturnsAsync(new LogicResult(true, "ok"));

            var failStep = new Mock<IProcessStep>();
            failStep.Setup(s => s.ExecuteAsync(It.IsAny<PdfContext>()))
                    .ReturnsAsync(new LogicResult(false, "failed"));
            failStep.Setup(s => s.RollbackAsync(It.IsAny<PdfContext>()))
                    .Returns(Task.CompletedTask);

            var steps = new[] { okStep.Object, failStep.Object };
            var runner = new SagaRunner(db, steps, logger);

            var ctx = new PdfContext { FilePath = "a", RequirementId = 1, OBMsgGuid = "g1" };
            db.OutboxMessages.Add(new OutboxMessage { Payload = "g1" });
            db.SaveChanges();

            var result = await runner.RunAsync(ctx);

            result.success.Should().BeFalse();
            var sagaMsg = await db.OutboxMessages
                .Where(m => m.Type == "SagaPdfRqrAssgn")
                .OrderByDescending(m => m.CreatedAt)
                .FirstAsync();

            sagaMsg.Status.Should().Be(PdfRequirementAssignment.Domain.Enums.EOutBoxStatus.ROLLED_BACK_COMPLETED);
        }
    }
}
