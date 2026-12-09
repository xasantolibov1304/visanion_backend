namespace Visanion.Modules.Interviews.UnitTests.Testimonials;

using Visanion.Modules.Interviews.Application.Testimonials;
using Visanion.Modules.Interviews.Application.Testimonials.SaveMyTestimonial;
using Visanion.Modules.Interviews.Domain.Testimonials;

public class SaveMyTestimonialCommandValidatorTests
{
    private readonly SaveMyTestimonialCommandValidator _validator = new();

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public void Validate_AcceptsARatingFromOneToFive(int rating) =>
        Assert.True(_validator.Validate(new SaveMyTestimonialCommand(rating, "Helpful", true)).IsValid);

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Validate_RejectsARatingOutsideOneToFive(int rating) =>
        Assert.Equal(
            TestimonialErrors.RatingInvalid.Code,
            Assert.Single(_validator.Validate(new SaveMyTestimonialCommand(rating, "Helpful", true)).Errors).ErrorCode);

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_RejectsEmptyText(string text) =>
        Assert.Equal(
            TestimonialErrors.TextEmpty.Code,
            Assert.Single(_validator.Validate(new SaveMyTestimonialCommand(5, text, true)).Errors).ErrorCode);

    [Fact]
    public void Validate_RejectsTooLongText() =>
        Assert.Equal(
            TestimonialErrors.TextTooLong.Code,
            Assert.Single(_validator.Validate(
                new SaveMyTestimonialCommand(5, new string('a', TestimonialLimits.TextMaxLength + 1), true)).Errors).ErrorCode);
}
