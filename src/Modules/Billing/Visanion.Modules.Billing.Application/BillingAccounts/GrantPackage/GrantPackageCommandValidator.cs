namespace Visanion.Modules.Billing.Application.BillingAccounts.GrantPackage;

using FluentValidation;

internal sealed class GrantPackageCommandValidator : AbstractValidator<GrantPackageCommand>
{
    public GrantPackageCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.PackageId).NotEmpty();
    }
}
