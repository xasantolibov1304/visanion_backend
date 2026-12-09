namespace Visanion.Modules.Interviews.Application.Testimonials.RejectTestimonial;

using FluentValidation;

internal sealed class RejectTestimonialCommandValidator : AbstractValidator<RejectTestimonialCommand>
{
    public RejectTestimonialCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
