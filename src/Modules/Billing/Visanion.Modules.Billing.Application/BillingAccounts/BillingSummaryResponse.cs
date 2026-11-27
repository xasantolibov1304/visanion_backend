namespace Visanion.Modules.Billing.Application.BillingAccounts;

using Visanion.Modules.Billing.Application.Allowances;

public sealed record BillingSummaryResponse(
    InterviewAllowanceResponse Allowance,
    IReadOnlyList<EntitlementResponse> Entitlements);
