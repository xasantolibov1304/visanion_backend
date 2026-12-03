namespace Visanion.Modules.Billing.Application.Packages.GetPackages;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetPackagesQueryValidator : AbstractValidator<GetPackagesQuery>
{
    public GetPackagesQueryValidator()
    {
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
