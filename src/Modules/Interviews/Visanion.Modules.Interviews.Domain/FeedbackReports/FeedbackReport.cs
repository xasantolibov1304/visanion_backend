namespace Visanion.Modules.Interviews.Domain.FeedbackReports;

using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.AnswerReviews;
using Visanion.Modules.Interviews.Domain.FeedbackCriteria;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed class FeedbackReport
{
    private readonly List<FeedbackCriterion> _criteria = [];
    private readonly List<AnswerReview> _answerReviews = [];

    public Guid Id { get; set; }
    public Guid InterviewId { get; set; }
    public Guid UserId { get; set; }
    public string Language { get; set; } = string.Empty;
    public FeedbackStatus Status { get; set; }
    public Guid? PromptVersionId { get; set; }
    public int? OverallScore { get; set; }
    public RiskLevel? RiskLevel { get; set; }
    public string? Summary { get; set; }
    public string? FailureCode { get; set; }
    public Guid? RequestedByUserId { get; set; }
    public int AttemptCount { get; set; }
    public IReadOnlyCollection<FeedbackCriterion> Criteria => _criteria;
    public IReadOnlyCollection<AnswerReview> AnswerReviews => _answerReviews;
    public DateTime RequestedOnUtc { get; set; }
    public DateTime? CompletedOnUtc { get; set; }

    public bool IsPending => Status == FeedbackStatus.Pending;

    public bool IsReady => Status == FeedbackStatus.Ready;

    public static FeedbackReport Request(Interview interview, DateTime utcNow, Guid? requestedByUserId = null) =>
        new()
        {
            Id = Guid.NewGuid(),
            InterviewId = interview.Id,
            UserId = interview.UserId,
            Language = interview.FeedbackLanguage,
            Status = FeedbackStatus.Pending,
            RequestedByUserId = requestedByUserId,
            RequestedOnUtc = utcNow
        };

    public bool IsOwnedBy(Guid userId) => UserId == userId;

    public Result Complete(
        Guid promptVersionId,
        int overallScore,
        RiskLevel riskLevel,
        string summary,
        IEnumerable<FeedbackCriterion> criteria,
        IEnumerable<AnswerReview> answerReviews,
        DateTime utcNow)
    {
        if (!IsPending)
        {
            return Result.Failure(FeedbackReportErrors.NotPending);
        }

        PromptVersionId = promptVersionId;
        OverallScore = overallScore;
        RiskLevel = riskLevel;
        Summary = summary;
        _criteria.AddRange(criteria.Select(criterion => Attach(criterion)));
        _answerReviews.AddRange(answerReviews.Select(review => Attach(review)));
        Status = FeedbackStatus.Ready;
        AttemptCount++;
        CompletedOnUtc = utcNow;

        return Result.Success();
    }

    public void RecordFailedAttempt(string failureCode, int maxAttempts, DateTime utcNow)
    {
        AttemptCount++;
        FailureCode = failureCode;

        if (AttemptCount >= maxAttempts)
        {
            Fail(failureCode, utcNow);
        }
    }

    public void Fail(string failureCode, DateTime utcNow)
    {
        if (!IsPending)
        {
            return;
        }

        Status = FeedbackStatus.Failed;
        FailureCode = failureCode;
        CompletedOnUtc = utcNow;
    }

    public Result Retry()
    {
        if (Status != FeedbackStatus.Failed)
        {
            return Result.Failure(FeedbackReportErrors.NotFailed);
        }

        Status = FeedbackStatus.Pending;
        FailureCode = null;
        AttemptCount = 0;
        CompletedOnUtc = null;

        return Result.Success();
    }

    private FeedbackCriterion Attach(FeedbackCriterion criterion)
    {
        criterion.FeedbackReportId = Id;
        return criterion;
    }

    private AnswerReview Attach(AnswerReview review)
    {
        review.FeedbackReportId = Id;
        return review;
    }
}
