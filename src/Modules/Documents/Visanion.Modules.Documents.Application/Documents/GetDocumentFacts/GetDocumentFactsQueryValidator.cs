namespace Visanion.Modules.Documents.Application.Documents.GetDocumentFacts;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetDocumentFactsQueryValidator : AbstractValidator<GetDocumentFactsQuery>
{
    public GetDocumentFactsQueryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.VisaTypeCode).NotEmpty().MaximumLength(DocumentLimits.VisaTypeCodeMaxLength);
    }
}
