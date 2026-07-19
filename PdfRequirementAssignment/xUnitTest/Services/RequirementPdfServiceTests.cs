
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Moq;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using Xunit;

namespace xUnitTest.Services
{
    public class RequirementPdfServiceTests
    {
        [Fact]
        public async Task AssignPdfToRequirement_ShouldReturnFalse_WhenEntitiesMissing()
        {
            var runner = new Mock<ISagaRunner>();
            var reqRepo = new Mock<IRequirementRepository>();
            var pdfRepo = new Mock<IPdfFileRepository>();
            reqRepo.Setup(r => r.GetById(It.IsAny<long>())).ReturnsAsync((Requirement)null);
            pdfRepo.Setup(r => r.GetById(It.IsAny<long>())).ReturnsAsync((PdfRequirementAssignment.Domain.Entities.PdfFile)null);

            var opts = Options.Create(new AppSettings { ApplicationUser = "Taharsvc", SystemName = "Tahar" });
            var svc = new RequirementPdfService(runner.Object, reqRepo.Object, pdfRepo.Object, opts);

            var res = await svc.AssignPdfToRequirement(1, 2);
            res.success.Should().BeFalse();
        }

        [Fact]
        public async Task AssignPdfToRequirement_ShouldRunSaga_WhenEntitiesExist()
        {
            var runner = new Mock<ISagaRunner>(MockBehavior.Strict);
            runner.Setup(r => r.RunAsync(It.IsAny<PdfContext>())).ReturnsAsync(new LogicResult(true));

            var reqRepo = new Mock<IRequirementRepository>();
            reqRepo.Setup(r => r.GetById(10)).ReturnsAsync(new Requirement
            {
                RequirementID = 10,
                InnerStatus = ERequirementInnerStatus.FileOrInformationArrived,
                PrintOptionCode = (byte)EPrintOptionCode.Paper,
                OrderRowID = 999
            });

            var pdfRepo = new Mock<IPdfFileRepository>();
            pdfRepo.Setup(p => p.GetById(20)).ReturnsAsync(new PdfRequirementAssignment.Domain.Entities.PdfFile
            {
                RowID = 20,
                PdfFilepath = "a.pdf",
                PDFStatus = EPdfStatus.ToTransfer,
                OTFileName = "X"
            });

            var opts = Options.Create(new AppSettings { ApplicationUser = "Taharsvc", SystemName = "Tahar" });
            var svc = new RequirementPdfService(runner.Object, reqRepo.Object, pdfRepo.Object, opts);

            var res = await svc.AssignPdfToRequirement(10, 20);
            res.success.Should().BeTrue();

            runner.Verify(r => r.RunAsync(It.Is<PdfContext>(c =>
                c.RowId == 20 &&
                c.RequirementId == 10 &&
                c.SystemName == "Tahar" &&
                c.UpdateUser == "Taharsvc"
            )), Times.Once);
        }
    }
}
