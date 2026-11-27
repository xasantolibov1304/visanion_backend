namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json.Nodes;
using Visanion.Common.Application.Ai;

internal static class GeminiParts
{
    internal static JsonArray Text(string text) => new(new JsonObject { ["text"] = text });

    internal static JsonArray From(ModelMessage message) =>
        new([
            .. message.AttachedFiles.Select(Attachment),
            new JsonObject { ["text"] = message.Text }
        ]);

    private static JsonNode Attachment(ModelAttachment attachment) =>
        new JsonObject
        {
            ["inlineData"] = new JsonObject
            {
                ["mimeType"] = attachment.ContentType,
                ["data"] = Convert.ToBase64String(attachment.Content)
            }
        };
}
