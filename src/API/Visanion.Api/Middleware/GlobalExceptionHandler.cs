namespace Visanion.Api.Middleware;

using Microsoft.AspNetCore.Diagnostics;
using Visanion.Common.Application.Exceptions;
using Visanion.Common.Domain;
using Visanion.Common.Infrastructure.Data;
using Visanion.Common.Presentation.Results;

internal sealed partial class GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    private const string UnknownRequest = "unknown";

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var requestName = exception is VisanionException visanionException
            ? visanionException.RequestName
            : UnknownRequest;

        await ApiResults.Problem(Classify(httpContext, exception, requestName)).ExecuteAsync(httpContext);

        return true;
    }

    private Error Classify(HttpContext httpContext, Exception exception, string requestName)
    {
        if (exception is BadHttpRequestException)
        {
            LogBadRequest(httpContext.Features.Get<IExceptionHandlerFeature>()?.Endpoint?.DisplayName ?? UnknownRequest);
            return Error.BadRequest;
        }

        if (DatabaseExceptions.IsUniqueViolation(exception))
        {
            LogUniqueViolation(requestName);
            return Error.DuplicateKey;
        }

        LogUnhandledException(exception, requestName);
        return Error.Unexpected;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception while processing {RequestName}")]
    private partial void LogUnhandledException(Exception exception, string requestName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Request to {Endpoint} could not be bound")]
    private partial void LogBadRequest(string endpoint);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Unique constraint violated while processing {RequestName}")]
    private partial void LogUniqueViolation(string requestName);
}
