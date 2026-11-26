namespace Visanion.Common.Application.Behaviors;

using MediatR;
using Visanion.Common.Application.Exceptions;

internal sealed class ExceptionHandlingPipelineBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        try
        {
            return await next(cancellationToken);
        }
        catch (Exception exception) when (exception is not OperationCanceledException and not VisanionException)
        {
            throw new VisanionException(typeof(TRequest).Name, exception);
        }
    }
}
