using ClinicHub.Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicHub.Application.Clinics.CreateClinic
{
    public sealed record CreateClinicCommand(string Name, string Address, string PhoneNumber, string Email) : ICommand<Guid>;
}
