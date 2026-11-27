namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

internal sealed class GeminiLanguageModel(
    HttpClient httpClient,
    IOptions<AiOptions> options,
    ILogger<GeminiLanguageModel> logger) : ILanguageModel
{
    private const string ApiKeyHeader = "x-goog-api-key";

    private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

    public Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default) =>
        ModelReplies.CollectAsync(StreamAsync(request, cancellationToken), cancellationToken);

    public IAsyncEnumerable<ModelChunk> StreamAsync(ModelRequest request, CancellationToken cancellationToken = default)
    {
        var provider = options.Value.Gemini;
        var model = provider.ModelFor(request.Tier);

        return ModelStreaming.StreamAsync(
            httpClient,
            () => CreateHttpRequest(request, provider, model),
            GeminiEvents.Parse,
            new UsageCounter(model),
            logger,
            cancellationToken);
    }

    internal static object CreateBody(ModelRequest request, int reasoningTokenAllowance) =>
        new
        {
            SystemInstruction = new { Parts = new[] { new { Text = request.SystemPrompt } } },
            Contents = request.Messages
                .Select(message => new
                {
                    Role = message.Role == ModelRole.User ? "user" : "model",
                    Parts = new[] { new { message.Text } }
                })
                .ToArray(),
            GenerationConfig = new { MaxOutputTokens = request.MaxOutputTokens + reasoningTokenAllowance }
        };

    private static HttpRequestMessage CreateHttpRequest(ModelRequest request, AiProviderOptions provider, string model)
    {
        var path = $"v1beta/models/{Uri.EscapeDataString(model)}:streamGenerateContent?alt=sse";

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = ModelHttp.JsonContent(CreateBody(request, provider.ReasoningTokenAllowance), SerializerOptions)
        };

        httpRequest.Headers.Add(ApiKeyHeader, provider.ApiKey);

        return httpRequest;
    }
}
