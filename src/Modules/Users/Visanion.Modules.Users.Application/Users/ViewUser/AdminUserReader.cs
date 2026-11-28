namespace Visanion.Modules.Users.Application.Users.ViewUser;

using System.Data.Common;
using Dapper;
using Visanion.Modules.Users.Application.Users.GetMyProfile;

internal static class AdminUserReader
{
    private const string AccountSql =
        $"""
        SELECT
            a.id AS {nameof(AccountRow.Id)},
            a.email AS {nameof(AccountRow.Email)},
            a.email_confirmed AS {nameof(AccountRow.EmailConfirmed)},
            a.lockout_end AS {nameof(AccountRow.LockoutEnd)},
            a.access_failed_count AS {nameof(AccountRow.AccessFailedCount)},
            COALESCE(
                (SELECT array_agg(r.role ORDER BY r.role) FROM users.user_roles r WHERE r.user_id = a.id),
                ARRAY[]::text[]) AS {nameof(AccountRow.Roles)},
            (SELECT COUNT(*)::integer FROM users.sessions s
             WHERE s.user_id = a.id AND s.revoked_on_utc IS NULL AND s.expires_on_utc > @UtcNow) AS {nameof(AccountRow.ActiveSessionCount)},
            (SELECT MAX(s.refreshed_on_utc) FROM users.sessions s WHERE s.user_id = a.id) AS {nameof(AccountRow.LastSignInOnUtc)}
        FROM users.accounts a
        WHERE a.id = @UserId
        """;

    private const string ProfileSql =
        $"""
        SELECT
            u.first_name AS {nameof(AdminUserProfileResponse.FirstName)},
            u.last_name AS {nameof(AdminUserProfileResponse.LastName)},
            u.country_code AS {nameof(AdminUserProfileResponse.CountryCode)},
            u.preferred_locale AS {nameof(AdminUserProfileResponse.PreferredLocale)},
            u.time_zone AS {nameof(AdminUserProfileResponse.TimeZone)},
            u.created_on_utc AS {nameof(AdminUserProfileResponse.CreatedOnUtc)},
            u.updated_on_utc AS {nameof(AdminUserProfileResponse.UpdatedOnUtc)}
        FROM users.users u
        WHERE u.id = @UserId
        """;

    private const string ConsentsSql =
        $"""
        SELECT
            c.type AS {nameof(AdminConsentResponse.Type)},
            c.version AS {nameof(AdminConsentResponse.Version)},
            c.granted_on_utc AS {nameof(AdminConsentResponse.GrantedOnUtc)},
            c.withdrawn_on_utc AS {nameof(AdminConsentResponse.WithdrawnOnUtc)}
        FROM users.user_consents c
        WHERE c.user_id = @UserId
        ORDER BY c.granted_on_utc DESC
        """;

    public static async Task<AdminUserDetailsResponse?> ReadAsync(
        DbConnection connection,
        Guid userId,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var account = await connection.QuerySingleOrDefaultAsync<AccountRow>(
            new CommandDefinition(AccountSql, new { UserId = userId, UtcNow = utcNow }, cancellationToken: cancellationToken));

        if (account is null)
        {
            return null;
        }

        var parameters = new { UserId = userId };

        var profile = await connection.QuerySingleOrDefaultAsync<AdminUserProfileResponse>(
            new CommandDefinition(ProfileSql, parameters, cancellationToken: cancellationToken));

        var consents = await connection.QueryAsync<AdminConsentResponse>(
            new CommandDefinition(ConsentsSql, parameters, cancellationToken: cancellationToken));

        return account.ToResponse() with
        {
            Profile = profile,
            Consents = consents.AsList(),
            Onboarding = await OnboardingReader.ReadAsync(connection, userId, cancellationToken)
        };
    }

    private sealed class AccountRow
    {
        public Guid Id { get; init; }

        public string Email { get; init; } = string.Empty;

        public bool EmailConfirmed { get; init; }

        public DateTimeOffset? LockoutEnd { get; init; }

        public int AccessFailedCount { get; init; }

        public string[] Roles { get; init; } = [];

        public int ActiveSessionCount { get; init; }

        public DateTime? LastSignInOnUtc { get; init; }

        public AdminUserDetailsResponse ToResponse() =>
            new(
                Id,
                Email,
                EmailConfirmed,
                LockoutEnd?.UtcDateTime,
                AccessFailedCount,
                Roles,
                ActiveSessionCount,
                LastSignInOnUtc);
    }
}
