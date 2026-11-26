namespace Visanion.Modules.Users.Application.Users.GetMyProfile;

using System.Data.Common;
using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Domain.Users;

public sealed record GetMyProfileQuery : IQuery<MyProfileResponse>;

internal sealed class GetMyProfileQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyProfileQuery, MyProfileResponse>
{
    private const string ProfileSql =
        $"""
        SELECT
            u.id AS {nameof(MyProfileResponse.Id)},
            u.first_name AS {nameof(MyProfileResponse.FirstName)},
            u.last_name AS {nameof(MyProfileResponse.LastName)},
            u.country_code AS {nameof(MyProfileResponse.CountryCode)},
            u.preferred_locale AS {nameof(MyProfileResponse.PreferredLocale)},
            u.time_zone AS {nameof(MyProfileResponse.TimeZone)},
            u.created_on_utc AS {nameof(MyProfileResponse.CreatedOnUtc)},
            u.updated_on_utc AS {nameof(MyProfileResponse.UpdatedOnUtc)}
        FROM users.users u
        WHERE u.id = @UserId
        """;

    private const string ConsentsSql =
        $"""
        SELECT
            c.type AS {nameof(ActiveConsentResponse.Type)},
            c.version AS {nameof(ActiveConsentResponse.Version)},
            c.granted_on_utc AS {nameof(ActiveConsentResponse.GrantedOnUtc)}
        FROM users.user_consents c
        WHERE c.user_id = @UserId
          AND c.withdrawn_on_utc IS NULL
        ORDER BY c.granted_on_utc
        """;

    public async Task<Result<MyProfileResponse>> Handle(GetMyProfileQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var parameters = new { currentUser.UserId };

        var profile = await connection.QuerySingleOrDefaultAsync<MyProfileResponse>(
            new CommandDefinition(ProfileSql, parameters, cancellationToken: cancellationToken));

        if (profile is null)
        {
            return Result.Failure<MyProfileResponse>(UserErrors.NotFound);
        }

        return profile with
        {
            Consents = await ReadConsentsAsync(connection, parameters, cancellationToken),
            Onboarding = await OnboardingReader.ReadAsync(connection, currentUser.UserId, cancellationToken)
        };
    }

    private static async Task<IReadOnlyList<ActiveConsentResponse>> ReadConsentsAsync(
        DbConnection connection,
        object parameters,
        CancellationToken cancellationToken) =>
        (await connection.QueryAsync<ActiveConsentResponse>(
            new CommandDefinition(ConsentsSql, parameters, cancellationToken: cancellationToken))).AsList();
}
