namespace Visanion.Modules.Users.Infrastructure.Onboardings;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Domain.Onboardings;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class OnboardingRepository(UsersDbContext dbContext) : IOnboardingRepository
{
    public async Task<Onboarding?> GetAsync(Guid userId, Guid visaTypeId, CancellationToken cancellationToken = default) =>
        await dbContext.Onboardings
            .Include(x => x.Answers)
            .SingleOrDefaultAsync(x => x.UserId == userId && x.VisaTypeId == visaTypeId, cancellationToken);

    public void Insert(Onboarding onboarding) => dbContext.Onboardings.Add(onboarding);
}
