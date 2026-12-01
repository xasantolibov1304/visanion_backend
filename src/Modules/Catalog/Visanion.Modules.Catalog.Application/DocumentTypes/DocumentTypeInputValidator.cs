namespace Visanion.Modules.Catalog.Application.DocumentTypes;

using FluentValidation;
using Visanion.Common.Application.Localization;

internal sealed class DocumentTypeInputValidator : AbstractValidator<IDocumentTypeInput>
{
    public DocumentTypeInputValidator()
    {
        RuleFor(x => x.Category).IsInEnum();
        RuleFor(x => x.SortOrder).InclusiveBetween(0, DocumentTypeLimits.MaxSortOrder);
        RuleFor(x => x.Names).Translations(DocumentTypeLimits.NameMaxLength);
    }
}
