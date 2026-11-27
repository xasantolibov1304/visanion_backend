namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json.Nodes;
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

    internal static JsonObject CreateBody(ModelRequest request, int reasoningTokenAllowance)
    {
        var generationConfig = new JsonObject
        {
            ["maxOutputTokens"] = request.MaxOutputTokens + reasoningTokenAllowance
        };

        if (request.OutputJsonSchema is not null)
        {
            generationConfig["responseMimeType"] = "application/json";
            generationConfig["responseJsonSchema"] = JsonNode.Parse(request.OutputJsonSchema);
        }

        return new JsonObject
        {
            ["systemInstruction"] = new JsonObject { ["parts"] = GeminiParts.Text(request.SystemPrompt) },
            ["contents"] = new JsonArray([.. request.Messages.Select(message => (JsonNode)new JsonObject
            {
                ["role"] = message.Role == ModelRole.User ? "user" : "model",
                ["parts"] = GeminiParts.Text(message.Text)
            })]),
            ["generationConfig"] = generationConfig
        };
    }

    private static HttpRequestMessage CreateHttpRequest(ModelRequest request, AiProviderOptions provider, string model)
    {
        var path = $"v1beta/models/{Uri.EscapeDataString(model)}:streamGenerateContent?alt=sse";

        var httpRequest = new HttpRequestMessage(HttpMethod.Post, path)
        {
            Content = ModelHttp.JsonContent(CreateBody(request, provider.ReasoningTokenAllowance))
        };

        httpRequest.Headers.Add(ApiKeyHeader, provider.ApiKey);

        return httpRequest;
    }
}
