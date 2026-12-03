namespace Visanion.Modules.Billing.Application.BillingAccounts.GetSubscriberIds;

using Dapper;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Domain.Packages;

public sealed record GetSubscriberIdsQuery : IQuery<IReadOnlyCollection<Guid>>;

internal sealed class GetSubscriberIdsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider) : IQueryHandler<GetSubscriberIdsQuery, IReadOnlyCollection<Guid>>
{
    private const string Sql =
        """
        SELECT DISTINCT e.user_id
        FROM billing.entitlements e
        WHERE e.expires_on_utc > @Now
          AND (e.kind = @TimePass OR e.credits_used < e.credits_total)
        """;

    public async Task<Result<IReadOnlyCollection<Guid>>> Handle(GetSubscriberIdsQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var userIds = await connection.QueryAsync<Guid>(
            new CommandDefinition(
                Sql,
                new { Now = dateTimeProvider.UtcNow, TimePass = (int)PackageKind.TimePass },
                cancellationToken: cancellationToken));

        return userIds.AsList();
    }
}
