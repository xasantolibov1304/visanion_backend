namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

internal sealed class AnthropicLanguageModel(
    HttpClient httpClient,
    IOptions<AiOptions> options,
    ILogger<AnthropicLanguageModel> logger) : ILanguageModel
{
    private const string MessagesPath = "v1/messages";
    private const string ApiKeyHeader = "x-api-key";
    private const string VersionHeader = "anthropic-version";
    private const string ApiVersion = "2023-06-01";

    public Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default) =>
        ModelReplies.CollectAsync(StreamAsync(request, cancellationToken), cancellationToken);

    public IAsyncEnumerable<ModelChunk> StreamAsync(ModelRequest request, CancellationToken cancellationToken = default)
    {
        var provider = options.Value.Anthropic;
        var model = provider.ModelFor(request.Tier);

        return ModelStreaming.StreamAsync(
            httpClient,
            () => CreateHttpRequest(request, provider, model),
            AnthropicEvents.Parse,
            new UsageCounter(model),
            logger,
            cancellationToken);
    }

    internal static JsonObject CreateBody(ModelRequest request, string model, int reasoningTokenAllowance)
    {
        var body = new JsonObject
        {
            ["model"] = model,
            ["max_tokens"] = request.MaxOutputTokens + reasoningTokenAllowance,
            ["stream"] = true,
            ["system"] = new JsonArray(new JsonObject
            {
                ["type"] = "text",
                ["text"] = request.SystemPrompt,
                ["cache_control"] = new JsonObject { ["type"] = "ephemeral" }
            }),
            ["messages"] = new JsonArray([.. request.Messages.Select(message => (JsonNode)new JsonObject
            {
                ["role"] = message.Role == ModelRole.User ? "user" : "assistant",
                ["content"] = AnthropicContent.From(message)
            })])
        };

        if (request.OutputJsonSchema is not null)
        {
            body["output_config"] = new JsonObject
            {
                ["format"] = new JsonObject
                {
                    ["type"] = "json_schema",
                    ["schema"] = JsonNode.Parse(request.OutputJsonSchema)
                }
            };
        }

        return body;
    }

    private static HttpRequestMessage CreateHttpRequest(ModelRequest request, AiProviderOptions provider, string model)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, MessagesPath)
        {
            Content = ModelHttp.JsonContent(CreateBody(request, model, provider.ReasoningTokenAllowance))
        };

        httpRequest.Headers.Add(ApiKeyHeader, provider.ApiKey);
        httpRequest.Headers.Add(VersionHeader, ApiVersion);

        return httpRequest;
    }
}
