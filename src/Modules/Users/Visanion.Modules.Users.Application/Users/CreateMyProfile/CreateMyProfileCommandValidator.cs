namespace Visanion.Modules.Users.Application.Users.CreateMyProfile;

using FluentValidation;

internal sealed class CreateMyProfileCommandValidator : AbstractValidator<CreateMyProfileCommand>
{
    public CreateMyProfileCommandValidator()
    {
        Include(new UserProfileInputValidator());
    }
}
