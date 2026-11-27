namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json.Nodes;
using Visanion.Common.Application.Ai;

internal static class AnthropicContent
{
    internal static JsonNode From(ModelMessage message)
    {
        if (message.AttachedFiles.Count == 0)
        {
            return JsonValue.Create(message.Text);
        }

        var blocks = new JsonArray([.. message.AttachedFiles.Select(Attachment)])
        {
            new JsonObject { ["type"] = "text", ["text"] = message.Text }
        };

        return blocks;
    }

    private static JsonNode Attachment(ModelAttachment attachment) =>
        new JsonObject
        {
            ["type"] = attachment.IsPdf ? "document" : "image",
            ["source"] = new JsonObject
            {
                ["type"] = "base64",
                ["media_type"] = attachment.ContentType,
                ["data"] = Convert.ToBase64String(attachment.Content)
            }
        };
}
