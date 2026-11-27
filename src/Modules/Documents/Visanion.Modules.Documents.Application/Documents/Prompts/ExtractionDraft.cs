namespace Visanion.Modules.Documents.Application.Documents.Prompts;

using Visanion.Modules.Documents.Domain.ExtractedFields;

internal sealed record ExtractionDraft(bool KindMatches, IReadOnlyList<ExtractedField> Fields);
