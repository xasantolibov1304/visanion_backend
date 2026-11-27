namespace Visanion.Modules.Interviews.Domain.FeedbackCriteria;

public sealed class FeedbackCriterion
{
    public Guid Id { get; set; }
    public Guid FeedbackReportId { get; set; }
    public FeedbackCriterionKind Criterion { get; set; }
    public int Score { get; set; }
    public string Comment { get; set; } = string.Empty;

    public static FeedbackCriterion Create(FeedbackCriterionKind criterion, int score, string comment) =>
        new()
        {
            Id = Guid.NewGuid(),
            Criterion = criterion,
            Score = score,
            Comment = comment
        };
}
