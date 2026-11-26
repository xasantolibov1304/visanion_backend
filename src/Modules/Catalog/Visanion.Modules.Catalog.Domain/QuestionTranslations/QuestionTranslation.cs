namespace Visanion.Modules.Catalog.Domain.QuestionTranslations;

public sealed class QuestionTranslation
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;

    public static QuestionTranslation Create(Guid questionId, string locale, string text) =>
        new()
        {
            Id = Guid.NewGuid(),
            QuestionId = questionId,
            Locale = locale,
            Text = text
        };

    public void Reword(string text) => Text = text;
}
