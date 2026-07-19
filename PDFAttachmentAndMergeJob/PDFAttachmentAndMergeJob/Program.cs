using Clalit.Utilities.Core.LoggingManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using PDFAttachmentAndMergeJob.Application.Interfaces;
using PDFAttachmentAndMergeJob.Application.Services;
using PDFAttachmentAndMergeJob.Configuration;
using PDFAttachmentAndMergeJob.Infrastructure;
using System.IO;

Directory.SetCurrentDirectory(AppContext.BaseDirectory);

IHost app =null;
try
{
    var builder = Host.CreateApplicationBuilder(args);
    // CONFIGURATION
    builder.Configuration
        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
        .AddEnvironmentVariables();
    
    builder.Services.Configure<PdfListGovJobApiSettings>(
        builder.Configuration.GetRequiredSection("PdfListGovJobApiSettings")
    );


    // LOGGING
    builder.Logging.ClearProviders();
    builder.Logging.AddConsole();
    builder.Logging.AddDebug();
    builder.Logging.AddProvider(new ClalitGlobalLoggerProvider());

    //SERVICES
    builder.Services.AddSingleton<GovProcessFilesService>();
    builder.Services.AddScoped<ITaharRepository, TaharRepository>();

    builder.Services.AddDbContext<TaharDBContext>((sp, options) =>
    {
        var cfg = sp.GetRequiredService<IOptions<PdfListGovJobApiSettings>>().Value;
        options.UseSqlServer(cfg.TaharConn);
    });

    // START UP
    app = builder.Build();
    var worker = app.Services.GetRequiredService<GovProcessFilesService>();
    await worker.Execute();
    Thread.Sleep(3000);
}
catch (Exception e)
{
    if (app != null)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogError("Fatal error = " + e.ToString()
                        + " stack trace = " + e.StackTrace.ToString());
    }
    else
    {
        Console.Error.WriteLine("Fatal error before host build:");
        Console.Error.WriteLine(e);
    }
    Thread.Sleep(3000);
}

