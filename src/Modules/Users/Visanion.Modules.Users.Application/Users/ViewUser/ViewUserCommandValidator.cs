namespace Visanion.Modules.Users.Application.Users.ViewUser;

using FluentValidation;

internal sealed class ViewUserCommandValidator : AbstractValidator<ViewUserCommand>
{
    public ViewUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
