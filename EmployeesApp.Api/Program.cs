using EmployeesApp.Application.Interfaces;
using EmployeesApp.Application.Services;
using EmployeesApp.Infrastructure.Parser;
using EmployeesApp.Infrastructure.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File(
        path: "Logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        rollOnFileSizeLimit: false,
        retainedFileCountLimit: 7,
        shared: true // allow multiple threads/processes
    )
    .CreateLogger();

builder.Host.UseSerilog(); // Replace default logger

// Add services to the container.
builder.Services.AddScoped<ICsvEmployeeProjectParser, CsvEmployeeProjectParser>();
builder.Services.AddScoped<IEmployeeProjectRepository, EmployeeProjectRepository>();
builder.Services.AddScoped<EmployeePairService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

app.UseCors();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
