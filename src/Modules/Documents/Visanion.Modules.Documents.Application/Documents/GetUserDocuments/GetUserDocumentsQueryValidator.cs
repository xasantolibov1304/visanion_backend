namespace Visanion.Modules.Documents.Application.Documents.GetUserDocuments;

using FluentValidation;

internal sealed class GetUserDocumentsQueryValidator : AbstractValidator<GetUserDocumentsQuery>
{
    public GetUserDocumentsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
    }
}
