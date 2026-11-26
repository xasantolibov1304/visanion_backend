namespace Visanion.Modules.Users.Application.Users;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class UserProfileInputValidator : AbstractValidator<IUserProfileInput>
{
    public UserProfileInputValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(UserProfileLimits.NameMaxLength);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(UserProfileLimits.NameMaxLength);
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.PreferredLocale).NotEmpty().LanguageCode();
        RuleFor(x => x.TimeZone).NotEmpty().MaximumLength(UserProfileLimits.TimeZoneMaxLength).TimeZone();
    }
}
