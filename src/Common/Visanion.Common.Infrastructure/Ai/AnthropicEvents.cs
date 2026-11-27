namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json;

internal static class AnthropicEvents
{
    private const string UsageProperty = "usage";
    private const string TextDeltaType = "text_delta";

    internal static ProviderEvent Parse(JsonElement root, UsageCounter usage) =>
        root.StringOrNull("type") switch
        {
            "message_start" => Start(root.GetProperty("message"), usage),
            "content_block_delta" => Delta(root.GetProperty("delta")),
            "message_delta" => Progress(root, usage),
            "message_stop" => ProviderEvent.End,
            "error" => ProviderEvent.Failure,
            _ => ProviderEvent.None
        };

    private static ProviderEvent Start(JsonElement message, UsageCounter usage)
    {
        usage.ModelId = message.StringOrNull("model") ?? usage.ModelId;

        if (message.TryGetProperty(UsageProperty, out var counts))
        {
            usage.InputTokens = counts.IntOrZero("input_tokens");
            usage.OutputTokens = counts.IntOrZero("output_tokens");
            usage.CacheReadTokens = counts.IntOrZero("cache_read_input_tokens");
            usage.CacheWriteTokens = counts.IntOrZero("cache_creation_input_tokens");
        }

        return ProviderEvent.None;
    }

    private static ProviderEvent Delta(JsonElement delta) =>
        delta.StringOrNull("type") == TextDeltaType ? ProviderEvent.Delta(delta.StringOrNull("text")) : ProviderEvent.None;

    private static ProviderEvent Progress(JsonElement root, UsageCounter usage)
    {
        if (root.TryGetProperty(UsageProperty, out var counts))
        {
            usage.OutputTokens = Math.Max(usage.OutputTokens, counts.IntOrZero("output_tokens"));
        }

        return ProviderEvent.None;
    }
}
