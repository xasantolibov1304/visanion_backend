namespace Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentType;

using FluentValidation;

internal sealed class GetDocumentTypeQueryValidator : AbstractValidator<GetDocumentTypeQuery>
{
    public GetDocumentTypeQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
