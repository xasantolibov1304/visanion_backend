namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetFeedbackReports;

using Visanion.Modules.Interviews.Domain.FeedbackReports;

public sealed record FeedbackReportSummaryResponse(
    Guid Id,
    FeedbackStatus Status,
    Guid? PromptVersionId,
    Guid? RequestedByUserId,
    string? FailureCode,
    int AttemptCount,
    DateTime RequestedOnUtc,
    DateTime? CompletedOnUtc);
