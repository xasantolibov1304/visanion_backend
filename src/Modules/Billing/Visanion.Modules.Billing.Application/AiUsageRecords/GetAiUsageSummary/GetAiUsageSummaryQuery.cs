namespace Visanion.Modules.Billing.Application.AiUsageRecords.GetAiUsageSummary;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAiUsageSummaryQuery(DateOnly From, DateOnly To) : IQuery<IReadOnlyList<AiUsageSummaryResponse>>;

internal sealed class GetAiUsageSummaryQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAiUsageSummaryQuery, IReadOnlyList<AiUsageSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            (u.occurred_on_utc AT TIME ZONE 'UTC')::date AS {nameof(AiUsageSummaryResponse.Day)},
            u.purpose AS {nameof(AiUsageSummaryResponse.Purpose)},
            u.model_id AS {nameof(AiUsageSummaryResponse.ModelId)},
            COUNT(*)::integer AS {nameof(AiUsageSummaryResponse.Calls)},
            SUM(u.input_tokens)::bigint AS {nameof(AiUsageSummaryResponse.InputTokens)},
            SUM(u.output_tokens)::bigint AS {nameof(AiUsageSummaryResponse.OutputTokens)},
            SUM(u.cache_read_tokens)::bigint AS {nameof(AiUsageSummaryResponse.CacheReadTokens)},
            SUM(u.cache_write_tokens)::bigint AS {nameof(AiUsageSummaryResponse.CacheWriteTokens)},
            SUM(u.cost_micro_usd)::bigint AS {nameof(AiUsageSummaryResponse.CostMicroUsd)}
        FROM billing.ai_usage_records u
        WHERE u.occurred_on_utc >= @FromUtc
          AND u.occurred_on_utc < @ToUtc
        GROUP BY 1, 2, 3
        ORDER BY 1 DESC, 2, 3
        """;

    public async Task<Result<IReadOnlyList<AiUsageSummaryResponse>>> Handle(
        GetAiUsageSummaryQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var rows = await connection.QueryAsync<AiUsageSummaryResponse>(
            new CommandDefinition(
                Sql,
                new
                {
                    FromUtc = request.From.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc),
                    ToUtc = request.To.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc)
                },
                cancellationToken: cancellationToken));

        return rows.AsList();
    }
}
