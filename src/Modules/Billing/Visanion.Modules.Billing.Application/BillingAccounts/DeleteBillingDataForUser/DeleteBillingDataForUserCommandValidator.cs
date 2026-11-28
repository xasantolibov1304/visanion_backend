namespace Visanion.Modules.Billing.Application.BillingAccounts.DeleteBillingDataForUser;

using FluentValidation;

internal sealed class DeleteBillingDataForUserCommandValidator : AbstractValidator<DeleteBillingDataForUserCommand>
{
    public DeleteBillingDataForUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
