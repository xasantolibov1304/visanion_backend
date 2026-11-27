namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json;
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

    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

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

    internal static object CreateBody(ModelRequest request, string model) =>
        new
        {
            Model = model,
            MaxTokens = request.MaxOutputTokens,
            Stream = true,
            System = new[]
            {
                new { Type = "text", Text = request.SystemPrompt, CacheControl = new { Type = "ephemeral" } }
            },
            Messages = request.Messages
                .Select(message => new { Role = message.Role == ModelRole.User ? "user" : "assistant", Content = message.Text })
                .ToArray()
        };

    private static HttpRequestMessage CreateHttpRequest(ModelRequest request, AiProviderOptions provider, string model)
    {
        var httpRequest = new HttpRequestMessage(HttpMethod.Post, MessagesPath)
        {
            Content = ModelHttp.JsonContent(CreateBody(request, model), SerializerOptions)
        };

        httpRequest.Headers.Add(ApiKeyHeader, provider.ApiKey);
        httpRequest.Headers.Add(VersionHeader, ApiVersion);

        return httpRequest;
    }
}
