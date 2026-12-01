namespace Visanion.Modules.Billing.Application.Allowances;

public sealed record DocumentAllowanceResponse(
    bool HasPaidPlan,
    int UploadsPerDay,
    int ChecksPerDay,
    int TrialUploads,
    int TrialChecks);
