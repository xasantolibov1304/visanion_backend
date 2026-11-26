namespace Visanion.Modules.Catalog.Domain.OnboardingQuestions;

using Visanion.Modules.Catalog.Domain.OnboardingQuestionTranslations;

public sealed class OnboardingQuestion
{
    private readonly List<OnboardingQuestionTranslation> _texts = [];

    public Guid Id { get; set; }
    public Guid VisaTypeId { get; set; }
    public string Key { get; set; } = string.Empty;
    public OnboardingAnswerType AnswerType { get; set; }
    public bool IsRequired { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public IReadOnlyCollection<OnboardingQuestionTranslation> Texts => _texts;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static OnboardingQuestion Create(
        Guid visaTypeId,
        string key,
        OnboardingAnswerType answerType,
        bool isRequired,
        int sortOrder,
        IReadOnlyDictionary<string, string> texts,
        DateTime utcNow)
    {
        var question = new OnboardingQuestion
        {
            Id = Guid.NewGuid(),
            VisaTypeId = visaTypeId,
            Key = key,
            AnswerType = answerType,
            IsRequired = isRequired,
            SortOrder = sortOrder,
            IsActive = true,
            CreatedOnUtc = utcNow
        };

        question.Reword(texts, utcNow);

        return question;
    }

    public void Reword(IReadOnlyDictionary<string, string> texts, DateTime utcNow)
    {
        _texts.RemoveAll(translation => !texts.ContainsKey(translation.Locale));

        foreach (var (locale, text) in texts)
        {
            var translation = _texts.Find(existing => existing.Locale == locale);
            if (translation is null)
            {
                _texts.Add(OnboardingQuestionTranslation.Create(Id, locale, text));
            }
            else
            {
                translation.Reword(text);
            }
        }

        UpdatedOnUtc = utcNow;
    }

    public void ChangeRules(bool isRequired, int sortOrder, DateTime utcNow)
    {
        IsRequired = isRequired;
        SortOrder = sortOrder;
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
