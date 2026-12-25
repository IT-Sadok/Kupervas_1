using ClinicHub.Application;
using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Clinics.CreateClinic;
using ClinicHub.Application.Clinics.DeleteClinic;
using ClinicHub.Application.Clinics.GetClinicById;
using ClinicHub.Application.Clinics.GetClinics;
using ClinicHub.Application.Clinics.UpdateClinic;
using ClinicHub.Infrastructure;
using ClinicHub.Infrastructure.Persistence;
using ClinicHub.WebApi.Contracts;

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


app.MapPost("/clinics", async (CreateClinicCommand command, IMediator mediator, CancellationToken cancellationToken) =>
{
    var id = await mediator.SendCommand<CreateClinicCommand, Guid>(command, cancellationToken);
    return Results.Created($"/clinics/{id}", id);
});

app.MapGet("/clinics", async (IMediator mediator, CancellationToken cancellationToken) =>
{
    var clinics = await mediator.SendQuery<GetClinicsQuery, IReadOnlyList<ClinicResponse>>(new GetClinicsQuery(), cancellationToken);
    return Results.Ok(clinics);
});

app.MapGet("/clinics/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
{
    var clinic = await mediator.SendQuery<GetClinicByIdQuery, ClinicResponse?>(new GetClinicByIdQuery(id), cancellationToken);
    return clinic is not null ? Results.Ok(clinic) : Results.NotFound();
});

app.MapPut("/clinics/{id:guid}", async (Guid id, UpdateClinicRequest request, IMediator mediator, CancellationToken cancellationToken) =>
{
    var command = new UpdateClinicCommand(id, request.Name, request.Address, request.PhoneNumber, request.Email);
    var updated = await mediator.SendCommand<UpdateClinicCommand, bool>(command, cancellationToken);
    return updated ? Results.NoContent() : Results.NotFound();
});

app.MapDelete("/clinics/{id:guid}", async (Guid id, IMediator mediator, CancellationToken cancellationToken) =>
{
    var command = new DeleteClinicCommand(id);
    var deleted = await mediator.SendCommand<DeleteClinicCommand, bool>(command, cancellationToken);
    return deleted ? Results.NoContent() : Results.NotFound();
});

app.Run();