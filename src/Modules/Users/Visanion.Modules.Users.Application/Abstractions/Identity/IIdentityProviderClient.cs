namespace Visanion.Modules.Users.Application.Abstractions.Identity;

using Visanion.Common.Domain;

public interface IIdentityProviderClient
{
    Task<Result<Guid>> CreateAccountAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<Result<IdentityTokens>> SignInAsync(string email, string password, CancellationToken cancellationToken = default);

    Task<Result<IdentityTokens>> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task<Result> SignOutAsync(string refreshToken, CancellationToken cancellationToken = default);

    Task<Result> SignOutEverywhereAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result> DeleteAccountAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result> SetRolesAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default);

    Task<Result> UpdateProfileAsync(Guid userId, IdentityProfile profile, CancellationToken cancellationToken = default);

    Task<Result> SendVerificationEmailAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<Result> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<Result> SendPasswordResetEmailAsync(string email, CancellationToken cancellationToken = default);

    Task<Result<IdentitySignInStatus>> GetSignInStatusAsync(Guid userId, CancellationToken cancellationToken = default);
}
