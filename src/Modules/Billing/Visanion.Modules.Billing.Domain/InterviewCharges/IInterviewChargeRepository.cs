namespace Visanion.Modules.Billing.Domain.InterviewCharges;

public interface IInterviewChargeRepository
{
    Task<bool> IsChargedAsync(Guid interviewId, CancellationToken cancellationToken = default);

    void Insert(InterviewCharge charge);
}
