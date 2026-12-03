namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Net;
using Microsoft.Extensions.Logging;
using Visanion.Common.Application.Clock;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Sessions;
using Visanion.Modules.Users.Domain.Accounts;

internal sealed partial class KeycloakSessions(
    KeycloakTokenEndpoint tokenEndpoint,
    IDateTimeProvider dateTimeProvider,
    ILogger<KeycloakSessions> logger)
{
    private const string InvalidGrant = "invalid_grant";
    private const string DisabledAccountMarker = "disabled";
    private const string PendingRequiredActionMarker = "not fully set up";

    public async Task<Result<IdentityTokens>> SignInAsync(string email, string password, CancellationToken cancellationToken)
    {
        using var response = await tokenEndpoint.PasswordAsync(email, password, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await TokensAsync(response, cancellationToken);
        }

        var error = await ErrorAsync(response, cancellationToken);
        if (!IsInvalidGrant(response, error))
        {
            LogUnexpectedStatus(logger, (int)response.StatusCode);
            return Result.Failure<IdentityTokens>(AccountErrors.IdentityUnavailable);
        }

        return Result.Failure<IdentityTokens>(SignInError(error.Description));
    }

    public async Task<Result<IdentityTokens>> RefreshAsync(string refreshToken, CancellationToken cancellationToken)
    {
        using var response = await tokenEndpoint.RefreshAsync(refreshToken, cancellationToken);
        if (response.IsSuccessStatusCode)
        {
            return await TokensAsync(response, cancellationToken);
        }

        if (IsInvalidGrant(response, await ErrorAsync(response, cancellationToken)))
        {
            return Result.Failure<IdentityTokens>(SessionErrors.Invalid);
        }

        LogUnexpectedStatus(logger, (int)response.StatusCode);
        return Result.Failure<IdentityTokens>(AccountErrors.IdentityUnavailable);
    }

    public async Task<Result> SignOutAsync(string refreshToken, CancellationToken cancellationToken)
    {
        using var response = await tokenEndpoint.LogoutAsync(refreshToken, cancellationToken);
        if (response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.BadRequest)
        {
            return Result.Success();
        }

        LogUnexpectedStatus(logger, (int)response.StatusCode);
        return Result.Failure(AccountErrors.IdentityUnavailable);
    }

    private static Error SignInError(string? description)
    {
        if (Mentions(description, PendingRequiredActionMarker))
        {
            return AccountErrors.EmailNotVerified;
        }

        return Mentions(description, DisabledAccountMarker) ? AccountErrors.LockedOut : AccountErrors.InvalidCredentials;
    }

    private static bool Mentions(string? description, string marker) =>
        description?.Contains(marker, StringComparison.OrdinalIgnoreCase) == true;

    private static bool IsInvalidGrant(HttpResponseMessage response, KeycloakErrorResponse error) =>
        response.StatusCode is HttpStatusCode.BadRequest or HttpStatusCode.Unauthorized
        && error.Error == InvalidGrant;

    private static async Task<KeycloakErrorResponse> ErrorAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        try
        {
            return await KeycloakHttp.ReadAsync<KeycloakErrorResponse>(response, cancellationToken);
        }
        catch (System.Text.Json.JsonException)
        {
            return new KeycloakErrorResponse(null, null);
        }
    }

    private async Task<Result<IdentityTokens>> TokensAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var token = await KeycloakHttp.ReadAsync<KeycloakTokenResponse>(response, cancellationToken);

        return KeycloakAccessToken.ToIdentityTokens(token, dateTimeProvider.UtcNow);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Keycloak token endpoint answered {StatusCode}")]
    private static partial void LogUnexpectedStatus(ILogger logger, int statusCode);
}
