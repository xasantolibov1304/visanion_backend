namespace Visanion.Modules.Interviews.Application.Interviews.StartInterview;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class StartInterviewCommandValidator : AbstractValidator<StartInterviewCommand>
{
    public StartInterviewCommandValidator()
    {
        RuleFor(x => x.CountryCode).NotEmpty().CountryCode();
        RuleFor(x => x.VisaTypeCode).NotEmpty().MaximumLength(InterviewLimits.VisaTypeCodeMaxLength);
        RuleFor(x => x.Language).NotEmpty().LanguageCode();
        RuleFor(x => x.FeedbackLanguage).NotEmpty().LanguageCode();
        RuleFor(x => x.Difficulty).IsInEnum();
        RuleFor(x => x.Mode).IsInEnum();
    }
}
