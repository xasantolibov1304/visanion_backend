namespace Visanion.Modules.Interviews.Application.FeedbackReports.GetMyFeedback;

public sealed record AnswerReviewResponse(int TurnNumber, string Assessment, string? BetterAnswer, bool IsFlagged);
