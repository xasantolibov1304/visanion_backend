namespace Visanion.Modules.Users.Infrastructure.Identity;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Accounts;
using Visanion.Modules.Users.Infrastructure.Database;

internal sealed class IdentityProvider(
    UserManager<Account> userManager,
    UsersDbContext dbContext,
    IPasswordHasher<Account> passwordHasher) : IIdentityProvider
{
    private static readonly Account TimingPlaceholder = new();

    private static readonly string[] DuplicateCodes =
    [
        nameof(IdentityErrorDescriber.DuplicateEmail),
        nameof(IdentityErrorDescriber.DuplicateUserName)
    ];

    public async Task<Result<Guid>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var account = new Account { Id = Guid.NewGuid(), UserName = email, Email = email };

        var created = await userManager.CreateAsync(account, password);
        if (created.Succeeded)
        {
            return account.Id;
        }

        return created.Errors.Any(error => DuplicateCodes.Contains(error.Code))
            ? Result.Failure<Guid>(AccountErrors.EmailTaken)
            : Result.Failure<Guid>(AccountErrors.RegistrationFailed);
    }

    public async Task<bool> AccountExistsAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await userManager.Users.AnyAsync(account => account.Id == userId, cancellationToken);

    public async Task<bool> RemoveAccountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var account = await dbContext.Set<Account>().SingleOrDefaultAsync(x => x.Id == userId, cancellationToken);
        if (account is null)
        {
            return false;
        }

        dbContext.Set<Account>().Remove(account);

        return true;
    }

    public async Task<Result<Guid>> VerifyPasswordAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        var account = await userManager.FindByEmailAsync(email);
        if (account is null)
        {
            passwordHasher.HashPassword(TimingPlaceholder, password);
            return Result.Failure<Guid>(AccountErrors.InvalidCredentials);
        }

        if (await userManager.IsLockedOutAsync(account))
        {
            return Result.Failure<Guid>(AccountErrors.LockedOut);
        }

        if (!await userManager.CheckPasswordAsync(account, password))
        {
            await userManager.AccessFailedAsync(account);

            return await userManager.IsLockedOutAsync(account)
                ? Result.Failure<Guid>(AccountErrors.LockedOut)
                : Result.Failure<Guid>(AccountErrors.InvalidCredentials);
        }

        await userManager.ResetAccessFailedCountAsync(account);

        return account.Id;
    }
}
