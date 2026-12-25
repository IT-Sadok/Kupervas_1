using ClinicHub.Application.Abstractions.Messaging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ClinicHub.Application.Clinics.UpdateClinic;
public sealed record UpdateClinicCommand(Guid Id, string Name, string Address, string PhoneNumber, string Email) : ICommand<bool>;
