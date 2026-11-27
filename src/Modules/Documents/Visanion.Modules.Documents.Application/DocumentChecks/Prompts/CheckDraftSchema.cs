namespace Visanion.Modules.Documents.Application.DocumentChecks.Prompts;

using Visanion.Modules.Documents.Application.Prompts;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.DocumentFindings;

internal static class CheckDraftSchema
{
    internal static readonly string Json =
        JsonSchema.Object(
            ("riskLevel", JsonSchema.Enum<RiskLevel>()),
            ("summary", JsonSchema.String()),
            ("findings", JsonSchema.Array(JsonSchema.Object(
                ("severity", JsonSchema.Enum<FindingSeverity>()),
                ("title", JsonSchema.String()),
                ("detail", JsonSchema.String())))))
        .ToJsonString();
}
