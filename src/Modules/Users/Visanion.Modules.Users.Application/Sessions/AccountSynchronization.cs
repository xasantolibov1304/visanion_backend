namespace Visanion.Modules.Users.Application.Sessions;

using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Users;
using Visanion.Modules.Users.Domain.Accounts;
using Visanion.Modules.Users.Domain.Users;

internal static class AccountSynchronization
{
    internal static async Task ApplyAsync(
        IAccountRepository accounts,
        IUserRepository users,
        IdentityTokens tokens,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var account = await accounts.GetAsync(tokens.UserId, cancellationToken);
        if (account is null)
        {
            accounts.Insert(Account.Create(tokens.UserId, tokens.Email, tokens.EmailVerified, utcNow));
        }
        else
        {
            account.Synchronize(tokens.Email, tokens.EmailVerified, utcNow);
        }

        var profile = await users.GetAsync(tokens.UserId, cancellationToken);

        profile?.SetRoles(ApplicationRoles.Stored(tokens.Roles));
    }
}
