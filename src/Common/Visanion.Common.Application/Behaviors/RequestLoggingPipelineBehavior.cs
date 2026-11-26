namespace Visanion.Common.Application.Behaviors;

using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;
using Visanion.Common.Domain;

internal sealed partial class RequestLoggingPipelineBehavior<TRequest, TResponse>(
    ILogger<RequestLoggingPipelineBehavior<TRequest, TResponse>> logger)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var startedAt = Stopwatch.GetTimestamp();

        LogProcessing(requestName);

        var response = await next(cancellationToken);

        var elapsedMilliseconds = (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

        if (response is Result { IsFailure: true } result)
        {
            LogCompletedWithError(requestName, result.Error.Code, elapsedMilliseconds);
        }
        else
        {
            LogCompleted(requestName, elapsedMilliseconds);
        }

        return response;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Processing request {RequestName}")]
    private partial void LogProcessing(string requestName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Completed request {RequestName} in {ElapsedMilliseconds} ms")]
    private partial void LogCompleted(string requestName, long elapsedMilliseconds);

    [LoggerMessage(
        Level = LogLevel.Warning,
        Message = "Completed request {RequestName} with error {ErrorCode} in {ElapsedMilliseconds} ms")]
    private partial void LogCompletedWithError(string requestName, string errorCode, long elapsedMilliseconds);
}
