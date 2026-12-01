namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record InterviewResponse(
    Guid Id,
    string CountryCode,
    string VisaTypeCode,
    string Language,
    InterviewDifficulty Difficulty,
    InterviewerKind Interviewer,
    InterviewStatus Status,
    ConductViolation? TerminatedFor,
    int MinTurns,
    int MaxTurns,
    DateTime StartedOnUtc,
    DateTime? FinishedOnUtc)
{
    public IReadOnlyList<InterviewTurnResponse> Turns { get; init; } = [];
}
