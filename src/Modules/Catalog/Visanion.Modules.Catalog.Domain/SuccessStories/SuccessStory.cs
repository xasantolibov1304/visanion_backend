namespace Visanion.Modules.Catalog.Domain.SuccessStories;

using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.SuccessStoryTranslations;

public sealed class SuccessStory
{
    private const string ImageFolder = "success-stories";

    private readonly List<SuccessStoryTranslation> _texts = [];

    public Guid Id { get; set; }
    public Guid VisaTypeId { get; set; }
    public int SortOrder { get; set; }
    public bool HasApplicantConsent { get; set; }
    public bool IsPublished { get; set; }
    public string? ImageKey { get; set; }
    public IReadOnlyCollection<SuccessStoryTranslation> Texts => _texts;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static Result<SuccessStory> Create(
        Guid visaTypeId,
        int sortOrder,
        bool hasApplicantConsent,
        bool isPublished,
        DateTime utcNow)
    {
        var story = new SuccessStory
        {
            Id = Guid.NewGuid(),
            CreatedOnUtc = utcNow
        };

        var changed = story.Change(visaTypeId, sortOrder, hasApplicantConsent, isPublished, utcNow);

        return changed.IsSuccess ? story : Result.Failure<SuccessStory>(changed.Error);
    }

    public Result Change(Guid visaTypeId, int sortOrder, bool hasApplicantConsent, bool isPublished, DateTime utcNow)
    {
        if (isPublished && !hasApplicantConsent)
        {
            return Result.Failure(SuccessStoryErrors.ConsentMissing);
        }

        VisaTypeId = visaTypeId;
        SortOrder = sortOrder;
        HasApplicantConsent = hasApplicantConsent;
        IsPublished = isPublished;
        UpdatedOnUtc = utcNow;

        return Result.Success();
    }

    public void Rewrite(
        IReadOnlyDictionary<string, string> cities,
        IReadOnlyDictionary<string, string> titles,
        IReadOnlyDictionary<string, string> bodies)
    {
        _texts.RemoveAll(translation => !titles.ContainsKey(translation.Locale));

        foreach (var (locale, title) in titles)
        {
            var translation = _texts.Find(existing => existing.Locale == locale);
            if (translation is null)
            {
                _texts.Add(SuccessStoryTranslation.Create(Id, locale, cities[locale], title, bodies[locale]));
            }
            else
            {
                translation.Rewrite(cities[locale], title, bodies[locale]);
            }
        }
    }

    public string AttachImage(DateTime utcNow)
    {
        var imageKey = $"{ImageFolder}/{Id:N}/{Guid.NewGuid():N}";

        ImageKey = imageKey;
        UpdatedOnUtc = utcNow;

        return imageKey;
    }

    public void RemoveImage(DateTime utcNow)
    {
        ImageKey = null;
        UpdatedOnUtc = utcNow;
    }
}
