namespace Visanion.Modules.Interviews.Application.Testimonials.GetAllTestimonials;

using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record AdminTestimonialSummaryResponse(
    Guid Id,
    Guid UserId,
    int Rating,
    string Text,
    string AuthorName,
    string CountryCode,
    string VisaTypeCode,
    bool ShowPublicly,
    TestimonialStatus Status,
    DateTime CreatedOnUtc,
    DateTime UpdatedOnUtc,
    DateTime? ModeratedOnUtc);
