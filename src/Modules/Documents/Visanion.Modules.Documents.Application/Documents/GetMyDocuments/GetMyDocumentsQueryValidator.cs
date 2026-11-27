namespace Visanion.Modules.Documents.Application.Documents.GetMyDocuments;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetMyDocumentsQueryValidator : AbstractValidator<GetMyDocumentsQuery>
{
    public GetMyDocumentsQueryValidator()
    {
        RuleFor(x => x.CountryCode).CountryCode();
        RuleFor(x => x.VisaTypeCode).MaximumLength(DocumentLimits.VisaTypeCodeMaxLength);
    }
}
