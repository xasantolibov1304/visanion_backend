namespace Visanion.Modules.Interviews.Domain.InterviewTurns;

using Visanion.Modules.Interviews.Domain.Interviews;

public sealed class InterviewTurn
{
    public Guid Id { get; set; }
    public Guid InterviewId { get; set; }
    public int Number { get; set; }
    public string? Question { get; set; }
    public string? Answer { get; set; }
    public ConductViolation? Warning { get; set; }
    public DateTime OpenedOnUtc { get; set; }
    public DateTime? AskedOnUtc { get; set; }
    public DateTime? AnsweredOnUtc { get; set; }

    public bool IsAsked => Question is not null;

    public bool IsAnswered => Answer is not null;

    internal static InterviewTurn Open(Guid interviewId, int number, DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            InterviewId = interviewId,
            Number = number,
            OpenedOnUtc = utcNow
        };

    internal void RecordQuestion(string question, DateTime utcNow, ConductViolation? warning = null)
    {
        Question = question;
        Warning = warning;
        AskedOnUtc = utcNow;
    }

    internal void RecordAnswer(string answer, DateTime utcNow)
    {
        Answer = answer;
        AnsweredOnUtc = utcNow;
    }
}
