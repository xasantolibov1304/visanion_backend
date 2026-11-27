namespace Visanion.Modules.Interviews.Infrastructure.Billing;

using Dapper;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class DailyLimitBillingService(
    IDbConnectionFactory dbConnectionFactory,
    ITimeZoneContext timeZoneContext,
    IOptions<InterviewOptions> options) : IBillingService
{
    private const string Sql =
        """
        SELECT COUNT(*)
        FROM interviews.interviews i
        WHERE i.user_id = @UserId
          AND i.interviewer = @Ai
          AND i.started_on_utc >= @Since
        """;

    public async Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var startedToday = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                Sql,
                new { UserId = userId, Ai = (int)InterviewerKind.Ai, Since = timeZoneContext.StartOfTodayUtc() },
                cancellationToken: cancellationToken));

        var remaining = Math.Max(options.Value.DailyLimit - startedToday, 0);

        return new InterviewAllowance(remaining > 0, remaining);
    }
}
