namespace Visanion.Modules.Catalog.Application.SuccessStories.GetSuccessStory;

public sealed record SuccessStoryDetailsResponse(
    Guid Id,
    Guid VisaTypeId,
    int SortOrder,
    bool HasApplicantConsent,
    bool IsPublished,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc)
{
    public IReadOnlyDictionary<string, string> Cities { get; init; } = new Dictionary<string, string>();

    public IReadOnlyDictionary<string, string> Titles { get; init; } = new Dictionary<string, string>();

    public IReadOnlyDictionary<string, string> Bodies { get; init; } = new Dictionary<string, string>();

    public Uri? ImageUrl { get; init; }
}
