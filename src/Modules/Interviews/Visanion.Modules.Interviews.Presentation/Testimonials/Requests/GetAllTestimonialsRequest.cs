namespace Visanion.Modules.Interviews.Presentation.Testimonials.Requests;

using Visanion.Modules.Interviews.Domain.Testimonials;

internal sealed record GetAllTestimonialsRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public TestimonialStatus? Status { get; init; }
}
