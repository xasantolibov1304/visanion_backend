namespace Visanion.Modules.Documents.Application.Documents.GetMyDocument;

using Visanion.Modules.Documents.Domain.ExtractedFields;

public sealed record ExtractedFieldResponse(DocumentField Field, string Value);
