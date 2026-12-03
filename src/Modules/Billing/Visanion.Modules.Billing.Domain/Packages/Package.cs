namespace Visanion.Modules.Billing.Domain.Packages;

using Visanion.Modules.Billing.Domain.PackageTranslations;

public sealed class Package
{
    private readonly List<PackageTranslation> _names = [];

    public Guid Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public PackageKind Kind { get; set; }
    public long PriceAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public int? InterviewCredits { get; set; }
    public int? DailyInterviewLimit { get; set; }
    public int FeedbackDiscussionsPerInterview { get; set; }
    public int FeedbackDiscussionMinutes { get; set; }
    public int ValidityDays { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public IReadOnlyCollection<PackageTranslation> Names => _names;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static Package Create(
        string code,
        PackageKind kind,
        long priceAmount,
        string currency,
        int? interviewCredits,
        int? dailyInterviewLimit,
        int feedbackDiscussionsPerInterview,
        int feedbackDiscussionMinutes,
        int validityDays,
        int sortOrder,
        IReadOnlyDictionary<string, string> names,
        DateTime utcNow)
    {
        var package = new Package
        {
            Id = Guid.NewGuid(),
            Code = code,
            Kind = kind,
            CreatedOnUtc = utcNow
        };

        package.Change(
            priceAmount,
            currency,
            interviewCredits,
            dailyInterviewLimit,
            feedbackDiscussionsPerInterview,
            feedbackDiscussionMinutes,
            validityDays,
            sortOrder,
            utcNow);
        package.Rename(names, utcNow);

        return package;
    }

    public void Change(
        long priceAmount,
        string currency,
        int? interviewCredits,
        int? dailyInterviewLimit,
        int feedbackDiscussionsPerInterview,
        int feedbackDiscussionMinutes,
        int validityDays,
        int sortOrder,
        DateTime utcNow)
    {
        PriceAmount = priceAmount;
        Currency = currency;
        InterviewCredits = Kind == PackageKind.Credits ? interviewCredits : null;
        DailyInterviewLimit = Kind == PackageKind.TimePass ? dailyInterviewLimit : null;
        FeedbackDiscussionsPerInterview = feedbackDiscussionsPerInterview;
        FeedbackDiscussionMinutes = feedbackDiscussionMinutes;
        ValidityDays = validityDays;
        SortOrder = sortOrder;
        UpdatedOnUtc = utcNow;
    }

    public void Rename(IReadOnlyDictionary<string, string> names, DateTime utcNow)
    {
        _names.RemoveAll(translation => !names.ContainsKey(translation.Locale));

        foreach (var (locale, name) in names)
        {
            var translation = _names.Find(existing => existing.Locale == locale);
            if (translation is null)
            {
                _names.Add(PackageTranslation.Create(Id, locale, name));
            }
            else
            {
                translation.Rename(name);
            }
        }

        UpdatedOnUtc = utcNow;
    }

    public void Activate(DateTime utcNow)
    {
        IsActive = true;
        UpdatedOnUtc = utcNow;
    }

    public void Deactivate(DateTime utcNow)
    {
        IsActive = false;
        UpdatedOnUtc = utcNow;
    }
}
