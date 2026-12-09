namespace Visanion.Modules.Interviews.Presentation.Testimonials.Requests;

internal sealed record SaveMyTestimonialRequest
{
    public int Rating { get; init; }
    public string Text { get; init; } = string.Empty;
    public bool ShowPublicly { get; init; }
}
