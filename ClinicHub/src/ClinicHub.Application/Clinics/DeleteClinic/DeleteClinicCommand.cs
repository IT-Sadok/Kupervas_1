using ClinicHub.Application.Abstractions.Messaging;


namespace ClinicHub.Application.Clinics.DeleteClinic;
public sealed record DeleteClinicCommand(Guid Id) : ICommand<bool>;
