namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentType;

using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record DocumentTypeDetailsResponse(
    Guid Id,
    string Code,
    DocumentCategory Category,
    int SortOrder,
    bool AllowsMultipleFiles,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Names { get; init; } = new Dictionary<string, string>();
}
