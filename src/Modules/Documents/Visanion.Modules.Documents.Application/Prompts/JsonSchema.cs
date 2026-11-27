namespace Visanion.Modules.Documents.Application.Prompts;

using System.Text.Json.Nodes;

internal static class JsonSchema
{
    internal static JsonObject Object(params (string Name, JsonNode Schema)[] properties) =>
        new()
        {
            ["type"] = "object",
            ["properties"] = new JsonObject(properties.Select(property =>
                KeyValuePair.Create(property.Name, (JsonNode?)property.Schema))),
            ["required"] = new JsonArray([.. properties.Select(property => (JsonNode)property.Name)]),
            ["additionalProperties"] = false
        };

    internal static JsonObject Array(JsonNode items) => new() { ["type"] = "array", ["items"] = items };

    internal static JsonObject String() => new() { ["type"] = "string" };

    internal static JsonObject Boolean() => new() { ["type"] = "boolean" };

    internal static JsonObject Enum<TEnum>()
        where TEnum : struct, System.Enum =>
        new()
        {
            ["type"] = "string",
            ["enum"] = new JsonArray([.. System.Enum.GetNames<TEnum>().Select(name => (JsonNode)name)])
        };
}
