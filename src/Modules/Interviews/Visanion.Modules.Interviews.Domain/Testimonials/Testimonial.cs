namespace Visanion.Modules.Interviews.Domain.Testimonials;

public sealed class Testimonial
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool ShowPublicly { get; set; }
    public string AuthorName { get; set; } = string.Empty;
    public string CountryCode { get; set; } = string.Empty;
    public string VisaTypeCode { get; set; } = string.Empty;
    public TestimonialStatus Status { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
    public DateTime? ModeratedOnUtc { get; set; }

    public static Testimonial Create(Guid userId, DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Status = TestimonialStatus.Pending,
            CreatedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public void Write(int rating, string text, bool showPublicly, DateTime utcNow)
    {
        Rating = rating;
        Text = text;
        ShowPublicly = showPublicly;
        Status = TestimonialStatus.Pending;
        ModeratedOnUtc = null;
        UpdatedOnUtc = utcNow;
    }

    public void Attribute(string authorName, string countryCode, string visaTypeCode)
    {
        AuthorName = authorName;
        CountryCode = countryCode;
        VisaTypeCode = visaTypeCode;
    }

    public void Approve(DateTime utcNow) => Moderate(TestimonialStatus.Approved, utcNow);

    public void Reject(DateTime utcNow) => Moderate(TestimonialStatus.Rejected, utcNow);

    private void Moderate(TestimonialStatus status, DateTime utcNow)
    {
        Status = status;
        ModeratedOnUtc = utcNow;
    }
}
