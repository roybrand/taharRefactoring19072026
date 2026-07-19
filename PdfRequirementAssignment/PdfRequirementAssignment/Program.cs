using Clalit.Utilities.Core.LoggingManagment;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.EventLog;
using PdfRequirementAssignment.Application.Interfaces;
using PdfRequirementAssignment.Application.Services;
using PdfRequirementAssignment.Application.Steps;
using PdfRequirementAssignment.Infrastructure;
using PdfRequirementAssignment.Infrastructure.Configuration;
using PdfRequirementAssignment.Infrastructure.Outbox;
using PdfRequirementAssignment.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);


builder.Logging.AddProvider(
    new ClalitGlobalLoggerProvider());


builder.Logging.AddEventLog(new EventLogSettings() { LogName = "Taar.NetCore" });


builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// Add services to the container.
//כאן מוגדר סדר השלבים לסאגה - שינוי בסדר הטעינה ישנה את סדר הפעולות
builder.Services.AddScoped<IProcessStep,  ValidationFieldsStep>();
builder.Services.AddScoped<IProcessStep,  CountPdfPagesStep>();
builder.Services.AddScoped<IProcessStep,  DeterminePdfStatusStep>();
builder.Services.AddScoped<IProcessStep,  MoveFileStep>();
builder.Services.AddScoped<IProcessStep,  UpdatePdfStep>();//עדכון הנתיב הנוכחי
builder.Services.AddScoped<IProcessStep,  RunOtProcessStep>();//הוספת שורה להרצת בקגראונד -API+callback עדכון הדרישה
//////////////////////////////////builder.Services.AddScoped<IProcessStep,UpdateRequirementStep>();

builder.Services.AddScoped<IHandShakeService, HandshakeService>();
builder.Services.AddHttpClient<IOpenTextService, OpenTextService>();
builder.Services.AddScoped<ISagaRunner,SagaRunner>();
builder.Services.AddScoped<IRollbackService,RollbackService>();
builder.Services.AddScoped<RequirementPdfService>();
builder.Services.AddScoped<IRequirementRepository,RequirementRepository>();
builder.Services.AddScoped<IPdfFileRepository,PdfFileRepository>();
builder.Services.AddScoped<IOutBoxRepository, OutBoxRepository>();
builder.Services.AddHostedService<OutboxProcessor>();

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.Services.Configure<PdfSettings>(builder.Configuration.GetSection("PdfSettings"));
builder.Services.Configure<OpenTextSettings>(builder.Configuration.GetSection("OpenTextSettings"));
builder.Services.Configure<HandShakeSettings>(builder.Configuration.GetSection("HandShakeSettings"));
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
MsgLoaderService.Load();
var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
