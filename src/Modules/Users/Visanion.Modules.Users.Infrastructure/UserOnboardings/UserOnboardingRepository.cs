namespace Visanion.Modules.Users.Infrastructure.UserOnboardings;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class UserOnboardingRepository(UsersDbContext dbContext) : IUserOnboardingRepository
{
    public async Task<UserOnboarding?> GetAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await dbContext.Onboardings.SingleOrDefaultAsync(x => x.UserId == userId, cancellationToken);

    public void Insert(UserOnboarding onboarding) => dbContext.Onboardings.Add(onboarding);
}
