namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;

public sealed record InterviewTurnResponse(
    Guid Id,
    int Number,
    string? Question,
    string? Answer,
    DateTime? AskedOnUtc,
    DateTime? AnsweredOnUtc);
