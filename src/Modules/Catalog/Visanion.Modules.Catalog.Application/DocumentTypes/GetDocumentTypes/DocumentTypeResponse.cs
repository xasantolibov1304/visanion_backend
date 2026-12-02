namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypes;

using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record DocumentTypeResponse(
    string Code,
    string Name,
    DocumentCategory Category,
    int SortOrder,
    bool AllowsMultipleFiles);
