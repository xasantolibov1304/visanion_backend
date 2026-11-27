namespace Visanion.Modules.Documents.Application.Documents.DeleteMyDocument;

using FluentValidation;

internal sealed class DeleteMyDocumentCommandValidator : AbstractValidator<DeleteMyDocumentCommand>
{
    public DeleteMyDocumentCommandValidator()
    {
        RuleFor(x => x.DocumentId).NotEmpty();
    }
}
