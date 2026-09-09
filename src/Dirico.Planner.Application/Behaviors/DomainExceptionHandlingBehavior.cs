using Dirico.Planner.Application.Results;
using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Domain.Exceptions;

namespace Dirico.Planner.Application.Behaviors;

public sealed class DomainExceptionHandlingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next();
        }
        catch (DomainException dex)
        {
            if (typeof(IResult).IsAssignableFrom(typeof(TResponse)))
            {
                var resultGenericType = typeof(TResponse).GenericTypeArguments[0];
                var failureMethod = typeof(Result)
                    .GetMethod(nameof(Result.Failure))?
                    .MakeGenericMethod(resultGenericType);

                if (failureMethod is not null)
                {
                    var code = dex switch
                    {
                        EntityNotFoundException => ResultCodes.NotFound,
                        BusinessRuleViolationException => ResultCodes.DomainError,
                        _ => ResultCodes.DomainError
                    };

                    return (TResponse)failureMethod.Invoke(
                        null,
                        new object[] { code, dex.Message, null })!;
                }
            }

            // If response is not Result<T>, rethrow
            throw;
        }
    }
}
