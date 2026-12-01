namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record InterviewTurnResponse(
    Guid Id,
    int Number,
    string? Question,
    string? Answer,
    ConductViolation? Warning,
    DateTime? AskedOnUtc,
    DateTime? AnsweredOnUtc);
