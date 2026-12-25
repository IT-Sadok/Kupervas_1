using ClinicHub.Domain.Entities;
using System;
using ClinicHub.Application.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClinicHub.Infrastructure.Persistence.Repositories;

internal sealed class ClinicRepository(ClinicHubDbContext dbContext) : IClinicRepository
{
    public async Task AddAsync(Clinic clinic, CancellationToken cancellationToken)
    {
        await dbContext.Clinics.AddAsync(clinic, cancellationToken);
    }

    public async Task<IReadOnlyList<Clinic>> GetAllAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Clinics.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Clinic?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        return await dbContext.Clinics.FirstOrDefaultAsync(clinic => clinic.Id == id, cancellationToken);
    }

    public void Remove(Clinic clinic)
    {
        dbContext.Clinics.Remove(clinic);
    }
}