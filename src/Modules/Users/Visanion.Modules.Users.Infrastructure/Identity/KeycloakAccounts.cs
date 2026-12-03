namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Net;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;

internal sealed partial class KeycloakAccounts(
    KeycloakAdminApi adminApi,
    IOptions<KeycloakOptions> options,
    ILogger<KeycloakAccounts> logger)
{
    private const string UsersPath = "users";
    private const string PasswordCredential = "password";
    private const string UpdatePasswordAction = "UPDATE_PASSWORD";
    private const string AttributesField = "attributes";
    private const string FirstNameField = "firstName";
    private const string LastNameField = "lastName";
    private const string CountryAttribute = "country";
    private const string LocaleAttribute = "locale";
    private const string TimeZoneAttribute = "zoneinfo";

    private static readonly string[] ManagedRealmRoles = [.. Roles.All.Where(role => role != Roles.User)];

    public async Task<Result<Guid>> CreateAsync(string email, string password, CancellationToken cancellationToken)
    {
        var body = new JsonObject
        {
            ["username"] = email,
            ["email"] = email,
            ["enabled"] = true,
            ["emailVerified"] = false,
            ["credentials"] = new JsonArray(new JsonObject
            {
                ["type"] = PasswordCredential,
                ["value"] = password,
                ["temporary"] = false
            })
        };

        using var response = await adminApi.SendAsync(HttpMethod.Post, UsersPath, cancellationToken, KeycloakHttp.Json(body));

        return response.StatusCode switch
        {
            HttpStatusCode.Created when CreatedId(response) is { } id => id,
            HttpStatusCode.Conflict => Result.Failure<Guid>(AccountErrors.EmailTaken),
            HttpStatusCode.BadRequest => Result.Failure<Guid>(AccountErrors.RegistrationFailed),
            _ => Unexpected<Guid>(response)
        };
    }

    public async Task<Result> DeleteAsync(Guid userId, CancellationToken cancellationToken)
    {
        using var response = await adminApi.SendAsync(HttpMethod.Delete, UserPath(userId), cancellationToken);

        return response.IsSuccessStatusCode || KeycloakHttp.IsNotFound(response) ? Result.Success() : Unexpected(response);
    }

    public async Task<Result> SignOutEverywhereAsync(Guid userId, CancellationToken cancellationToken)
    {
        using var response = await adminApi.SendAsync(HttpMethod.Post, $"{UserPath(userId)}/logout", cancellationToken);

        return response.IsSuccessStatusCode || KeycloakHttp.IsNotFound(response) ? Result.Success() : Unexpected(response);
    }

    public async Task<Result> SetRolesAsync(Guid userId, IReadOnlyCollection<string> roles, CancellationToken cancellationToken)
    {
        foreach (var role in ManagedRealmRoles)
        {
            var applied = await ApplyRealmRoleAsync(userId, role, roles.Contains(role), cancellationToken);
            if (applied.IsFailure)
            {
                return applied;
            }
        }

        return Result.Success();
    }

    public async Task<Result> UpdateProfileAsync(Guid userId, IdentityProfile profile, CancellationToken cancellationToken)
    {
        JsonObject user;
        using (var current = await adminApi.SendAsync(HttpMethod.Get, UserPath(userId), cancellationToken))
        {
            if (!current.IsSuccessStatusCode)
            {
                return KeycloakHttp.IsNotFound(current) ? Result.Failure(AccountErrors.NotFound) : Unexpected(current);
            }

            user = (await KeycloakHttp.ReadJsonAsync(current, cancellationToken))!.AsObject();
        }

        user[FirstNameField] = profile.FirstName;
        user[LastNameField] = profile.LastName;

        var attributes = user[AttributesField] as JsonObject ?? [];
        attributes[CountryAttribute] = new JsonArray(profile.CountryCode);
        attributes[LocaleAttribute] = new JsonArray(profile.Locale);
        attributes[TimeZoneAttribute] = new JsonArray(profile.TimeZone);
        user[AttributesField] = attributes;

        using var response = await adminApi.SendAsync(HttpMethod.Put, UserPath(userId), cancellationToken, KeycloakHttp.Json(user));

        return response.IsSuccessStatusCode ? Result.Success() : Unexpected(response);
    }

    public async Task<Result> SendVerificationEmailAsync(Guid userId, CancellationToken cancellationToken)
    {
        using var response = await adminApi.SendAsync(
            HttpMethod.Put,
            $"{UserPath(userId)}/send-verify-email{EmailLinkQuery()}",
            cancellationToken);

        return EmailSent(response);
    }

    public async Task<Result> ResendVerificationEmailAsync(string email, CancellationToken cancellationToken)
    {
        var found = await FindByEmailAsync(email, cancellationToken);
        if (found.IsFailure)
        {
            return found;
        }

        if (found.Data is not { EmailVerified: false } user)
        {
            return Result.Success();
        }

        return await SendVerificationEmailAsync(user.Id, cancellationToken);
    }

    public async Task<Result> SendPasswordResetEmailAsync(string email, CancellationToken cancellationToken)
    {
        var found = await FindByEmailAsync(email, cancellationToken);
        if (found.IsFailure)
        {
            return found;
        }

        if (found.Data is not { } user)
        {
            return Result.Success();
        }

        var lifespanSeconds = (int)TimeSpan.FromMinutes(options.Value.PasswordResetLinkMinutes).TotalSeconds;

        using var response = await adminApi.SendAsync(
            HttpMethod.Put,
            $"{UserPath(user.Id)}/execute-actions-email{EmailLinkQuery()}&lifespan={lifespanSeconds}",
            cancellationToken,
            KeycloakHttp.Json(new JsonArray(UpdatePasswordAction)));

        return EmailSent(response);
    }

    public async Task<Result<IdentitySignInStatus>> GetSignInStatusAsync(Guid userId, CancellationToken cancellationToken)
    {
        using var bruteForce = await adminApi.SendAsync(
            HttpMethod.Get,
            $"attack-detection/brute-force/{UserPath(userId)}",
            cancellationToken);

        using var sessions = await adminApi.SendAsync(HttpMethod.Get, $"{UserPath(userId)}/sessions", cancellationToken);

        if (KeycloakHttp.IsNotFound(sessions))
        {
            return Result.Failure<IdentitySignInStatus>(AccountErrors.NotFound);
        }

        if (!bruteForce.IsSuccessStatusCode || !sessions.IsSuccessStatusCode)
        {
            return Unexpected<IdentitySignInStatus>(bruteForce.IsSuccessStatusCode ? sessions : bruteForce);
        }

        var attempts = await KeycloakHttp.ReadJsonAsync(bruteForce, cancellationToken);
        var active = (await KeycloakHttp.ReadJsonAsync(sessions, cancellationToken))?.AsArray() ?? [];

        long? lastStart = active.Select(session => session?["start"]?.GetValue<long>()).Max();

        return new IdentitySignInStatus(
            attempts?["disabled"]?.GetValue<bool>() ?? false,
            attempts?["numFailures"]?.GetValue<int>() ?? 0,
            active.Count,
            lastStart is { } milliseconds ? DateTimeOffset.FromUnixTimeMilliseconds(milliseconds).UtcDateTime : null);
    }

    private static string UserPath(Guid userId) => $"{UsersPath}/{userId}";

    private async Task<Result<KeycloakUserMatch?>> FindByEmailAsync(string email, CancellationToken cancellationToken)
    {
        using var response = await adminApi.SendAsync(
            HttpMethod.Get,
            $"{UsersPath}?email={Uri.EscapeDataString(email)}&exact=true&briefRepresentation=true",
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            return Unexpected<KeycloakUserMatch?>(response);
        }

        var users = (await KeycloakHttp.ReadJsonAsync(response, cancellationToken))?.AsArray() ?? [];
        if (users.Count == 0)
        {
            return Result.Success<KeycloakUserMatch?>(null);
        }

        var user = users[0]!;

        return Result.Success<KeycloakUserMatch?>(new KeycloakUserMatch(
            Guid.Parse(user["id"]!.GetValue<string>()),
            user["emailVerified"]?.GetValue<bool>() ?? false));
    }

    private static Guid? CreatedId(HttpResponseMessage response) =>
        Guid.TryParse(response.Headers.Location?.Segments[^1], out var id) ? id : null;

    private async Task<Result> ApplyRealmRoleAsync(Guid userId, string role, bool granted, CancellationToken cancellationToken)
    {
        JsonNode? representation;
        using (var roleResponse = await adminApi.SendAsync(HttpMethod.Get, $"roles/{Uri.EscapeDataString(role)}", cancellationToken))
        {
            if (!roleResponse.IsSuccessStatusCode)
            {
                return Unexpected(roleResponse);
            }

            representation = await KeycloakHttp.ReadJsonAsync(roleResponse, cancellationToken);
        }

        using var response = await adminApi.SendAsync(
            granted ? HttpMethod.Post : HttpMethod.Delete,
            $"{UserPath(userId)}/role-mappings/realm",
            cancellationToken,
            KeycloakHttp.Json(new JsonArray(representation)));

        if (KeycloakHttp.IsNotFound(response))
        {
            return Result.Failure(AccountErrors.NotFound);
        }

        return response.IsSuccessStatusCode ? Result.Success() : Unexpected(response);
    }

    private string EmailLinkQuery()
    {
        var query = $"?client_id={Uri.EscapeDataString(options.Value.ClientId)}";

        return string.IsNullOrWhiteSpace(options.Value.EmailRedirectUrl)
            ? query
            : $"{query}&redirect_uri={Uri.EscapeDataString(options.Value.EmailRedirectUrl)}";
    }

    private Result EmailSent(HttpResponseMessage response)
    {
        if (KeycloakHttp.IsNotFound(response))
        {
            return Result.Failure(AccountErrors.NotFound);
        }

        return response.IsSuccessStatusCode ? Result.Success() : Unexpected(response);
    }

    private Result Unexpected(HttpResponseMessage response)
    {
        LogUnexpectedStatus(logger, (int)response.StatusCode);
        return Result.Failure(AccountErrors.IdentityUnavailable);
    }

    private Result<T> Unexpected<T>(HttpResponseMessage response)
    {
        LogUnexpectedStatus(logger, (int)response.StatusCode);
        return Result.Failure<T>(AccountErrors.IdentityUnavailable);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Keycloak admin API answered {StatusCode}")]
    private static partial void LogUnexpectedStatus(ILogger logger, int statusCode);
}
