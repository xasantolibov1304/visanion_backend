namespace Visanion.Modules.Billing.Application.Packages.UpdatePackage;

using FluentValidation;

internal sealed class UpdatePackageCommandValidator : AbstractValidator<UpdatePackageCommand>
{
    public UpdatePackageCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        this.ValidateTerms();
    }
}
