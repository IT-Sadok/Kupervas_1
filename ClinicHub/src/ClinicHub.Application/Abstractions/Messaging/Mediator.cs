using Microsoft.Extensions.DependencyInjection;

namespace ClinicHub.Application.Abstractions.Messaging;

internal sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public Task<TResponse> SendCommand<TCommand, TResponse>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand<TResponse>
    {
        return serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResponse>>()
            .Handle(command, cancellationToken);
    }

    public Task<TResponse> SendQuery<TQuery, TResponse>(TQuery query, CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResponse>
    {
        return serviceProvider.GetRequiredService<IQueryHandler<TQuery, TResponse>>()
            .Handle(query, cancellationToken);
    }
}
