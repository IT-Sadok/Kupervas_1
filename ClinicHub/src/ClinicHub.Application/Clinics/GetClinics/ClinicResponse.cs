using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicHub.Application.Clinics.GetClinics;

public sealed record ClinicResponse(Guid Id, string Name, string Address, string PhoneNumber, string Email, bool IsActive)
{ 
}
