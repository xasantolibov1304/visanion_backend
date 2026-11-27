namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Domain;
using Visanion.Common.Infrastructure.Ai;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed partial class GeminiSpeechClient(
    HttpClient httpClient,
    IOptions<AiOptions> aiOptions,
    ILogger<GeminiSpeechClient> logger)
{
    private const string ApiKeyHeader = "x-goog-api-key";
    private const string JsonMediaType = "application/json";

    public async Task<Result<GeminiReply>> GenerateAsync(string model, JsonObject body, CancellationToken cancellationToken)
    {
        var gemini = aiOptions.Value.Gemini;
        if (!gemini.IsConfigured || string.IsNullOrWhiteSpace(model))
        {
            LogNotConfigured();
            return Result.Failure<GeminiReply>(InterviewErrors.SpeechUnavailable);
        }

        using var request = new HttpRequestMessage(HttpMethod.Post, $"v1beta/models/{Uri.EscapeDataString(model)}:generateContent")
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, JsonMediaType)
        };

        request.Headers.Add(ApiKeyHeader, gemini.ApiKey);

        try
        {
            using var response = await httpClient.SendAsync(request, cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                LogProviderStatus((int)response.StatusCode);
                return Result.Failure<GeminiReply>(InterviewErrors.SpeechUnavailable);
            }

            await using var content = await response.Content.ReadAsStreamAsync(cancellationToken);
            using var document = await JsonDocument.ParseAsync(content, cancellationToken: cancellationToken);

            return GeminiReply.Read(document.RootElement, model);
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or FormatException
                                              || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            LogProviderUnreachable(exception.GetType().Name);
            return Result.Failure<GeminiReply>(InterviewErrors.SpeechUnavailable);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Speech needs Ai:Gemini:ApiKey and the Interviews:Speech models")]
    private partial void LogNotConfigured();

    [LoggerMessage(Level = LogLevel.Warning, Message = "Speech provider answered {StatusCode}")]
    private partial void LogProviderStatus(int statusCode);

    [LoggerMessage(Level = LogLevel.Warning, Message = "Speech provider could not be used: {Reason}")]
    private partial void LogProviderUnreachable(string reason);
}
