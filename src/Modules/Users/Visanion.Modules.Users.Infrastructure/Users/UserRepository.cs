namespace Visanion.Modules.Users.Infrastructure.Users;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class UserRepository(UsersDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Profiles
            .Include(x => x.Consents)
            .Include(x => x.Roles)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Profiles.AnyAsync(x => x.Id == id, cancellationToken);

    public void Insert(User user) => dbContext.Profiles.Add(user);
}
