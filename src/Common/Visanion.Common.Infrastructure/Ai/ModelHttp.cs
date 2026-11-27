namespace Visanion.Common.Infrastructure.Ai;

using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

internal static partial class ModelHttp
{
    private const int MaxAttempts = 2;
    private const string JsonMediaType = "application/json";

    private static readonly HashSet<HttpStatusCode> TransientStatusCodes =
    [
        HttpStatusCode.RequestTimeout,
        HttpStatusCode.TooManyRequests,
        HttpStatusCode.InternalServerError,
        HttpStatusCode.BadGateway,
        HttpStatusCode.ServiceUnavailable,
        HttpStatusCode.GatewayTimeout,
        (HttpStatusCode)529
    ];

    internal static StringContent JsonContent(object body, JsonSerializerOptions serializerOptions) =>
        new(JsonSerializer.Serialize(body, serializerOptions), Encoding.UTF8, JsonMediaType);

    internal static async Task<Result<SseStream>> OpenStreamAsync(
        HttpClient httpClient,
        Func<HttpRequestMessage> createRequest,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        for (var attempt = 1; attempt <= MaxAttempts; attempt++)
        {
            var response = await SendAsync(httpClient, createRequest, logger, cancellationToken);
            if (response is null)
            {
                continue;
            }

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStreamAsync(cancellationToken);
                return new SseStream(response, new StreamReader(content));
            }

            var statusCode = response.StatusCode;
            response.Dispose();
            LogProviderStatus(logger, (int)statusCode, attempt);

            if (!TransientStatusCodes.Contains(statusCode))
            {
                break;
            }
        }

        return Result.Failure<SseStream>(AiErrors.ProviderUnavailable);
    }

    private static async Task<HttpResponseMessage?> SendAsync(
        HttpClient httpClient,
        Func<HttpRequestMessage> createRequest,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        using var request = createRequest();
        try
        {
            return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
        }
        catch (HttpRequestException exception)
        {
            LogProviderUnreachable(logger, exception.GetType().Name);
            return null;
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            LogProviderUnreachable(logger, "Timeout");
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "AI provider answered {StatusCode} on attempt {Attempt}")]
    private static partial void LogProviderStatus(ILogger logger, int statusCode, int attempt);

    [LoggerMessage(Level = LogLevel.Warning, Message = "AI provider could not be reached: {Reason}")]
    private static partial void LogProviderUnreachable(ILogger logger, string reason);
}
