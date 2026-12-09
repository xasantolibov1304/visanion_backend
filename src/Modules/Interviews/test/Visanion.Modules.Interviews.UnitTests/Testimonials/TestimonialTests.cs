namespace Visanion.Modules.Interviews.UnitTests.Testimonials;

using Visanion.Modules.Interviews.Domain.Testimonials;

public class TestimonialTests
{
    [Fact]
    public void Write_SendsAnApprovedTestimonialBackToModeration()
    {
        var testimonial = Testimonial.Create(Guid.NewGuid(), TestData.StartedOnUtc);
        testimonial.Write(5, "Great", true, TestData.StartedOnUtc);
        testimonial.Approve(TestData.StartedOnUtc.AddHours(1));

        testimonial.Write(4, "Still great", true, TestData.StartedOnUtc.AddDays(1));

        Assert.Equal(TestimonialStatus.Pending, testimonial.Status);
        Assert.Null(testimonial.ModeratedOnUtc);
        Assert.Equal(4, testimonial.Rating);
    }

    [Fact]
    public void Reject_RecordsTheModeration()
    {
        var testimonial = Testimonial.Create(Guid.NewGuid(), TestData.StartedOnUtc);
        var moderatedOnUtc = TestData.StartedOnUtc.AddHours(2);

        testimonial.Reject(moderatedOnUtc);

        Assert.Equal(TestimonialStatus.Rejected, testimonial.Status);
        Assert.Equal(moderatedOnUtc, testimonial.ModeratedOnUtc);
    }
}
