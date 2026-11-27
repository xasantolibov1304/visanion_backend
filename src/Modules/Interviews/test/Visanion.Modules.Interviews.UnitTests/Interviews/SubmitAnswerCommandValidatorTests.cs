namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;

public class SubmitAnswerCommandValidatorTests
{
    private readonly SubmitAnswerCommandValidator _validator = new();

    [Fact]
    public void Validate_AcceptsAnAnswerAtTheMaximumLength() =>
        Assert.True(_validator.Validate(new SubmitAnswerCommand(Guid.NewGuid(), new string('a', InterviewLimits.AnswerMaxLength))).IsValid);

    [Fact]
    public void Validate_RejectsAnAnswerOverTheMaximumLength() =>
        Assert.False(_validator.Validate(new SubmitAnswerCommand(Guid.NewGuid(), new string('a', InterviewLimits.AnswerMaxLength + 1))).IsValid);

    [Fact]
    public void Validate_RejectsAnEmptyAnswer() =>
        Assert.False(_validator.Validate(new SubmitAnswerCommand(Guid.NewGuid(), "  ")).IsValid);
}
