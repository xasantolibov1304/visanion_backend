namespace Visanion.Modules.Catalog.Application.DocumentTypes.UpdateDocumentType;

using FluentValidation;

internal sealed class UpdateDocumentTypeCommandValidator : AbstractValidator<UpdateDocumentTypeCommand>
{
    public UpdateDocumentTypeCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        Include(new DocumentTypeInputValidator());
    }
}
