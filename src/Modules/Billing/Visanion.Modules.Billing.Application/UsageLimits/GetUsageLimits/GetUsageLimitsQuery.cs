namespace Visanion.Modules.Billing.Application.UsageLimits.GetUsageLimits;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetUsageLimitsQuery : IQuery<UsageLimitsResponse>;

internal sealed class GetUsageLimitsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetUsageLimitsQuery, UsageLimitsResponse>
{
    public async Task<Result<UsageLimitsResponse>> Handle(GetUsageLimitsQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        return await UsageLimitReader.ReadAsync(connection, cancellationToken);
    }
}
