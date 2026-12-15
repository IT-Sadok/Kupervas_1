using Microsoft.Extensions.DependencyInjection;

namespace ClinicHub.Application.Abstractions.Messaging;

internal sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        => Invoke<TResponse>(typeof(ICommandHandler<,>), command.GetType(), command, cancellationToken);

    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
        => Invoke<TResponse>(typeof(IQueryHandler<,>), query.GetType(), query, cancellationToken);

    private Task<TResponse> Invoke<TResponse>(Type handlerDefinition, Type requestType, object request, CancellationToken cancellationToken)
    {
        var handlerType = handlerDefinition.MakeGenericType(requestType, typeof(TResponse));
        var handler = serviceProvider.GetRequiredService(handlerType);
        var method = handlerType.GetMethod("Handle")!;
        return (Task<TResponse>)method.Invoke(handler, new object[] { request, cancellationToken })!;
    }
}
