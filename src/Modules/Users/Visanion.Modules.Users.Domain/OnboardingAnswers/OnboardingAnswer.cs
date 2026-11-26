namespace Visanion.Modules.Users.Domain.OnboardingAnswers;

public sealed class OnboardingAnswer
{
    public Guid Id { get; set; }
    public Guid OnboardingId { get; set; }
    public string QuestionKey { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;

    public static OnboardingAnswer Create(Guid onboardingId, string questionKey, string value) =>
        new()
        {
            Id = Guid.NewGuid(),
            OnboardingId = onboardingId,
            QuestionKey = questionKey,
            Value = value
        };

    public void Change(string value) => Value = value;
}
