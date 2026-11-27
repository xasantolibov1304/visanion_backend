namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using Visanion.Modules.Interviews.Domain.AnswerReviews;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.FeedbackReports;

internal sealed record FeedbackDraft(
    int OverallScore,
    RiskLevel RiskLevel,
    string Summary,
    IReadOnlyList<FeedbackCriterion> Criteria,
    IReadOnlyList<AnswerReview> AnswerReviews);
