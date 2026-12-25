using ClinicHub.Domain.Entities;
using System;

namespace ClinicHub.Application.Abstractions.Persistence;

public interface IClinicRepository
{
    Task AddAsync(Clinic clinic, CancellationToken cancellationToken);

    Task<IReadOnlyList<Clinic>> GetAllAsync(CancellationToken cancellationToken);

    Task<Clinic?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    void Remove(Clinic clinic);
}

