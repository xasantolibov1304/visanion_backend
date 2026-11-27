namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json.Nodes;

internal static class GeminiParts
{
    internal static JsonArray Text(string text) => new(new JsonObject { ["text"] = text });
}
