namespace Visanion.Modules.Users.Infrastructure.Accounts;

using Microsoft.EntityFrameworkCore;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class AccountRepository(UsersDbContext dbContext) : IAccountRepository
{
    public async Task<Account?> GetAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Accounts.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);

    public void Insert(Account account) => dbContext.Accounts.Add(account);

    public void Remove(Account account) => dbContext.Accounts.Remove(account);
}
