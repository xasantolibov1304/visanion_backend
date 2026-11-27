namespace Visanion.Modules.Billing.Application.Allowances;

public sealed record InterviewAllowanceResponse(
    bool CanStart,
    int RemainingInterviews,
    int TrialInterviewsLeft,
    int CreditsLeft,
    int? PassDailyLimit,
    int PassUsedToday,
    DateTime? PassExpiresOnUtc);
