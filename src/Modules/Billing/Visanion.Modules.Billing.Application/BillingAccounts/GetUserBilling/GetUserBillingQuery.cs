namespace Visanion.Modules.Billing.Application.BillingAccounts.GetUserBilling;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetUserBillingQuery(Guid UserId, string Locale) : IQuery<BillingSummaryResponse>;

internal sealed class GetUserBillingQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider,
    IOptions<BillingOptions> options) : IQueryHandler<GetUserBillingQuery, BillingSummaryResponse>
{
    public async Task<Result<BillingSummaryResponse>> Handle(GetUserBillingQuery request, CancellationToken cancellationToken)
    {
        var utcNow = dateTimeProvider.UtcNow;

        return await BillingSummaryReader.ReadAsync(
            dbConnectionFactory,
            new BillingSummaryRequest(
                request.UserId,
                request.Locale,
                utcNow,
                utcNow.Date,
                options.Value.TrialInterviews),
            cancellationToken);
    }
}
