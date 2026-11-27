namespace Visanion.Modules.Billing.Application.Allowances.GetDocumentAllowance;

using Dapper;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetDocumentAllowanceQuery(Guid UserId) : IQuery<DocumentAllowanceResponse>;

internal sealed class GetDocumentAllowanceQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<BillingOptions> options) : IQueryHandler<GetDocumentAllowanceQuery, DocumentAllowanceResponse>
{
    private const string Sql =
        """
        SELECT EXISTS (
            SELECT 1
            FROM billing.entitlements e
            WHERE e.user_id = @UserId
              AND e.expires_on_utc > @Now)
        """;

    public async Task<Result<DocumentAllowanceResponse>> Handle(
        GetDocumentAllowanceQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var hasPaidPlan = await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(
                Sql,
                new { request.UserId, Now = dateTimeProvider.UtcNow },
                cancellationToken: cancellationToken));

        return new DocumentAllowanceResponse(
            hasPaidPlan,
            options.Value.DocumentUploadsPerDay,
            options.Value.DocumentChecksPerDay);
    }
}
