namespace Visanion.Modules.Documents.Application.Abstractions.Billing;

using Visanion.Common.Domain;

public interface IBillingService
{
    Task<Result<DocumentAllowance>> GetDocumentAllowanceAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed record DocumentAllowance(
    bool HasPaidPlan,
    int UploadsPerDay,
    int ChecksPerDay,
    int TrialUploads,
    int TrialChecks);
