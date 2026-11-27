namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedback;

using Visanion.Modules.Interviews.Domain.FeedbackCriteria;

public sealed record FeedbackCriterionResponse(FeedbackCriterionKind Criterion, int Score, string Comment);
