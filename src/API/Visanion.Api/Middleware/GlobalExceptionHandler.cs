namespace Visanion.Api.Middleware;

using Microsoft.AspNetCore.Diagnostics;
using Visanion.Common.Application.Exceptions;
using Visanion.Common.Domain;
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

        LogUnhandledException(exception, requestName);

        await ApiResults.Problem(Error.Unexpected).ExecuteAsync(httpContext);

        return true;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Unhandled exception while processing {RequestName}")]
    private partial void LogUnhandledException(Exception exception, string requestName);
}
