namespace Visanion.Common.Application.Behaviors;

using System.Reflection;
using FluentValidation;
using MediatR;
using Visanion.Common.Application.Validation;
using Visanion.Common.Domain;

internal sealed class ValidationPipelineBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
    where TResponse : Result
{
    private static readonly MethodInfo GenericFailure = typeof(Result)
        .GetMethods(BindingFlags.Public | BindingFlags.Static)
        .Single(method => method is { Name: nameof(Result.Failure), IsGenericMethodDefinition: true });

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var failures = await ValidateAsync(request, cancellationToken);
        if (failures.Count == 0)
        {
            return await next(cancellationToken);
        }

        return CreateFailure(ValidationFailureMapper.ToValidationError(failures));
    }

    private async Task<List<FluentValidation.Results.ValidationFailure>> ValidateAsync(
        TRequest request,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);
        List<FluentValidation.Results.ValidationFailure> failures = [];

        foreach (var validator in validators)
        {
            var result = await validator.ValidateAsync(context, cancellationToken);
            failures.AddRange(result.Errors);
        }

        return failures;
    }

    private static TResponse CreateFailure(ValidationError error)
    {
        if (typeof(TResponse) == typeof(Result))
        {
            return (TResponse)Result.Failure(error);
        }

        var dataType = typeof(TResponse).GetGenericArguments()[0];

        return (TResponse)GenericFailure.MakeGenericMethod(dataType).Invoke(null, [error])!;
    }
}
