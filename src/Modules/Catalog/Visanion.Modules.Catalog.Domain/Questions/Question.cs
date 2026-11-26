namespace Visanion.Modules.Catalog.Domain.Questions;

using Visanion.Modules.Catalog.Domain.QuestionTranslations;

public sealed class Question
{
    private readonly List<QuestionTranslation> _texts = [];

    public Guid Id { get; set; }
    public Guid VisaTypeId { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public IReadOnlyCollection<QuestionTranslation> Texts => _texts;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static Question Create(Guid visaTypeId, int sortOrder, IReadOnlyDictionary<string, string> texts, DateTime utcNow)
    {
        var question = new Question
        {
            Id = Guid.NewGuid(),
            VisaTypeId = visaTypeId,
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
                _texts.Add(QuestionTranslation.Create(Id, locale, text));
            }
            else
            {
                translation.Reword(text);
            }
        }

        UpdatedOnUtc = utcNow;
    }

    public void MoveTo(int sortOrder, DateTime utcNow)
    {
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
