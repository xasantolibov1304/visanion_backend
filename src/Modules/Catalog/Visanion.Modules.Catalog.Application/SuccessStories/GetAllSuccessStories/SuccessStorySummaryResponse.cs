namespace Visanion.Modules.Catalog.Application.SuccessStories.GetAllSuccessStories;

public sealed record SuccessStorySummaryResponse(
    Guid Id,
    string VisaTypeCode,
    string Title,
    int SortOrder,
    bool IsPublished,
    bool HasImage,
    DateTime UpdatedOnUtc);
