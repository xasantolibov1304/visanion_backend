namespace Visanion.Modules.Catalog.Application.VisaTypes.CreateVisaType;

using FluentValidation;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Domain.VisaTypes;

internal sealed class CreateVisaTypeCommandValidator : AbstractValidator<CreateVisaTypeCommand>
{
    public CreateVisaTypeCommandValidator()
    {
        RuleFor(x => x.CountryId).NotEmpty();
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(VisaTypeLimits.CodeMaxLength)
            .Matches(VisaTypeLimits.CodePattern).WithError(VisaTypeErrors.CodeInvalid);
        RuleFor(x => x.Names).Translations(VisaTypeLimits.NameMaxLength);
        RuleFor(x => x.RequiredDocumentKinds).NotNull().RequiredDocumentKinds();
    }
}
