using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Abstractions.Persistence;


namespace ClinicHub.Application.Clinics.DeleteClinic;
internal sealed class DeleteClinicCommandHandler(IClinicRepository clinicRepository, IUnitOfWork unitOfWork) : ICommandHandler<DeleteClinicCommand, bool>
{
    public async Task<bool> Handle(DeleteClinicCommand command, CancellationToken cancellationToken)
    {
        var clinic = await clinicRepository.GetByIdAsync(command.Id, cancellationToken);
        if (clinic is null)
        {
            return false;
        }

        clinicRepository.Remove(clinic);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
