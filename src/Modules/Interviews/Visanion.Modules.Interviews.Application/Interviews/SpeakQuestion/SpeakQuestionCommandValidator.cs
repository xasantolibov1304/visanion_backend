namespace Visanion.Modules.Interviews.Application.Interviews.SpeakQuestion;

using FluentValidation;

internal sealed class SpeakQuestionCommandValidator : AbstractValidator<SpeakQuestionCommand>
{
    public SpeakQuestionCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
        RuleFor(x => x.TurnId).NotEmpty();
    }
}
