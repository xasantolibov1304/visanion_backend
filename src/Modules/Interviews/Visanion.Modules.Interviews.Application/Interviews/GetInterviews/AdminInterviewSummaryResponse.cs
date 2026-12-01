namespace Visanion.Modules.Interviews.Application.Interviews.GetInterviews;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record AdminInterviewSummaryResponse(
    Guid Id,
    Guid UserId,
    string CountryCode,
    string VisaTypeCode,
    string Language,
    InterviewerKind Interviewer,
    InterviewMode Mode,
    InterviewStatus Status,
    ConductViolation? TerminatedFor,
    DateTime StartedOnUtc,
    DateTime? FinishedOnUtc);
