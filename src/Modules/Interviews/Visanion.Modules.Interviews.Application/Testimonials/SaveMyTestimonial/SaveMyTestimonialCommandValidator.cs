namespace Visanion.Modules.Interviews.Application.Testimonials.SaveMyTestimonial;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Interviews.Domain.Testimonials;

internal sealed class SaveMyTestimonialCommandValidator : AbstractValidator<SaveMyTestimonialCommand>
{
    public SaveMyTestimonialCommandValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(TestimonialLimits.MinRating, TestimonialLimits.MaxRating)
            .WithError(TestimonialErrors.RatingInvalid);

        RuleFor(x => x.Text)
            .Cascade(CascadeMode.Stop)
            .Must(text => !string.IsNullOrWhiteSpace(text)).WithError(TestimonialErrors.TextEmpty)
            .Must(text => text.Trim().Length <= TestimonialLimits.TextMaxLength).WithError(TestimonialErrors.TextTooLong);
    }
}
