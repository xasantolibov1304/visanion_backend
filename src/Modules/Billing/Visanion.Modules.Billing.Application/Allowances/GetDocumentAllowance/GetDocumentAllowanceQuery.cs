namespace Visanion.Modules.Billing.Application.Allowances.GetDocumentAllowance;

using Dapper;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.UsageLimits;

public sealed record GetDocumentAllowanceQuery(Guid UserId) : IQuery<DocumentAllowanceResponse>;

internal sealed class GetDocumentAllowanceQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider) : IQueryHandler<GetDocumentAllowanceQuery, DocumentAllowanceResponse>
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

        var limits = await UsageLimitReader.ReadAsync(connection, cancellationToken);

        return new DocumentAllowanceResponse(
            hasPaidPlan,
            limits.DocumentUploadsPerDay,
            limits.DocumentChecksPerDay,
            limits.TrialDocumentUploads,
            limits.TrialDocumentChecks);
    }
}
