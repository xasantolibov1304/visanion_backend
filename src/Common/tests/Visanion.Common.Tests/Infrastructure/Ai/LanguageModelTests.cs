namespace Visanion.Common.Tests.Infrastructure.Ai;

using System.Net;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Infrastructure.Ai;

public class LanguageModelTests
{
    private const string AnthropicStream =
        """
        event: message_start
        data: {"type":"message_start","message":{"model":"claude-test","usage":{"input_tokens":50,"output_tokens":1,"cache_read_input_tokens":200,"cache_creation_input_tokens":10}}}

        event: content_block_delta
        data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"Why the "}}

        event: content_block_delta
        data: {"type":"content_block_delta","index":0,"delta":{"type":"text_delta","text":"US?"}}

        event: message_delta
        data: {"type":"message_delta","usage":{"output_tokens":7}}

        event: message_stop
        data: {"type":"message_stop"}

        """;

    private const string GeminiStream =
        """
        data: {"candidates":[{"content":{"parts":[{"text":"thinking","thought":true},{"text":"Why the "}],"role":"model"}}],"modelVersion":"gemini-test"}

        data: {"candidates":[{"content":{"parts":[{"text":"US?"}],"role":"model"},"finishReason":"STOP"}],"usageMetadata":{"promptTokenCount":300,"cachedContentTokenCount":100,"candidatesTokenCount":6,"thoughtsTokenCount":20},"modelVersion":"gemini-test"}

        """;

    private const string Schema = "{\"type\":\"object\"}";

    private static readonly ModelRequest Request = new(
        ModelTier.Fast,
        "You are a consul.",
        [new ModelMessage(ModelRole.User, "<interview_started />")],
        200);

