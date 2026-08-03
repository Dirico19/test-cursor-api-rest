using Microsoft.Extensions.DependencyInjection;

namespace Dirico.Planner.Application.Abstractions.Messaging;

public sealed class Mediator(IServiceProvider serviceProvider) : IMediator
{
    public async Task<TResponse> Send<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        var handler = serviceProvider.GetRequiredService(handlerType);

        var behaviorType = typeof(IPipelineBehavior<,>).MakeGenericType(requestType, typeof(TResponse));
        var behaviors = serviceProvider.GetServices(behaviorType).Reverse().ToArray();

        RequestHandlerDelegate<TResponse> handlerDelegate = () =>
        {
            var handleMethod = handlerType.GetMethod(nameof(IRequestHandler<IRequest<TResponse>, TResponse>.Handle))
                ?? throw new InvalidOperationException($"Handler for {requestType.Name} was not found.");

            return (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken])!;
        };

        foreach (var behavior in behaviors)
        {
            var next = handlerDelegate;
            handlerDelegate = () =>
            {
                var handleMethod = behaviorType.GetMethod(nameof(IPipelineBehavior<IRequest<TResponse>, TResponse>.Handle))
                    ?? throw new InvalidOperationException($"Behavior for {requestType.Name} was not found.");

                return (Task<TResponse>)handleMethod.Invoke(behavior, [request, next, cancellationToken])!;
            };
        }

        return await handlerDelegate();
    }
}
