namespace Visanion.Modules.Catalog.Application.DocumentTypes.DeleteDocumentType;

using FluentValidation;

internal sealed class DeleteDocumentTypeCommandValidator : AbstractValidator<DeleteDocumentTypeCommand>
{
    public DeleteDocumentTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
