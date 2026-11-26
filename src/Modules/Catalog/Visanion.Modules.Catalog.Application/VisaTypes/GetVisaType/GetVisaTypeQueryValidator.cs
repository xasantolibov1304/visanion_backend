namespace Visanion.Modules.Catalog.Application.VisaTypes.GetVisaType;

using FluentValidation;

internal sealed class GetVisaTypeQueryValidator : AbstractValidator<GetVisaTypeQuery>
{
    public GetVisaTypeQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
