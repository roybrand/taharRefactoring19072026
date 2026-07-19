
using System.Threading.Tasks;
using FluentAssertions;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using Xunit;

namespace xUnitTest.Steps
{
    public class ValidationFieldsStepTests
    {
        private static ValidationFieldsStep CreateStep()
        {
            return new ValidationFieldsStep(Mock.Of<ILogger<MoveFileStep>>());
        }

        /// <summary>
        /// מזהים לא תקינים (RowId/RequirementId <= 0) גם אם הסטטוס מותר -> נכשל.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenIdsAreInvalid_EvenIfStatusAllowed()
        {
            // Arrange
            var step = CreateStep();
            var ctx = new PdfContext
            {
                RowId = 0,
                RequirementId = 0,
                RequestGroup = ERequestGroup.NationalInsurance,
                RequirementInnerStatus = ERequirementInnerStatus.FileOrInformationArrived // סטטוס מותר
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeFalse();
            ctx.ValidationPassed.Should().BeFalse();
            res.message.Should().Contain("Validations passed as False");
        }

        /// <summary>
        /// מזהים תקינים אבל סטטוס לא מותר -> נכשל.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_ShouldFail_WhenStatusNotAllowed()
        {
            // Arrange
            var step = CreateStep();
            var ctx = new PdfContext
            {
                RowId = 10,
                RequirementId = 20,
                RequestGroup = ERequestGroup.NationalInsurance,
                RequirementInnerStatus = ERequirementInnerStatus.SentToRequester // לא ברשימת ה־allowed בשלב זה
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeFalse();
            ctx.ValidationPassed.Should().BeFalse();
            res.message.Should().Contain("מצב תיק לא מתאים");
            res.privateMsg.Should().Contain("RequirementInnerStatus");
        }

        /// <summary>
        /// מזהים תקינים וסטטוס מותר -> הצלחה.
        /// </summary>
        [Theory]
        [InlineData(ERequirementInnerStatus.FileOrInformationArrived)]
        [InlineData(ERequirementInnerStatus.PaidInFull)]
        [InlineData(ERequirementInnerStatus.FreePayment)]
        [InlineData(ERequirementInnerStatus.PaymentRequestSent)]
        [InlineData(ERequirementInnerStatus.AwaitingTransfer)]
        public async Task ExecuteAsync_ShouldPass_WhenIdsValid_AndStatusAllowed(ERequirementInnerStatus status)
        {
            // Arrange
            var step = CreateStep();
            var ctx = new PdfContext
            {
                RowId = 10,
                RequirementId = 20,
                RequestGroup = ERequestGroup.NationalInsurance,
                RequirementInnerStatus = status
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeTrue();
            ctx.ValidationPassed.Should().BeTrue();
            res.message.Should().Contain("Validations passed as True");
        }
    }
}
