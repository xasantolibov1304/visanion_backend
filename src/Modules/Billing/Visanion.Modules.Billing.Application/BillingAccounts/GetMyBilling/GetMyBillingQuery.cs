namespace Visanion.Modules.Billing.Application.BillingAccounts.GetMyBilling;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Authentication;

public sealed record GetMyBillingQuery(string Locale) : IQuery<BillingSummaryResponse>;

internal sealed class GetMyBillingQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider,
    ITimeZoneContext timeZoneContext,
    IOptions<BillingOptions> options) : IQueryHandler<GetMyBillingQuery, BillingSummaryResponse>
{
    public async Task<Result<BillingSummaryResponse>> Handle(GetMyBillingQuery request, CancellationToken cancellationToken) =>
        await BillingSummaryReader.ReadAsync(
            dbConnectionFactory,
            new BillingSummaryRequest(
                currentUser.UserId,
                request.Locale,
                dateTimeProvider.UtcNow,
                timeZoneContext.StartOfTodayUtc(),
                options.Value.TrialInterviews),
            cancellationToken);
}
