namespace Visanion.Modules.Billing.Domain.InterviewCharges;

public sealed class InterviewCharge
{
    public Guid Id { get; set; }
    public Guid InterviewId { get; set; }
    public Guid UserId { get; set; }
    public ChargeKind Kind { get; set; }
    public Guid? EntitlementId { get; set; }
    public DateTime ChargedOnUtc { get; set; }

    public static InterviewCharge Create(
        Guid interviewId,
        Guid userId,
        ChargeKind kind,
        Guid? entitlementId,
        DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            InterviewId = interviewId,
            UserId = userId,
            Kind = kind,
            EntitlementId = entitlementId,
            ChargedOnUtc = utcNow
        };
}
