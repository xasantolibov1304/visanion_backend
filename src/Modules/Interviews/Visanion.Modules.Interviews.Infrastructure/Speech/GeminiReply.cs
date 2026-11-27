namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Text;
using System.Text.Json;
using Visanion.Common.Application.Ai;

internal sealed record GeminiReply(string Text, byte[]? Audio, string? AudioMimeType, ModelUsage Usage)
{
    internal static GeminiReply Read(JsonElement root, string model)
    {
        var text = new StringBuilder();
        byte[]? audio = null;
        string? audioMimeType = null;

        if (!TryGetParts(root, out var parts))
        {
            return new GeminiReply(string.Empty, null, null, ReadUsage(root, model));
        }

        foreach (var part in parts.EnumerateArray())
        {
            if (part.TryGetProperty("text", out var partText) && !IsThought(part))
            {
                text.Append(partText.GetString());
            }

            if (part.TryGetProperty("inlineData", out var inlineData))
            {
                audio = Convert.FromBase64String(inlineData.GetProperty("data").GetString() ?? string.Empty);
                audioMimeType = inlineData.TryGetProperty("mimeType", out var mimeType) ? mimeType.GetString() : null;
            }
        }

        return new GeminiReply(text.ToString(), audio, audioMimeType, ReadUsage(root, model));
    }

    private static bool TryGetParts(JsonElement root, out JsonElement parts)
    {
        parts = default;

        return root.TryGetProperty("candidates", out var candidates)
               && candidates.GetArrayLength() > 0
               && candidates[0].TryGetProperty("content", out var content)
               && content.TryGetProperty("parts", out parts);
    }

    private static bool IsThought(JsonElement part) =>
        part.TryGetProperty("thought", out var thought) && thought.ValueKind == JsonValueKind.True;

    private static ModelUsage ReadUsage(JsonElement root, string model)
    {
        var modelId = root.TryGetProperty("modelVersion", out var version) ? version.GetString() ?? model : model;

        if (!root.TryGetProperty("usageMetadata", out var counts))
        {
            return new ModelUsage(modelId, 0, 0, 0, 0);
        }

        var cached = Count(counts, "cachedContentTokenCount");

        return new ModelUsage(
            modelId,
            Count(counts, "promptTokenCount") - cached,
            Count(counts, "candidatesTokenCount") + Count(counts, "thoughtsTokenCount"),
            cached,
            0);
    }

    private static int Count(JsonElement counts, string property) =>
        counts.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt32() : 0;
}
