namespace Visanion.Common.Application.Behaviors;

using System.Diagnostics;
using System.Runtime.CompilerServices;
using MediatR;
using Microsoft.Extensions.Logging;

internal sealed partial class StreamLoggingPipelineBehavior<TRequest, TResponse>(
    ILogger<StreamLoggingPipelineBehavior<TRequest, TResponse>> logger)
    : IStreamPipelineBehavior<TRequest, TResponse>
    where TRequest : IStreamRequest<TResponse>
{
    public async IAsyncEnumerable<TResponse> Handle(
        TRequest request,
        StreamHandlerDelegate<TResponse> next,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;
        var startedAt = Stopwatch.GetTimestamp();
        var chunkCount = 0;

        LogStarted(requestName);

        await foreach (var chunk in next().WithCancellation(cancellationToken))
        {
            chunkCount++;
            yield return chunk;
        }

        var elapsedMilliseconds = (long)Stopwatch.GetElapsedTime(startedAt).TotalMilliseconds;

        LogCompleted(requestName, chunkCount, elapsedMilliseconds);
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Streaming request {RequestName}")]
    private partial void LogStarted(string requestName);

    [LoggerMessage(
        Level = LogLevel.Information,
        Message = "Completed stream {RequestName} with {ChunkCount} chunks in {ElapsedMilliseconds} ms")]
    private partial void LogCompleted(string requestName, int chunkCount, long elapsedMilliseconds);
}
