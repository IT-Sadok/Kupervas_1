using ClinicHub.Application.Abstractions.Persistence;
using ClinicHub.Infrastructure.Persistence;
using ClinicHub.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicHub.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {

        services.AddScoped<IClinicRepository, ClinicRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddDbContext<ClinicHubDbContext>(options => options.UseNpgsql(connectionString));
        return services;

    }
}
