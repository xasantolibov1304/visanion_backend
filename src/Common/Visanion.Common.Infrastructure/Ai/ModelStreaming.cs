namespace Visanion.Common.Infrastructure.Ai;

using System.Runtime.CompilerServices;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Visanion.Common.Application.Ai;

internal static partial class ModelStreaming
{
    internal static async IAsyncEnumerable<ModelChunk> StreamAsync(
        HttpClient httpClient,
        Func<HttpRequestMessage> createRequest,
        Func<JsonElement, UsageCounter, ProviderEvent> parse,
        UsageCounter usage,
        ILogger logger,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        var opened = await ModelHttp.OpenStreamAsync(httpClient, createRequest, logger, cancellationToken);
        if (opened.IsFailure)
        {
            yield return ModelChunk.Failed(opened.Error);
            yield break;
        }

        await using var stream = opened.Data;

        while (true)
        {
            var read = await stream.ReadAsync(cancellationToken);
            var providerEvent = read.IsBroken ? ProviderEvent.Failure : Parse(read.Payload, parse, usage, logger);

            if (providerEvent.Failed)
            {
                yield return ModelChunk.Failed(AiErrors.ProviderUnavailable);
                yield break;
            }

            if (providerEvent.Ended)
            {
                break;
            }

            if (!string.IsNullOrEmpty(providerEvent.Text))
            {
                yield return ModelChunk.Text(providerEvent.Text);
            }
        }

        yield return ModelChunk.Completed(usage.ToUsage());
    }

    private static ProviderEvent Parse(
        string? payload,
        Func<JsonElement, UsageCounter, ProviderEvent> parse,
        UsageCounter usage,
        ILogger logger)
    {
        if (payload is null)
        {
            return ProviderEvent.End;
        }

        try
        {
            using var document = JsonDocument.Parse(payload);
            return parse(document.RootElement, usage);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or KeyNotFoundException)
        {
            LogUnreadableChunk(logger, exception.GetType().Name);
            return ProviderEvent.Failure;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "AI provider sent a chunk that could not be read: {Reason}")]
    private static partial void LogUnreadableChunk(ILogger logger, string reason);
}
