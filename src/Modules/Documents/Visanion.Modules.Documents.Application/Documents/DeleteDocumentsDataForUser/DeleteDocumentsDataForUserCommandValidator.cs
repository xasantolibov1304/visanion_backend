namespace Visanion.Modules.Documents.Application.Documents.DeleteDocumentsDataForUser;

using FluentValidation;

internal sealed class DeleteDocumentsDataForUserCommandValidator : AbstractValidator<DeleteDocumentsDataForUserCommand>
{
    public DeleteDocumentsDataForUserCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
