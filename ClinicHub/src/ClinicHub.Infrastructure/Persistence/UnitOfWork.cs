using ClinicHub.Application.Abstractions.Persistence;

namespace ClinicHub.Infrastructure.Persistence;

internal sealed class UnitOfWork(ClinicHubDbContext dbContext) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await dbContext.SaveChangesAsync(cancellationToken);
    }

}