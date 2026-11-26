namespace Visanion.Modules.Users.Domain.UserOnboardings;

public interface IUserOnboardingRepository
{
    Task<UserOnboarding?> GetAsync(Guid userId, CancellationToken cancellationToken = default);

    void Insert(UserOnboarding onboarding);
}
