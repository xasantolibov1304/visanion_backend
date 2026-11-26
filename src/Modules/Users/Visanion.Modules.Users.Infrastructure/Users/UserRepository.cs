namespace Visanion.Modules.Users.Infrastructure.Users;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Domain.Users;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class UserRepository(UsersDbContext dbContext) : IUserRepository
{
    public async Task<User?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Users
            .Include(x => x.Consents)
            .SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Users.AnyAsync(x => x.Id == id, cancellationToken);

    public void Insert(User user) => dbContext.Users.Add(user);
}
