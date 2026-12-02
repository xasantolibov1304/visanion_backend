namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedback;

using Visanion.Modules.Interviews.Domain.FeedbackReports;

public sealed record FeedbackReportResponse(
    Guid Id,
    Guid InterviewId,
    string Language,
    FeedbackStatus Status,
    int? OverallScore,
    RiskLevel? RiskLevel,
    string? Summary,
    string? FailureCode,
    DateTime RequestedOnUtc,
    DateTime? CompletedOnUtc)
{
    public IReadOnlyList<FeedbackCriterionResponse> Criteria { get; init; } = [];

    public IReadOnlyList<AnswerReviewResponse> Answers { get; init; } = [];

    public int DiscussionsLeft { get; init; }

    public int DiscussionMinutes { get; init; }
}
