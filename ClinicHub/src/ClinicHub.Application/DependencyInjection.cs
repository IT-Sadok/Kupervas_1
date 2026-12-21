using ClinicHub.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace ClinicHub.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IMediator, Mediator>();

        var handlerDefinitions = new[] { typeof(ICommandHandler<,>), typeof(IQueryHandler<,>) };

        var handlers = typeof(DependencyInjection).Assembly.GetTypes()
            .Where(type => type.IsClass && !type.IsAbstract);

        foreach (var handler in handlers)
        {
            foreach (var contract in handler.GetInterfaces())
            {
                if (contract.IsGenericType && handlerDefinitions.Contains(contract.GetGenericTypeDefinition()))
                {
                    services.AddScoped(contract, handler);
                }
            }
        }

        return services;
    }
}
