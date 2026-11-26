namespace Visanion.Modules.Catalog.Domain.OnboardingQuestionTranslations;

public sealed class OnboardingQuestionTranslation
{
    public Guid Id { get; set; }
    public Guid OnboardingQuestionId { get; set; }
    public string Locale { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;

    public static OnboardingQuestionTranslation Create(Guid onboardingQuestionId, string locale, string text) =>
        new()
        {
            Id = Guid.NewGuid(),
            OnboardingQuestionId = onboardingQuestionId,
            Locale = locale,
            Text = text
        };

    public void Reword(string text) => Text = text;
}
