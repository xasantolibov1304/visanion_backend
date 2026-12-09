namespace Visanion.Modules.Catalog.Application.SuccessStories;

public interface ISuccessStoryInput
{
    Guid VisaTypeId { get; }

    int SortOrder { get; }

    bool HasApplicantConsent { get; }

    bool IsPublished { get; }

    IReadOnlyDictionary<string, string> Cities { get; }

    IReadOnlyDictionary<string, string> Titles { get; }

    IReadOnlyDictionary<string, string> Bodies { get; }
}
