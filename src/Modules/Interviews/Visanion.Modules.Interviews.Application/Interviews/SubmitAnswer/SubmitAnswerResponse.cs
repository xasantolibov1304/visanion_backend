namespace Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;

public sealed record SubmitAnswerResponse(Guid? NextTurnId, bool IsFinished);
