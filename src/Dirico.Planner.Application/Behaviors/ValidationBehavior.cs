using Dirico.Planner.Application.Abstractions.Messaging;
using Dirico.Planner.Application.Results;
using FluentValidation;
using FluentValidation.Results;

namespace Dirico.Planner.Application.Behaviors;

public sealed class ValidationBehavior<TRequest, TResponse>(
    IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (!validators.Any())
        {
            return await next();
        }

        var context = new ValidationContext<TRequest>(request);
        ValidationResult[] validationResults = await Task.WhenAll(
            validators.Select(validator => validator.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(result => result.Errors)
            .Where(failure => failure is not null)
            .ToList();

        if (failures.Count != 0)
        {
            var errors = failures
                .GroupBy(failure => failure.PropertyName)
                .ToDictionary(
                    group => group.Key,
                    group => group.Select(failure => failure.ErrorMessage).ToArray());

            if (typeof(IResult).IsAssignableFrom(typeof(TResponse)))
            {
                var resultGenericType = typeof(TResponse).GenericTypeArguments[0];
                var failureMethod = typeof(Result)
                    .GetMethod(nameof(Result.Failure))?
                    .MakeGenericMethod(resultGenericType);

                if (failureMethod is not null)
                {
                    return (TResponse)failureMethod.Invoke(
                        null,
                        new object[] { ResultCodes.Validation, "One or more validation errors occurred.", errors })!;
                }
            }

            // If request/response types are not Result-based, this is unexpected in the current design.
            throw new InvalidOperationException("Validation failed but request handler does not return a Result<T>.");
        }

        return await next();
    }
}
