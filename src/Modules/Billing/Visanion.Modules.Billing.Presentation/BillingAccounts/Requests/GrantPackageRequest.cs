namespace Visanion.Modules.Billing.Presentation.BillingAccounts.Requests;

internal sealed record GrantPackageRequest
{
    public Guid PackageId { get; init; }
}
