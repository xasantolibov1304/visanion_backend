namespace Visanion.Modules.Interviews.Application.Testimonials.ApproveTestimonial;

using FluentValidation;

internal sealed class ApproveTestimonialCommandValidator : AbstractValidator<ApproveTestimonialCommand>
{
    public ApproveTestimonialCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}
