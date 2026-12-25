using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Abstractions.Persistence;

namespace ClinicHub.Application.Clinics.UpdateClinic;

internal sealed class UpdateClinicCommandHandler(IClinicRepository clinicRepository, IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateClinicCommand, bool> 
{ 
    public async Task<bool> Handle(UpdateClinicCommand command, CancellationToken cancellationToken)
    {
        var clinic = await clinicRepository.GetByIdAsync(command.Id, cancellationToken);
        if (clinic is null)
        {
            return false;
        }

        clinic.Update(command.Name, command.Address, command.PhoneNumber, command.Email);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
