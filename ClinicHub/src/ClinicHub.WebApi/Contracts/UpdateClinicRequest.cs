namespace ClinicHub.WebApi.Contracts;

public sealed record UpdateClinicRequest(string Name, string Address, string PhoneNumber, string Email)
{
}

