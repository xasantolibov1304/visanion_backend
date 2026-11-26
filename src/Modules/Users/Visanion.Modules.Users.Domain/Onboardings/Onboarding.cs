namespace Visanion.Modules.Users.Domain.Onboardings;

using Visanion.Modules.Users.Domain.OnboardingAnswers;

public sealed class Onboarding
{
    private readonly List<OnboardingAnswer> _answers = [];

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Guid VisaTypeId { get; set; }
    public IReadOnlyCollection<OnboardingAnswer> Answers => _answers;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static Onboarding Start(Guid userId, Guid visaTypeId, DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            VisaTypeId = visaTypeId,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public void ReplaceAnswers(IReadOnlyDictionary<string, string> answers, DateTime utcNow)
    {
        _answers.RemoveAll(answer => !answers.ContainsKey(answer.QuestionKey));

        foreach (var (questionKey, value) in answers)
        {
            var answer = _answers.Find(existing => existing.QuestionKey == questionKey);
            if (answer is null)
            {
                _answers.Add(OnboardingAnswer.Create(Id, questionKey, value));
            }
            else
            {
                answer.Change(value);
            }
        }

        UpdatedOnUtc = utcNow;
    }
}
