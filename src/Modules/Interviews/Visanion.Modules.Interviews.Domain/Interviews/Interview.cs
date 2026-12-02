namespace Visanion.Modules.Interviews.Domain.Interviews;

using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

public sealed class Interview
{
    private readonly List<InterviewTurn> _turns = [];

    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string CountryCode { get; set; } = string.Empty;
    public string VisaTypeCode { get; set; } = string.Empty;
    public string Language { get; set; } = string.Empty;
    public string FeedbackLanguage { get; set; } = string.Empty;
    public InterviewMode Mode { get; set; }
    public InterviewDifficulty Difficulty { get; set; }
    public InterviewerKind Interviewer { get; set; }
    public Guid? PromptVersionId { get; set; }
    public int MinTurns { get; set; }
    public int MaxTurns { get; set; }
    public InterviewStatus Status { get; set; }
    public ConductViolation? TerminatedFor { get; set; }
    public int FeedbackDiscussionsStarted { get; set; }
    public IReadOnlyCollection<InterviewTurn> Turns => _turns;
    public DateTime StartedOnUtc { get; set; }
    public DateTime? FinishedOnUtc { get; set; }

    public bool IsInProgress => Status == InterviewStatus.InProgress;

    public InterviewTurn CurrentTurn => _turns.MaxBy(turn => turn.Number)
                                        ?? throw new InvalidOperationException("An interview always has a turn");

    public static Interview StartWithAi(
        Guid userId,
        string countryCode,
        string visaTypeCode,
        string language,
        string feedbackLanguage,
        InterviewDifficulty difficulty,
        InterviewMode mode,
        Guid promptVersionId,
        int minTurns,
        int maxTurns,
        DateTime utcNow)
    {
        var interview = new Interview
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            CountryCode = countryCode,
            VisaTypeCode = visaTypeCode,
            Language = language,
            FeedbackLanguage = feedbackLanguage,
            Difficulty = difficulty,
            Mode = mode,
            Interviewer = InterviewerKind.Ai,
            PromptVersionId = promptVersionId,
            MinTurns = Math.Clamp(minTurns, 1, maxTurns),
            MaxTurns = maxTurns,
            Status = InterviewStatus.InProgress,
            StartedOnUtc = utcNow
        };

        interview._turns.Add(InterviewTurn.Open(interview.Id, 1, utcNow));

        return interview;
    }

    public bool IsOwnedBy(Guid userId) => UserId == userId;

    public IReadOnlyList<InterviewTurn> AnsweredTurns =>
        [.. _turns.Where(turn => turn is { IsAsked: true, IsAnswered: true }).OrderBy(turn => turn.Number)];

    public bool CanConclude => IsInProgress && AnsweredTurns.Count >= MinTurns;

    public InterviewTurn? FindTurn(Guid turnId) => _turns.Find(turn => turn.Id == turnId);

    public IReadOnlyList<InterviewTurn> TurnsBefore(InterviewTurn turn) =>
        [.. _turns.Where(other => other.Number < turn.Number).OrderBy(other => other.Number)];

    public int WarningsFor(ConductViolation violation) => _turns.Count(turn => turn.Warning == violation);

    public bool HasUsedUpWarnings(ConductViolation violation, int warningLimit) =>
        WarningsFor(violation) >= warningLimit;

    public Result AskQuestion(Guid turnId, string question, DateTime utcNow)
    {
        var turn = OpenTurn(turnId);
        if (turn.IsFailure)
        {
            return turn;
        }

        turn.Data.RecordQuestion(question, utcNow);

        return Result.Success();
    }

    public Result Conclude(Guid turnId, string closingRemark, DateTime utcNow)
    {
        var turn = OpenTurn(turnId);
        if (turn.IsFailure)
        {
            return turn;
        }

        if (!CanConclude)
        {
            return Result.Failure(InterviewErrors.TooEarlyToConclude);
        }

        return Close(turn.Data, closingRemark, utcNow);
    }

    public Result AddressViolation(
        Guid turnId,
        ConductViolation violation,
        string reply,
        int warningLimit,
        DateTime utcNow)
    {
        var turn = OpenTurn(turnId);
        if (turn.IsFailure)
        {
            return turn;
        }

        if (HasUsedUpWarnings(violation, warningLimit))
        {
            TerminatedFor = violation;

            return Close(turn.Data, reply, utcNow);
        }

        if (reply.Length == 0)
        {
            return Result.Failure(InterviewErrors.WarningMissing);
        }

        turn.Data.RecordQuestion(reply, utcNow, violation);

        return Result.Success();
    }

    public Result SubmitAnswer(string answer, DateTime utcNow)
    {
        if (!IsInProgress)
        {
            return Result.Failure(InterviewErrors.AlreadyFinished);
        }

        var turn = CurrentTurn;
        if (!turn.IsAsked)
        {
            return Result.Failure(InterviewErrors.QuestionPending);
        }

        turn.RecordAnswer(answer, utcNow);

        if (turn.Number >= MaxTurns)
        {
            return Finish(utcNow);
        }

        _turns.Add(InterviewTurn.Open(Id, turn.Number + 1, utcNow));

        return Result.Success();
    }

    public Result Finish(DateTime utcNow)
    {
        if (!IsInProgress)
        {
            return Result.Failure(InterviewErrors.AlreadyFinished);
        }

        Status = InterviewStatus.Finished;
        FinishedOnUtc = utcNow;

        return Result.Success();
    }

    public Result StartFeedbackDiscussion(int sessionsPerInterview)
    {
        if (sessionsPerInterview <= 0)
        {
            return Result.Failure(InterviewErrors.FeedbackDiscussionNotIncluded);
        }

        if (FeedbackDiscussionsStarted >= sessionsPerInterview)
        {
            return Result.Failure(InterviewErrors.FeedbackDiscussionLimitReached);
        }

        FeedbackDiscussionsStarted++;

        return Result.Success();
    }

    private Result<InterviewTurn> OpenTurn(Guid turnId)
    {
        var turn = FindTurn(turnId);
        if (turn is null)
        {
            return Result.Failure<InterviewTurn>(InterviewErrors.TurnNotFound);
        }

        if (!IsInProgress)
        {
            return Result.Failure<InterviewTurn>(InterviewErrors.AlreadyFinished);
        }

        if (turn.IsAsked)
        {
            return Result.Failure<InterviewTurn>(InterviewErrors.TurnAlreadyAsked);
        }

        return turn;
    }

    private Result Close(InterviewTurn turn, string closingRemark, DateTime utcNow)
    {
        if (closingRemark.Length > 0)
        {
            turn.RecordQuestion(closingRemark, utcNow);
        }

        return Finish(utcNow);
    }
}
