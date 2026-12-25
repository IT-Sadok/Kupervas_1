using System;
using System.Collections.Generic;
using System.Text;
using ClinicHub.Application.Abstractions.Messaging;


namespace ClinicHub.Application.Clinics.GetClinics;

public sealed record GetClinicsQuery : IQuery<IReadOnlyList<ClinicResponse>>
{
}
