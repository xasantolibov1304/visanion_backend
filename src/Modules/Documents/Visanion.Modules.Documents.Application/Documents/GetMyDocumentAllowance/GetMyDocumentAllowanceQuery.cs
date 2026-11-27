namespace Visanion.Modules.Documents.Application.Documents.GetMyDocumentAllowance;

using Dapper;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;

public sealed record GetMyDocumentAllowanceQuery : IQuery<MyDocumentAllowanceResponse>;

internal sealed class GetMyDocumentAllowanceQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser,
    IUsersService usersService,
    IBillingService billingService,
    ITimeZoneContext timeZoneContext) : IQueryHandler<GetMyDocumentAllowanceQuery, MyDocumentAllowanceResponse>
{
    private const string Sql =
        $"""
        SELECT
            (
                SELECT COUNT(*)
                FROM documents.documents d
                WHERE d.user_id = @UserId
                  AND d.uploaded_on_utc >= @StartOfTodayUtc
                  AND d.status <> @FailedDocument) AS {nameof(UsageRow.UploadsToday)},
            (
                SELECT COUNT(*)
                FROM documents.document_checks c
                WHERE c.user_id = @UserId
                  AND c.requested_on_utc >= @StartOfTodayUtc
                  AND c.status <> @FailedCheck) AS {nameof(UsageRow.ChecksToday)}
        """;

    public async Task<Result<MyDocumentAllowanceResponse>> Handle(
        GetMyDocumentAllowanceQuery request,
        CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var allowance = await billingService.GetDocumentAllowanceAsync(userId, cancellationToken);
        if (allowance.IsFailure)
        {
            return Result.Failure<MyDocumentAllowanceResponse>(allowance.Error);
        }

        var hasConsent = await usersService.HasAiProcessingConsentAsync(userId, cancellationToken);

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var usage = await connection.QuerySingleAsync<UsageRow>(
            new CommandDefinition(
                Sql,
                new
                {
                    UserId = userId,
                    StartOfTodayUtc = timeZoneContext.StartOfTodayUtc(),
                    FailedDocument = (int)DocumentStatus.Failed,
                    FailedCheck = (int)DocumentCheckStatus.Failed
                },
                cancellationToken: cancellationToken));

        var paid = allowance.Data.HasPaidPlan;

        return new MyDocumentAllowanceResponse(
            hasConsent,
            paid,
            paid ? Math.Max(allowance.Data.UploadsPerDay - (int)usage.UploadsToday, 0) : 0,
            paid ? Math.Max(allowance.Data.ChecksPerDay - (int)usage.ChecksToday, 0) : 0);
    }

    private sealed class UsageRow
    {
        public long UploadsToday { get; init; }
        public long ChecksToday { get; init; }
    }
}
