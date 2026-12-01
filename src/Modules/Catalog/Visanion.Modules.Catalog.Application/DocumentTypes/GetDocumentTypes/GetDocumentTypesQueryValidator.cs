namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypes;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetDocumentTypesQueryValidator : AbstractValidator<GetDocumentTypesQuery>
{
    public GetDocumentTypesQueryValidator()
    {
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
