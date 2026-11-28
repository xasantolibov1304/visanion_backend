namespace Visanion.Modules.Users.Application.Abstractions.Identity;

using Visanion.Common.Domain;

public interface IIdentityProvider
{
    Task<Result<Guid>> RegisterAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<Result<Guid>> VerifyPasswordAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<bool> AccountExistsAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<bool> RemoveAccountAsync(Guid userId, CancellationToken cancellationToken = default);
}
