namespace Visanion.Common.Infrastructure.Ai;

using System.Text;
using System.Text.Json;

internal static class GeminiEvents
{
    internal static ProviderEvent Parse(JsonElement root, UsageCounter usage)
    {
        if (root.TryGetProperty("error", out _))
        {
            return ProviderEvent.Failure;
        }

        usage.ModelId = root.StringOrNull("modelVersion") ?? usage.ModelId;

        if (root.TryGetProperty("usageMetadata", out var counts))
        {
            var cachedTokens = counts.IntOrZero("cachedContentTokenCount");

            usage.InputTokens = counts.IntOrZero("promptTokenCount") - cachedTokens;
            usage.OutputTokens = counts.IntOrZero("candidatesTokenCount") + counts.IntOrZero("thoughtsTokenCount");
            usage.CacheReadTokens = cachedTokens;
        }

        return ProviderEvent.Delta(Text(root));
    }

    private static string? Text(JsonElement root)
    {
        if (!root.TryGetProperty("candidates", out var candidates) || candidates.GetArrayLength() == 0
            || !candidates[0].TryGetProperty("content", out var content)
            || !content.TryGetProperty("parts", out var parts))
        {
            return null;
        }

        var text = new StringBuilder();
        foreach (var part in parts.EnumerateArray().Where(part => !IsThought(part)))
        {
            text.Append(part.StringOrNull("text"));
        }

        return text.ToString();
    }

    private static bool IsThought(JsonElement part) =>
        part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True;
}
