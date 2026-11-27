namespace Visanion.Modules.Documents.Application.Documents.GetMyDocument;

using FluentValidation;

internal sealed class GetMyDocumentQueryValidator : AbstractValidator<GetMyDocumentQuery>
{
    public GetMyDocumentQueryValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}
