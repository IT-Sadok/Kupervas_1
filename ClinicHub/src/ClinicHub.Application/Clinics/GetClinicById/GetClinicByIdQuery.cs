using ClinicHub.Application.Abstractions.Messaging;
using ClinicHub.Application.Clinics.GetClinics;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicHub.Application.Clinics.GetClinicById;

public sealed record GetClinicByIdQuery(Guid Id) : IQuery<ClinicResponse?>;
