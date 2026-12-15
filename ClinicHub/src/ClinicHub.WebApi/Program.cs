using ClinicHub.Application;
using ClinicHub.Infrastructure;
using ClinicHub.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(
    builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Connection string 'Default' is not configured."));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/health/db", async (ClinicHubDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok("Database connection OK")
        : Results.Problem("Cannot connect to database"));

app.Run();
