namespace Visanion.Modules.Documents.Application.Documents.GetMyDocument;

using Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

public sealed record DocumentResponse(DocumentSummaryResponse Document, IReadOnlyList<ExtractedFieldResponse> Fields);
