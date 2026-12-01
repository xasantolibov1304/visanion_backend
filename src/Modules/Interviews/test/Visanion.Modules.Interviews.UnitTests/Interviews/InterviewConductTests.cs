namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Domain.Interviews;

public class InterviewConductTests
{
    private const int OffTopicLimit = 2;

    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public void AddressViolation_BeforeTheLimit_RecordsTheWarningAsTheQuestion()
    {
        var interview = Answered();

        var result = interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.OffTopic, "Stay on topic.", OffTopicLimit, _clock.UtcNow);

        Assert.True(result.IsSuccess);
        Assert.True(interview.IsInProgress);
        Assert.Equal(ConductViolation.OffTopic, interview.CurrentTurn.Warning);
        Assert.Equal(1, interview.WarningsFor(ConductViolation.OffTopic));
    }

    [Fact]
    public void AddressViolation_WhenTheWarningsAreUsedUp_EndsTheInterviewWithTheReason()
    {
        var interview = Answered();
        Warn(interview, ConductViolation.OffTopic);
        Warn(interview, ConductViolation.OffTopic);

        var result = interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.OffTopic, "That is all.", OffTopicLimit, _clock.UtcNow);

        Assert.True(result.IsSuccess);
        Assert.Equal(InterviewStatus.Finished, interview.Status);
        Assert.Equal(ConductViolation.OffTopic, interview.TerminatedFor);
        Assert.Equal("That is all.", interview.CurrentTurn.Question);
        Assert.Null(interview.CurrentTurn.Warning);
    }

    [Fact]
    public void AddressViolation_CountsEachKindOfViolationSeparately()
    {
        var interview = Answered();
        Warn(interview, ConductViolation.OffTopic);

        var result = interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.WrongLanguage, "English, please.", 1, _clock.UtcNow);

        Assert.True(result.IsSuccess);
        Assert.True(interview.IsInProgress);
    }

    [Fact]
    public void AddressViolation_WithNoWarningAllowed_EndsBeforeTheMinimumNumberOfQuestions()
    {
        var interview = Answered(minTurns: 5);

        interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.Misconduct, string.Empty, 0, _clock.UtcNow);

        Assert.Equal(ConductViolation.Misconduct, interview.TerminatedFor);
        Assert.False(interview.IsInProgress);
        Assert.False(interview.CurrentTurn.IsAsked);
    }

    [Fact]
    public void AddressViolation_WhenTheWarningHasNoWords_ReportsWarningMissing()
    {
        var interview = Answered();

        var result = interview.AddressViolation(interview.CurrentTurn.Id, ConductViolation.OffTopic, string.Empty, OffTopicLimit, _clock.UtcNow);

        Assert.Equal(InterviewErrors.WarningMissing, result.Error);
        Assert.False(interview.CurrentTurn.IsAsked);
    }

    private Interview Answered(int minTurns = 1)
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid(), maxTurns: 10, minTurns: minTurns);
        interview.SubmitAnswer("To study.", _clock.UtcNow);
        return interview;
    }

    private void Warn(Interview interview, ConductViolation violation)
    {
        interview.AddressViolation(interview.CurrentTurn.Id, violation, "Warning.", OffTopicLimit, _clock.UtcNow);
        interview.SubmitAnswer("Still off topic.", _clock.UtcNow);
    }
}
