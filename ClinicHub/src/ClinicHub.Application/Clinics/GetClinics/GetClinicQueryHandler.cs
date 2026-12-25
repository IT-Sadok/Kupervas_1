using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Abstractions.Persistence;

namespace ClinicHub.Application.Clinics.GetClinics;

internal sealed class GetClinicsQueryHandler(IClinicRepository clinicRepository)
    : IQueryHandler<GetClinicsQuery, IReadOnlyList<ClinicResponse>>
{
    public async Task<IReadOnlyList<ClinicResponse>> Handle(GetClinicsQuery query, CancellationToken cancellationToken)
    {
        var clinics = await clinicRepository.GetAllAsync(cancellationToken);
        return clinics.Select(clinic => new ClinicResponse(clinic.Id, clinic.Name, clinic.Address, clinic.PhoneNumber, clinic.Email, clinic.IsActive)).ToList();
    }
}
