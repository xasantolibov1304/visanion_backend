namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypeName;

using FluentValidation;

internal sealed class GetDocumentTypeNameQueryValidator : AbstractValidator<GetDocumentTypeNameQuery>
{
    public GetDocumentTypeNameQueryValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(DocumentTypeLimits.CodeMaxLength);
    }
}
