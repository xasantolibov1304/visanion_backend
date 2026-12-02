namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypeTerms;

using FluentValidation;

internal sealed class GetDocumentTypeTermsQueryValidator : AbstractValidator<GetDocumentTypeTermsQuery>
{
    public GetDocumentTypeTermsQueryValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(DocumentTypeLimits.CodeMaxLength);
    }
}
