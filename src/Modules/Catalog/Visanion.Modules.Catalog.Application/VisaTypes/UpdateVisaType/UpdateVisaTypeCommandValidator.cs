namespace Visanion.Modules.Catalog.Application.VisaTypes.UpdateVisaType;

using FluentValidation;
using Visanion.Modules.Catalog.Application.Translations;

internal sealed class UpdateVisaTypeCommandValidator : AbstractValidator<UpdateVisaTypeCommand>
{
    public UpdateVisaTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Names).Translations(VisaTypeLimits.NameMaxLength);
    }
}
