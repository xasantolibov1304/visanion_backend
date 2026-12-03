namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Text.Json;
using Microsoft.Extensions.Logging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;

internal sealed partial class KeycloakIdentityProviderClient(
    KeycloakSessions sessions,
    KeycloakAccounts accounts,
    ILogger<KeycloakIdentityProviderClient> logger) : IIdentityProviderClient
{
    public Task<Result<Guid>> CreateAccountAsync(string email, string password, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.CreateAsync(email, password, cancellationToken), cancellationToken);

    public Task<Result<IdentityTokens>> SignInAsync(string email, string password, CancellationToken cancellationToken = default) =>
        GuardAsync(() => sessions.SignInAsync(email, password, cancellationToken), cancellationToken);

    public Task<Result<IdentityTokens>> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default) =>
        GuardAsync(() => sessions.RefreshAsync(refreshToken, cancellationToken), cancellationToken);

    public Task<Result> SignOutAsync(string refreshToken, CancellationToken cancellationToken = default) =>
        GuardAsync(() => sessions.SignOutAsync(refreshToken, cancellationToken), cancellationToken);

    public Task<Result> SignOutEverywhereAsync(Guid userId, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.SignOutEverywhereAsync(userId, cancellationToken), cancellationToken);

    public Task<Result> DeleteAccountAsync(Guid userId, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.DeleteAsync(userId, cancellationToken), cancellationToken);

    public Task<Result> SetRolesAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.SetRolesAsync(userId, roles, cancellationToken), cancellationToken);

    public Task<Result> UpdateProfileAsync(Guid userId, IdentityProfile profile, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.UpdateProfileAsync(userId, profile, cancellationToken), cancellationToken);

    public Task<Result> SendVerificationEmailAsync(Guid userId, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.SendVerificationEmailAsync(userId, cancellationToken), cancellationToken);

    public Task<Result> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.ResendVerificationEmailAsync(email, cancellationToken), cancellationToken);

    public Task<Result> SendPasswordResetEmailAsync(string email, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.SendPasswordResetEmailAsync(email, cancellationToken), cancellationToken);

    public Task<Result<IdentitySignInStatus>> GetSignInStatusAsync(Guid userId, CancellationToken cancellationToken = default) =>
        GuardAsync(() => accounts.GetSignInStatusAsync(userId, cancellationToken), cancellationToken);

    private async Task<Result> GuardAsync(Func<Task<Result>> call, CancellationToken cancellationToken)
    {
        var failure = await CatchAsync(call, cancellationToken);

        return failure ?? Result.Failure(AccountErrors.IdentityUnavailable);
    }

    private async Task<Result<T>> GuardAsync<T>(Func<Task<Result<T>>> call, CancellationToken cancellationToken)
    {
        var result = await CatchAsync(async () => (Result)await call(), cancellationToken);

        return result as Result<T> ?? Result.Failure<T>(AccountErrors.IdentityUnavailable);
    }

    private async Task<Result?> CatchAsync(Func<Task<Result>> call, CancellationToken cancellationToken)
    {
        try
        {
            return await call();
        }
        catch (Exception exception) when (exception is HttpRequestException or JsonException or FormatException
                                              || (exception is TaskCanceledException && !cancellationToken.IsCancellationRequested))
        {
            LogUnreachable(logger, exception.GetType().Name);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Keycloak could not be reached: {Reason}")]
    private static partial void LogUnreachable(ILogger logger, string reason);
}
