namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetAllDocumentTypes;

using Visanion.Modules.Catalog.Domain.DocumentTypes;

public sealed record DocumentTypeSummaryResponse(
    Guid Id,
    string Code,
    string Name,
    DocumentCategory Category,
    int SortOrder,
    bool AllowsMultipleFiles,
    DateTime UpdatedOnUtc);
