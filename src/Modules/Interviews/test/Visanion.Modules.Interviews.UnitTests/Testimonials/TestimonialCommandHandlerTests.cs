namespace Visanion.Modules.Interviews.UnitTests.Testimonials;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Testimonials.ApproveTestimonial;
using Visanion.Modules.Interviews.Application.Testimonials.DeleteMyTestimonial;
using Visanion.Modules.Interviews.Application.Testimonials.RejectTestimonial;
using Visanion.Modules.Interviews.Domain.Testimonials;

public class TestimonialCommandHandlerTests
{
    private readonly FakeTestimonialRepository _testimonials = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Approve_PublishesTheTestimonial()
    {
        var testimonial = _testimonials.Add(Guid.NewGuid());

        var result = await new ApproveTestimonialCommandHandler(_unitOfWork, _testimonials, _clock)
            .Handle(new ApproveTestimonialCommand(testimonial.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(TestimonialStatus.Approved, testimonial.Status);
        Assert.Equal(_clock.UtcNow, testimonial.ModeratedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Reject_WhenTheTestimonialIsMissing_ReportsNotFound()
    {
        var result = await new RejectTestimonialCommandHandler(_unitOfWork, _testimonials, _clock)
            .Handle(new RejectTestimonialCommand(Guid.NewGuid()), default);

        Assert.Equal(TestimonialErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteMine_RemovesOnlyTheCurrentUsersTestimonial()
    {
        _testimonials.Add(_currentUser.UserId);
        var other = _testimonials.Add(Guid.NewGuid());

        var result = await new DeleteMyTestimonialCommandHandler(_unitOfWork, _testimonials, _currentUser)
            .Handle(new DeleteMyTestimonialCommand(), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(other, Assert.Single(_testimonials.Testimonials));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task DeleteMine_WhenOnlyAnotherUserHasOne_ReportsNotFound()
    {
        _testimonials.Add(Guid.NewGuid());

        var result = await new DeleteMyTestimonialCommandHandler(_unitOfWork, _testimonials, _currentUser)
            .Handle(new DeleteMyTestimonialCommand(), default);

        Assert.Equal(TestimonialErrors.NotFound, result.Error);
        Assert.Single(_testimonials.Testimonials);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }
}
