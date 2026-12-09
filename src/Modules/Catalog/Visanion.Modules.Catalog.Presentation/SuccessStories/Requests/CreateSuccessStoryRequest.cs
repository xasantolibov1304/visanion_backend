namespace Visanion.Modules.Catalog.Presentation.SuccessStories.Requests;

internal sealed record CreateSuccessStoryRequest
{
    public Guid VisaTypeId { get; init; }
    public int SortOrder { get; init; }
    public bool HasApplicantConsent { get; init; }
    public bool IsPublished { get; init; }
    public IReadOnlyDictionary<string, string> Cities { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> Titles { get; init; } = new Dictionary<string, string>();
    public IReadOnlyDictionary<string, string> Bodies { get; init; } = new Dictionary<string, string>();
}
