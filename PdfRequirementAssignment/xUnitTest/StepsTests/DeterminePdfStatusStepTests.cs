
using System.Threading.Tasks;
using FluentAssertions;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using Xunit;

namespace xUnitTest.Steps
{
    public class DeterminePdfStatusStepTests
    {
        /// <summary>
        /// SelfPatient + ClalitOnline -> ReadyForOpenText.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_SelfPatient_ClalitOnline_ShouldSet_ReadyForOpenText()
        {
            // Arrange
            var step = new DeterminePdfStatusStep();
            var ctx = new PdfContext
            {
                RequestGroup = ERequestGroup.SelfPatient,
                PrintOptionCode = EPrintOptionCode.ClalitOnline
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeTrue();
            ctx.PdfStatus.Should().Be(EPdfStatus.ReadyForOpenText);
            res.message.Should().Contain("PDF status determined");
        }

        /// <summary>
        /// SelfPatient + Paper -> ToTransfer.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_SelfPatient_Paper_ShouldSet_ToTransfer()
        {
            // Arrange
            var step = new DeterminePdfStatusStep();
            var ctx = new PdfContext
            {
                RequestGroup = ERequestGroup.SelfPatient,
                PrintOptionCode = EPrintOptionCode.Paper
            };

            // Act
            var res = await step.ExecuteAsync(ctx);

            // Assert
            res.success.Should().BeTrue();
            ctx.PdfStatus.Should().Be(EPdfStatus.ToTransfer);
        }

        /// <summary>
        /// Lawyers -> ReadyForLawyers.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_Lawyers_ShouldSet_ReadyForLawyers()
        {
            var step = new DeterminePdfStatusStep();
            var ctx = new PdfContext { RequestGroup = ERequestGroup.Lawyers };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeTrue();
            ctx.PdfStatus.Should().Be(EPdfStatus.ReadyForLawyers);
        }

        /// <summary>
        /// NationalInsurance -> ReadyForNationalInsurance.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_NationalInsurance_ShouldSet_ReadyForNationalInsurance()
        {
            var step = new DeterminePdfStatusStep();
            var ctx = new PdfContext { RequestGroup = ERequestGroup.NationalInsurance };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeTrue();
            ctx.PdfStatus.Should().Be(EPdfStatus.ReadyForNationalInsurance);
        }

        /// <summary>
        /// ערך ברירת מחדל -> ToTransfer.
        /// </summary>
        [Fact]
        public async Task ExecuteAsync_Default_ShouldSet_ToTransfer()
        {
            var step = new DeterminePdfStatusStep();
            var ctx = new PdfContext { RequestGroup = 0 /* לא ידוע */ };

            var res = await step.ExecuteAsync(ctx);

            res.success.Should().BeTrue();
            ctx.PdfStatus.Should().Be(EPdfStatus.ToTransfer);
        }
    }
}
