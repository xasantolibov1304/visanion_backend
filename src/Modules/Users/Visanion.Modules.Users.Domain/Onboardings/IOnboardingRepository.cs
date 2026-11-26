namespace Visanion.Modules.Users.Domain.Onboardings;

public interface IOnboardingRepository
{
    Task<Onboarding?> GetAsync(Guid userId, Guid visaTypeId, CancellationToken cancellationToken = default);

    void Insert(Onboarding onboarding);
}
