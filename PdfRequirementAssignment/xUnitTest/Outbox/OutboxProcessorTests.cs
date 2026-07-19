
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Domain.Entities;
using PdfRequirementAssignment.Domain.Enums;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Outbox;
using PdfRequirementAssignment.Infrastructure.Repositories;
using Xunit;

namespace xUnitTest.Outbox
{
    public class OutboxProcessorTests
    {
        private AppDbContext CreateDb()
        {           
            return TestBase.CreateContext("OutboxProcessorDb");
        }

        [Fact]
        public async Task Processor_ShouldUpdate_OT_GUID_OnSuccess()
        {
            var db = CreateDb();
            var add = new OBAdditionalInfoOT
            {
                PdfRowId = 5,
                RequirementId = 10,
                RequirementInnerStatus = ERequirementInnerStatus.FileOrInformationArrived,
                sagaMsgGuid = "s1",
                FilePath = "x.pdf",
                OriginalFilePath = "x.pdf"
            };
            var payload = new OpenTextPayload
            {
                fileName = "x.pdf",
                addVersion = "1",
                fileData = "AAA",
                loggedUser = "u",
                catAttrs = new CatAttrs()
            };

            db.PdfFiles.Add(new PdfFile { RowID = 5, PdfFilepath = "x.pdf" });
            db.OutboxMessages.Add(new OutboxMessage { Type = "OpenTextRequest", Status = EOutBoxStatus.PENDING, Payload = JsonSerializer.Serialize(payload), AdditionalInfo = JsonSerializer.Serialize(add), CreatedAt = System.DateTime.UtcNow });
            db.OutboxMessages.Add(new OutboxMessage { Type = "SagaPdfRqrAssgn", Status = EOutBoxStatus.START, Payload = "s1", CreatedAt = System.DateTime.UtcNow });
            db.Requirements.Add(new Requirement { RequirementID = 10, InnerStatus = ERequirementInnerStatus.FileOrInformationArrived, UpdateUser = "u" });
            db.SaveChanges();

            // הכנת ServiceProvider עם תלויות נחוצות
            var services = new ServiceCollection();
            services.AddSingleton(db);
            services.AddLogging();
            services.Configure<AppSettings>(opt => { opt.UpdatingUser = "AutoUpdate"; });
            services.Configure<PdfSettings>(opt => { opt.SourcePath = "c:\\src"; opt.TargetBlPath = "c:\\bl"; opt.TargetOtPath = "c:\\ot"; });
            services.Configure<OpenTextSettings>(opt =>
            {
                opt.OpenTextUrl = "https://fake";
                opt.MaximumRetryNum = 3;
                opt.LastUpdateMaximumRetry = System.DateTime.UtcNow.AddDays(-1);
                opt.DemographyAppCode = 430;
            });
            services.AddScoped<IRequirementRepository, RequirementRepository>();
            services.AddScoped<IPdfFileRepository, PdfFileRepository>();
            services.AddScoped<IOutBoxRepository, OutBoxRepository>();
            services.AddScoped<IRollbackService, RollbackService>();

            // Mock ל-IOpenTextService שמחזיר nodeId
            var otMock = new Mock<IOpenTextService>();
            var fakeResponse = new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"nodeId\": 12345}")
            };
            var res =  otMock.Setup(x => x.UploadFileAsync(It.IsAny<PdfRequirementAssignment.Application.DTOs.OpenTextPayload>(), It.IsAny<string>(), It.IsAny<CancellationToken>()))
                  .ReturnsAsync(fakeResponse);

            services.AddScoped<IOpenTextService>(_ => otMock.Object);
            
            services.AddSingleton(otMock.Object);

            // 7) ה-Processor
            services.AddSingleton<OutboxProcessor>();


            var sp = services.BuildServiceProvider();
            var logger = sp.GetRequiredService<ILogger<OutboxProcessor>>();
            var proc = new OutboxProcessor(sp, logger,
                sp.GetRequiredService<IOptions<OpenTextSettings>>(),
                sp.GetRequiredService<IOptions<AppSettings>>(),
                sp.GetRequiredService<IOptions<PdfSettings>>()
            );

            var cts = new CancellationTokenSource();
            cts.CancelAfter(1000); // נריץ קצר

            await proc.StartAsync(CancellationToken.None);
            await Task.Delay(200, CancellationToken.None);
            await proc.StopAsync(CancellationToken.None);

            var updated = await db.PdfFiles.FirstAsync(x => x.RowID == 5);
            updated.OT_GUID.Should().Be(12345);
        }
    }
}
