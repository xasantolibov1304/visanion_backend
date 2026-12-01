namespace Visanion.Modules.Catalog.Application.DocumentTypes.CreateDocumentType;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

internal sealed class CreateDocumentTypeCommandValidator : AbstractValidator<CreateDocumentTypeCommand>
{
    public CreateDocumentTypeCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(DocumentTypeLimits.CodeMaxLength)
            .Matches(DocumentTypeLimits.CodePattern).WithError(DocumentTypeErrors.CodeInvalid);
        Include(new DocumentTypeInputValidator());
    }
}
