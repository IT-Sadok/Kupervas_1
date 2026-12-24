using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Abstractions.Persistence;
using ClinicHub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicHub.Application.Clinics.CreateClinic;

internal sealed class CreateClinicCommandHandler(IClinicRepository clinicRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<CreateClinicCommand, Guid>
{
    public async Task<Guid> Handle(CreateClinicCommand command, CancellationToken cancellationToken)
    {
        var clinic = new Clinic(command.Name, command.Address, command.PhoneNumber, command.Email);
        await clinicRepository.AddAsync(clinic, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return clinic.Id;
    }
}

