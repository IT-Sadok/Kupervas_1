using Microsoft.Extensions.DependencyInjection;
using System.Collections.Concurrent;

namespace ClinicHub.Application.Abstractions.Messaging;

internal sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    private static readonly ConcurrentDictionary<Type, object> CommandWrappers = new();
    private static readonly ConcurrentDictionary<Type, object> QueryWrappers = new();


    public Task<TResponse> Send<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
    {
        var wrapper = (CommandWrapper<TResponse>)CommandWrappers.GetOrAdd(command.GetType(),
            type => Activator.CreateInstance(typeof(CommandWrapper<>).MakeGenericType(type, typeof(TResponse)))!);
        return wrapper.Handle(command, serviceProvider, cancellationToken);
    }


    public Task<TResponse> Send<TResponse>(IQuery<TResponse> query, CancellationToken cancellationToken = default)
    {
        var wrapper = (QueryWrapper<TResponse>)QueryWrappers.GetOrAdd(query.GetType(),
            type => Activator.CreateInstance(typeof(QueryWrapper<>).MakeGenericType(type, typeof(TResponse)))!);
        return wrapper.Handle(query, serviceProvider, cancellationToken);
    }

    private abstract class CommandWrapper<TResponse>
    {
        public abstract Task<TResponse> Handle(ICommand<TResponse> command, IServiceProvider provider, CancellationToken cancellationToken);
    }

    private sealed class CommandWrapper<TCommand, TResponse> : CommandWrapper<TResponse>
        where TCommand : ICommand<TResponse>
    {
        public override Task<TResponse> Handle(ICommand<TResponse> command, IServiceProvider provider, CancellationToken cancellationToken)
            => provider.GetRequiredService<ICommandHandler<TCommand, TResponse>>().Handle((TCommand)command, cancellationToken);
    }

    private abstract class QueryWrapper<TResponse>
    {
        public abstract Task<TResponse> Handle(IQuery<TResponse> query, IServiceProvider provider, CancellationToken cancellationToken);
    }

    private sealed class QueryWrapper<TQuery, TResponse> : QueryWrapper<TResponse>
        where TQuery : IQuery<TResponse>
    {
        public override Task<TResponse> Handle(IQuery<TResponse> query, IServiceProvider provider, CancellationToken cancellationToken)
            => provider.GetRequiredService<IQueryHandler<TQuery, TResponse>>().Handle((TQuery)query, cancellationToken);
    }
}
