namespace Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public interface IOnboardingQuestionRepository
{
    Task<OnboardingQuestion?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> IsKeyTakenAsync(Guid visaTypeId, string key, CancellationToken cancellationToken = default);

    void Insert(OnboardingQuestion question);
}
