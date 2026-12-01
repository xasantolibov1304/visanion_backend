namespace Visanion.Modules.Interviews.Application.Interviews.RunLiveInterview;

using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record LiveInterviewEvent(
    LiveInterviewEventKind Kind,
    Guid? TurnId = null,
    string? Text = null,
    string? Question = null,
    string? Answer = null,
    Guid? NextTurnId = null,
    string? ErrorCode = null,
    LocalizedMessage? ErrorMessages = null,
    ConductViolation? Warning = null,
    ConductViolation? TerminatedFor = null)
{
    public static LiveInterviewEvent Ready(Guid turnId) => new(LiveInterviewEventKind.Ready, turnId);

    public static LiveInterviewEvent ConsulSpeaking(string text) => new(LiveInterviewEventKind.ConsulText, Text: text);

    public static LiveInterviewEvent ApplicantSpeaking(string text) => new(LiveInterviewEventKind.ApplicantText, Text: text);

    public static LiveInterviewEvent Interrupted() => new(LiveInterviewEventKind.Interrupted);

    public static LiveInterviewEvent QuestionSaved(Guid turnId, string question, ConductViolation? warning) =>
        new(LiveInterviewEventKind.QuestionSaved, turnId, Question: question, Warning: warning);

    public static LiveInterviewEvent AnswerSaved(Guid turnId, string answer, Guid? nextTurnId) =>
        new(LiveInterviewEventKind.AnswerSaved, turnId, Answer: answer, NextTurnId: nextTurnId);

    public static LiveInterviewEvent Finished(ConductViolation? terminatedFor) =>
        new(LiveInterviewEventKind.Finished, TerminatedFor: terminatedFor);

    public static LiveInterviewEvent Failed(Error error) =>
        new(LiveInterviewEventKind.Error, ErrorCode: error.Code, ErrorMessages: error.Message);
}

public enum LiveInterviewEventKind
{
    Ready = 1,
    ConsulText = 2,
    ApplicantText = 3,
    Interrupted = 4,
    QuestionSaved = 5,
    AnswerSaved = 6,
    Finished = 7,
    Error = 8
}
