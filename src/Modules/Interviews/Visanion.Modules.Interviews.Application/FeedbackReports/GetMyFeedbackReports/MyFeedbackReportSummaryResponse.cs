namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedbackReports;

using Visanion.Modules.Interviews.Domain.FeedbackReports;

public sealed record MyFeedbackReportSummaryResponse(
    Guid Id,
    FeedbackStatus Status,
    int? OverallScore,
    RiskLevel? RiskLevel,
    DateTime RequestedOnUtc,
    DateTime? CompletedOnUtc);
