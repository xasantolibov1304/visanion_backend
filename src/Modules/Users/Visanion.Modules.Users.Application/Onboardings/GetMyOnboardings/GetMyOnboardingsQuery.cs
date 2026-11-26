namespace Visanion.Modules.Users.Application.Onboardings.GetMyOnboardings;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;

public sealed record GetMyOnboardingsQuery : IQuery<IReadOnlyList<MyOnboardingSummaryResponse>>;

internal sealed class GetMyOnboardingsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyOnboardingsQuery, IReadOnlyList<MyOnboardingSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            o.visa_type_id AS {nameof(MyOnboardingSummaryResponse.VisaTypeId)},
            COUNT(a.id)::int AS {nameof(MyOnboardingSummaryResponse.AnswerCount)},
            o.updated_on_utc AS {nameof(MyOnboardingSummaryResponse.UpdatedOnUtc)}
        FROM users.onboardings o
        LEFT JOIN users.onboarding_answers a ON a.onboarding_id = o.id
        WHERE o.user_id = @UserId
        GROUP BY o.id, o.visa_type_id, o.updated_on_utc
        ORDER BY o.updated_on_utc DESC
        """;

    public async Task<Result<IReadOnlyList<MyOnboardingSummaryResponse>>> Handle(
        GetMyOnboardingsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var onboardings = await connection.QueryAsync<MyOnboardingSummaryResponse>(
            new CommandDefinition(Sql, new { currentUser.UserId }, cancellationToken: cancellationToken));

        return onboardings.AsList();
    }
}
