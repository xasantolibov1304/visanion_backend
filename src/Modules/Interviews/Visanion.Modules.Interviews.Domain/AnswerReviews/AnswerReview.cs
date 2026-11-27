namespace Visanion.Modules.Interviews.Domain.AnswerReviews;

public sealed class AnswerReview
{
    public Guid Id { get; set; }
    public Guid FeedbackReportId { get; set; }
    public int TurnNumber { get; set; }
    public string Assessment { get; set; } = string.Empty;
    public string? BetterAnswer { get; set; }
    public bool IsFlagged { get; set; }

    public static AnswerReview Create(int turnNumber, string assessment, string? betterAnswer, bool isFlagged) =>
        new()
        {
            Id = Guid.NewGuid(),
            TurnNumber = turnNumber,
            Assessment = assessment,
            BetterAnswer = betterAnswer,
            IsFlagged = isFlagged
        };
}
