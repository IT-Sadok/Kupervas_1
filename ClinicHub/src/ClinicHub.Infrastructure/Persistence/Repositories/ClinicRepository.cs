using ClinicHub.Domain.Entities;
using System;
using ClinicHub.Application.Abstractions.Persistence;

namespace ClinicHub.Infrastructure.Persistence.Repositories
{
    internal sealed class ClinicRepository (ClinicHubDbContext dbContext) : IClinicRepository
    {
        public async Task AddAsync(Clinic clinic, CancellationToken cancellationToken)
        {
            dbContext.Clinics.Add(clinic);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
