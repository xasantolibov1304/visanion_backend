namespace Visanion.Modules.Documents.Application.Documents.GetMyDocumentFile;

using FluentValidation;

internal sealed class GetMyDocumentFileQueryValidator : AbstractValidator<GetMyDocumentFileQuery>
{
    public GetMyDocumentFileQueryValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}
