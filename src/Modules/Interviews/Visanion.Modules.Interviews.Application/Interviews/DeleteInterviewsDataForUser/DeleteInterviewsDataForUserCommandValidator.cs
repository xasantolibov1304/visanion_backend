namespace Visanion.Modules.Interviews.Application.Interviews.DeleteInterviewsDataForUser;

using FluentValidation;

internal sealed class DeleteInterviewsDataForUserCommandValidator : AbstractValidator<DeleteInterviewsDataForUserCommand>
{
    public DeleteInterviewsDataForUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
