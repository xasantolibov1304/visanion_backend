namespace Visanion.Modules.Catalog.Application.VisaTypes.IsVisaTypeActive;

using FluentValidation;

internal sealed class IsVisaTypeActiveQueryValidator : AbstractValidator<IsVisaTypeActiveQuery>
{
    public IsVisaTypeActiveQueryValidator()
    {
        RuleFor(x => x.VisaTypeId).NotEmpty();
    }
}
