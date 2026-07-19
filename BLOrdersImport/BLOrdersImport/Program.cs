using BLOrdersImport.Application.Interfaces.Repositories;
using BLOrdersImport.Application.Interfaces.Services;
using BLOrdersImport.Application.Services;
using BLOrdersImport.Application.Services.MsgResult;
using BLOrdersImport.Application.Services.Steps;
using BLOrdersImport.Configuration;
using BLOrdersImport.Infrastructure.FileSystem;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AppSettings>(
    builder.Configuration.GetSection("AppSettings"));

builder.Services.AddScoped<IProcessedOrdersFileRepository, ProcessedOrdersFileRepository>();
builder.Services.AddScoped<IOrdersFileValidationService, OrdersFileValidationService>();
builder.Services.AddScoped<IFileTableReaderService, FileTableReaderService>();
builder.Services.AddScoped<IOrdersFileLoadService, OrdersFileLoadService>();

builder.Services.AddControllers();

MsgLoaderService.Load();

var app = builder.Build();

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
