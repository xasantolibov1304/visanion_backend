namespace Visanion.Modules.Catalog.Presentation.DocumentTypes.Requests;

using Visanion.Modules.Catalog.Domain.DocumentTypes;

internal sealed record UpdateDocumentTypeRequest
{
    public DocumentCategory Category { get; init; }
    public int SortOrder { get; init; }
    public bool AllowsMultipleFiles { get; init; }
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
