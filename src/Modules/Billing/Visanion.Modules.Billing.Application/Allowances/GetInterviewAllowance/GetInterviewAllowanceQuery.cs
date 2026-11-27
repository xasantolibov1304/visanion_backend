namespace Visanion.Modules.Billing.Application.Allowances.GetInterviewAllowance;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetInterviewAllowanceQuery(Guid UserId) : IQuery<InterviewAllowanceResponse>;

internal sealed class GetInterviewAllowanceQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider,
    ITimeZoneContext timeZoneContext,
    IOptions<BillingOptions> options) : IQueryHandler<GetInterviewAllowanceQuery, InterviewAllowanceResponse>
{
    public async Task<Result<InterviewAllowanceResponse>> Handle(
        GetInterviewAllowanceQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var allowance = await AllowanceReader.ReadAsync(
            connection,
            request.UserId,
            dateTimeProvider.UtcNow,
            timeZoneContext.StartOfTodayUtc(),
            cancellationToken);

        return allowance.ToResponse(options.Value.TrialInterviews);
    }
}
