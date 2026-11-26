namespace Visanion.Modules.Users.Application.Users.UpdateMyProfile;

using FluentValidation;

internal sealed class UpdateMyProfileCommandValidator : AbstractValidator<UpdateMyProfileCommand>
{
    public UpdateMyProfileCommandValidator()
    {
        Include(new UserProfileInputValidator());
    }
}
