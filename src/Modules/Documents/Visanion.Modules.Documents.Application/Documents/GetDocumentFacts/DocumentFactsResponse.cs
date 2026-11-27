namespace Visanion.Modules.Documents.Application.Documents.GetDocumentFacts;

using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.ExtractedFields;

public sealed record DocumentFactsResponse(Guid DocumentId, DocumentKind Kind, IReadOnlyList<DocumentFactResponse> Facts);

public sealed record DocumentFactResponse(DocumentField Field, string Value);
