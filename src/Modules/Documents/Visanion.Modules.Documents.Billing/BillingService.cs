namespace Visanion.Modules.Documents.Billing;

using MediatR;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Allowances.GetDocumentAllowance;
using Visanion.Modules.Documents.Application.Abstractions.Billing;

public sealed class BillingService(ISender sender) : IBillingService
{
    public async Task<Result<DocumentAllowance>> GetDocumentAllowanceAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var allowance = await sender.Send(new GetDocumentAllowanceQuery(userId), cancellationToken);

        return allowance.IsSuccess
            ? new DocumentAllowance(
                allowance.Data.HasPaidPlan,
                allowance.Data.UploadsPerDay,
                allowance.Data.ChecksPerDay,
                allowance.Data.TrialUploads,
                allowance.Data.TrialChecks)
            : Result.Failure<DocumentAllowance>(allowance.Error);
    }
}
