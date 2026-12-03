namespace Visanion.Modules.Billing.Application.Packages.CreatePackage;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Billing.Domain.Packages;

internal sealed class CreatePackageCommandValidator : AbstractValidator<CreatePackageCommand>
{
    public CreatePackageCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(PackageLimits.CodeMaxLength)
            .Matches(PackageLimits.CodePattern).WithError(PackageErrors.CodeInvalid);
        RuleFor(x => x.Kind).IsInEnum();

        this.ValidateTerms();

        When(x => x.Kind == PackageKind.Credits, () =>
            RuleFor(x => x.InterviewCredits).NotNull().WithError(PackageErrors.CreditsRequired));

        When(x => x.Kind == PackageKind.TimePass, () =>
            RuleFor(x => x.DailyInterviewLimit).NotNull().WithError(PackageErrors.DailyLimitRequired));
    }
}
