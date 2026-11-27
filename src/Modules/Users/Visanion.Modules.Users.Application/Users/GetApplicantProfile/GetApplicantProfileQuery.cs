namespace Visanion.Modules.Users.Application.Users.GetApplicantProfile;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Users.GetMyProfile;
using Visanion.Modules.Users.Domain.UserConsents;
using Visanion.Modules.Users.Domain.Users;

public sealed record GetApplicantProfileQuery(Guid UserId) : IQuery<ApplicantProfileResponse>;

internal sealed class GetApplicantProfileQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetApplicantProfileQuery, ApplicantProfileResponse>
{
    private const string Sql =
        $"""
        SELECT
            u.country_code AS {nameof(ProfileRow.CountryCode)},
            EXISTS (
                SELECT 1
                FROM users.user_consents c
                WHERE c.user_id = u.id
                  AND c.type = @AiProcessing
                  AND c.withdrawn_on_utc IS NULL) AS {nameof(ProfileRow.HasAiProcessingConsent)}
        FROM users.users u
        WHERE u.id = @UserId
        """;

    public async Task<Result<ApplicantProfileResponse>> Handle(
        GetApplicantProfileQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var profile = await connection.QuerySingleOrDefaultAsync<ProfileRow>(
            new CommandDefinition(
                Sql,
                new { request.UserId, AiProcessing = (int)ConsentType.AiProcessing },
                cancellationToken: cancellationToken));

        if (profile is null)
        {
            return Result.Failure<ApplicantProfileResponse>(UserErrors.NotFound);
        }

        var onboarding = await OnboardingReader.ReadAsync(connection, request.UserId, cancellationToken);

        return new ApplicantProfileResponse(profile.CountryCode, profile.HasAiProcessingConsent, onboarding);
    }

    private sealed class ProfileRow
    {
        public string CountryCode { get; init; } = string.Empty;
        public bool HasAiProcessingConsent { get; init; }
    }
}
