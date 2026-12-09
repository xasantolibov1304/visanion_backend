namespace Visanion.Modules.Interviews.Application.Testimonials.GetMyTestimonial;

using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record MyTestimonialResponse(
    Guid Id,
    int Rating,
    string Text,
    bool ShowPublicly,
    TestimonialStatus Status,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc);
