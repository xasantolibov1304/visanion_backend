namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using System.Text.Json.Nodes;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

internal static class FeedbackDraftSchema
{
    internal static readonly string Json = Build().ToJsonString();

    private static JsonObject Build() =>
        Object(
            ("overallScore", Integer()),
            ("riskLevel", Enum<RiskLevel>()),
            ("summary", String()),
            ("criteria", Array(Object(
                ("criterion", Enum<FeedbackCriterionKind>()),
                ("score", Integer()),
                ("comment", String())))),
            ("answers", Array(Object(
                ("turnNumber", Integer()),
                ("assessment", String()),
                ("betterAnswer", String()),
                ("flagged", Boolean())))));

    private static JsonObject Object(params (string Name, JsonNode Schema)[] properties) =>
        new()
        {
            ["type"] = "object",
            ["properties"] = new JsonObject(properties.Select(property =>
                KeyValuePair.Create(property.Name, (JsonNode?)property.Schema))),
            ["required"] = new JsonArray([.. properties.Select(property => (JsonNode)property.Name)]),
            ["additionalProperties"] = false
        };

    private static JsonObject Array(JsonNode items) => new() { ["type"] = "array", ["items"] = items };

    private static JsonObject Integer() => new() { ["type"] = "integer" };

    private static JsonObject String() => new() { ["type"] = "string" };

    private static JsonObject Boolean() => new() { ["type"] = "boolean" };

    private static JsonObject Enum<TEnum>()
        where TEnum : struct, System.Enum =>
        new()
        {
            ["type"] = "string",
            ["enum"] = new JsonArray([.. System.Enum.GetNames<TEnum>().Select(name => (JsonNode)name)])
        };
}
