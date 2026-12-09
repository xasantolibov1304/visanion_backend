namespace Visanion.Modules.Interviews.Application.Testimonials.GetTestimonials;

public sealed record TestimonialResponse(
    Guid Id,
    int Rating,
    string Text,
    string AuthorName,
    string CountryCode,
    string VisaTypeCode,
    string VisaTypeName);
