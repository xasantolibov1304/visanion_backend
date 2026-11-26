namespace Visanion.Modules.Users.Application.UserConsents.GrantMyConsent;

using FluentValidation;

internal sealed class GrantMyConsentCommandValidator : AbstractValidator<GrantMyConsentCommand>
{
    public GrantMyConsentCommandValidator()
    {
        RuleFor(x => x.Type).IsInEnum();
        RuleFor(x => x.Version).NotEmpty().MaximumLength(UserConsentLimits.VersionMaxLength);
    }
}
