namespace Visanion.Modules.Documents.Application.Documents.Prompts;

using Visanion.Modules.Documents.Application.Prompts;
using Visanion.Modules.Documents.Domain.ExtractedFields;

internal static class ExtractionDraftSchema
{
    internal static readonly string Json =
        JsonSchema.Object(
            ("kindMatches", JsonSchema.Boolean()),
            ("fields", JsonSchema.Array(JsonSchema.Object(
                ("field", JsonSchema.Enum<DocumentField>()),
                ("value", JsonSchema.String())))))
        .ToJsonString();
}