    [Fact]
    public async Task Anthropic_StreamsTextAndReportsUsage()
    {
        var handler = new FakeHttpHandler { ResponseBody = AnthropicStream };

        var reply = await Anthropic(handler).CompleteAsync(Request);

        Assert.True(reply.IsSuccess);
        Assert.Equal("Why the US?", reply.Data.Text);
        Assert.Equal(new ModelUsage("claude-test", 50, 7, 200, 10), reply.Data.Usage);
        Assert.Equal("key", handler.Requests[0].Headers.GetValues("x-api-key").Single());
        Assert.Contains("\"cache_control\":{\"type\":\"ephemeral\"}", handler.RequestBodies[0]);
        Assert.Contains("\"max_tokens\":200", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Gemini_SkipsThoughtsAndReportsUsage()
    {
        var handler = new FakeHttpHandler { ResponseBody = GeminiStream };

        var reply = await Gemini(handler).CompleteAsync(Request);

        Assert.True(reply.IsSuccess);
        Assert.Equal("Why the US?", reply.Data.Text);
        Assert.Equal(new ModelUsage("gemini-test", 200, 26, 100, 0), reply.Data.Usage);
        Assert.EndsWith("models/gemini-fast:streamGenerateContent?alt=sse", handler.Requests[0].RequestUri!.ToString());
        Assert.Contains("\"maxOutputTokens\":1224", handler.RequestBodies[0]);
        Assert.Contains("\"systemInstruction\":{\"parts\":[{\"text\":\"You are a consul.\"}]}", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Anthropic_AsksForStructuredOutputWhenASchemaIsGiven()
    {
        var handler = new FakeHttpHandler { ResponseBody = AnthropicStream };

        await Anthropic(handler).CompleteAsync(Request with { OutputJsonSchema = Schema });

        Assert.Contains("\"output_config\":{\"format\":{\"type\":\"json_schema\",\"schema\":" + Schema + "}}", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Anthropic_SendsAPdfAsADocumentBlockBeforeTheText()
    {
        var handler = new FakeHttpHandler { ResponseBody = AnthropicStream };

        await Anthropic(handler).CompleteAsync(Request with { Messages = [AttachedMessage("application/pdf")] });

        Assert.Contains(
            "\"content\":[{\"type\":\"document\",\"source\":{\"type\":\"base64\",\"media_type\":\"application/pdf\",\"data\":\"AQID\"}},{\"type\":\"text\",\"text\":\"Read it.\"}]",
            handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Anthropic_SendsAnImageAsAnImageBlock()
    {
        var handler = new FakeHttpHandler { ResponseBody = AnthropicStream };

        await Anthropic(handler).CompleteAsync(Request with { Messages = [AttachedMessage("image/png")] });

        Assert.Contains("{\"type\":\"image\",\"source\":{\"type\":\"base64\",\"media_type\":\"image/png\"", handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Gemini_SendsAnAttachmentAsInlineDataBeforeTheText()
    {
        var handler = new FakeHttpHandler { ResponseBody = GeminiStream };

        await Gemini(handler).CompleteAsync(Request with { Messages = [AttachedMessage("image/jpeg")] });

        Assert.Contains(
            "\"parts\":[{\"inlineData\":{\"mimeType\":\"image/jpeg\",\"data\":\"AQID\"}},{\"text\":\"Read it.\"}]",
            handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Gemini_AsksForJsonWhenASchemaIsGiven()
    {
        var handler = new FakeHttpHandler { ResponseBody = GeminiStream };

        await Gemini(handler).CompleteAsync(Request with { OutputJsonSchema = Schema });

        Assert.Contains("\"responseMimeType\":\"application/json\",\"responseJsonSchema\":" + Schema, handler.RequestBodies[0]);
    }

    [Fact]
    public async Task Stream_RetriesOnceAfterATransientFailure()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.ServiceUnavailable) { ResponseBody = AnthropicStream };

        var reply = await Anthropic(handler).CompleteAsync(Request);

        Assert.True(reply.IsSuccess);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Stream_WhenTheProviderKeepsFailing_ReportsProviderUnavailable()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.ServiceUnavailable, HttpStatusCode.ServiceUnavailable);

        var reply = await Anthropic(handler).CompleteAsync(Request);

        Assert.Equal(AiErrors.ProviderUnavailable, reply.Error);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task Stream_DoesNotRetryARejectedRequest()
    {
        var handler = new FakeHttpHandler(HttpStatusCode.Unauthorized);

        var reply = await Gemini(handler).CompleteAsync(Request);

        Assert.Equal(AiErrors.ProviderUnavailable, reply.Error);
        Assert.Single(handler.Requests);
    }

    [Fact]
    public async Task Stream_WhenAChunkIsUnreadable_ReportsProviderUnavailable()
    {
        var handler = new FakeHttpHandler { ResponseBody = "data: {not json\n\n" };

        var reply = await Anthropic(handler).CompleteAsync(Request);

        Assert.Equal(AiErrors.ProviderUnavailable, reply.Error);
    }

    private static ModelMessage AttachedMessage(string contentType) =>
        new(ModelRole.User, "Read it.", [new ModelAttachment([1, 2, 3], contentType)]);

    private static AnthropicLanguageModel Anthropic(FakeHttpHandler handler) =>
        new(Client(handler, "https://anthropic.test/"), Options(), NullLogger<AnthropicLanguageModel>.Instance);

    private static GeminiLanguageModel Gemini(FakeHttpHandler handler) =>
        new(Client(handler, "https://gemini.test/"), Options(), NullLogger<GeminiLanguageModel>.Instance);

    private static HttpClient Client(FakeHttpHandler handler, string baseUrl) => new(handler) { BaseAddress = new Uri(baseUrl) };

    private static IOptions<AiOptions> Options() =>
        Microsoft.Extensions.Options.Options.Create(new AiOptions
        {
            Anthropic = new AiProviderOptions
            {
                ApiKey = "key",
                Models = new AiModelOptions { Fast = "claude-fast", Strong = "claude-strong" }
            },
            Gemini = new AiProviderOptions
            {
                ApiKey = "key",
                ReasoningTokenAllowance = 1024,
                Models = new AiModelOptions { Fast = "gemini-fast", Strong = "gemini-strong" }
            }
        });
}
