namespace Visanion.Modules.Catalog.Application.Countries.GetCountry;

using FluentValidation;

internal sealed class GetCountryQueryValidator : AbstractValidator<GetCountryQuery>
{
    public GetCountryQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
