namespace Visanion.Modules.Billing.Application.BillingAccounts;

using Visanion.Modules.Billing.Domain.Entitlements;
using Visanion.Modules.Billing.Domain.Packages;

public sealed record EntitlementResponse(
    Guid Id,
    Guid PackageId,
    string PackageName,
    PackageKind Kind,
    EntitlementSource Source,
    int? CreditsTotal,
    int CreditsUsed,
    int? DailyInterviewLimit,
    DateTime GrantedOnUtc,
    DateTime ExpiresOnUtc,
    bool IsActive);
