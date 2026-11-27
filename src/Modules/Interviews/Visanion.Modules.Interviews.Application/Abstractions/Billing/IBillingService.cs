namespace Visanion.Modules.Interviews.Application.Abstractions.Billing;

using Visanion.Common.Domain;

public interface IBillingService
{
    Task<Result<InterviewAllowance>> GetInterviewAllowanceAsync(Guid userId, CancellationToken cancellationToken = default);
}

public sealed record InterviewAllowance(bool CanStart, int RemainingInterviews);
