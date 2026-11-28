namespace Visanion.Modules.Documents.Application.Documents.ViewUserDocument;

using FluentValidation;

internal sealed class ViewUserDocumentCommandValidator : AbstractValidator<ViewUserDocumentCommand>
{
    public ViewUserDocumentCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}
