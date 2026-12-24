using ClinicHub.Domain.Entities;
using System;

namespace ClinicHub.Application.Abstractions.Persistence
{
    public interface IClinicRepository
    {
        Task AddAsync(Clinic clinic, CancellationToken cancellationToken);
    }
}
