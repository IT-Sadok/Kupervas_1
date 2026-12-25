using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Abstractions.Persistence;
using ClinicHub.Application.Clinics.GetClinics;

namespace ClinicHub.Application.Clinics.GetClinicById;

internal sealed class GetClinicByIdQueryHandler(IClinicRepository clinicRepository) : IQueryHandler<GetClinicByIdQuery, ClinicResponse?>
{
    public async Task<ClinicResponse?> Handle(GetClinicByIdQuery query, CancellationToken cancellationToken)
    {
        var clinic = await clinicRepository.GetByIdAsync(query.Id, cancellationToken);
        if (clinic is null)
        {
            return null;
        }
        return new ClinicResponse(clinic.Id, clinic.Name, clinic.Address, clinic.PhoneNumber, clinic.Email, clinic.IsActive);
    }
}
