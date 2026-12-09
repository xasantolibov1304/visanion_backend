namespace Visanion.Modules.Interviews.Application.Testimonials.GetTestimonials;

using FluentValidation;
using Visanion.Common.Application.Validation;

internal sealed class GetTestimonialsQueryValidator : AbstractValidator<GetTestimonialsQuery>
{
    public GetTestimonialsQueryValidator()
    {
        RuleFor(x => x.Locale).NotEmpty().LanguageCode();
    }
}
