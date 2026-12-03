namespace Visanion.Modules.Users.Application.Accounts.SendVerificationEmail;

using FluentValidation;

internal sealed class SendVerificationEmailCommandValidator : AbstractValidator<SendVerificationEmailCommand>
{
    public SendVerificationEmailCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(AccountLimits.EmailMaxLength);
    }
}
