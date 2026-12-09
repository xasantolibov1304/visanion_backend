namespace Visanion.Modules.Interviews.UnitTests.Testimonials;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Testimonials.SaveMyTestimonial;
using Visanion.Modules.Interviews.Domain.Testimonials;

public class SaveMyTestimonialCommandHandlerTests
{
    private readonly FakeTestimonialRepository _testimonials = new();
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeUsersService _users = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    public SaveMyTestimonialCommandHandlerTests()
    {
        _users.PublicNames[_currentUser.UserId] = "Aziza K.";
    }

    [Fact]
    public async Task Handle_CreatesAPendingTestimonialForTheLatestInterview()
    {
        _interviews.AddFinished(_currentUser.UserId);

        var result = await Handler().Handle(new SaveMyTestimonialCommand(5, "  Very helpful.  ", true), default);

        Assert.True(result.IsSuccess);
        var testimonial = Assert.Single(_testimonials.Testimonials);
        Assert.Equal(_currentUser.UserId, testimonial.UserId);
        Assert.Equal(TestimonialStatus.Pending, testimonial.Status);
        Assert.Equal("Very helpful.", testimonial.Text);
        Assert.Equal("Aziza K.", testimonial.AuthorName);
        Assert.Equal("US", testimonial.CountryCode);
        Assert.Equal("F-1", testimonial.VisaTypeCode);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheUserAlreadyHasOne_UpdatesItAndSendsItBackToModeration()
    {
        _interviews.AddFinished(_currentUser.UserId);
        var existing = _testimonials.Add(_currentUser.UserId);
        existing.Approve(TestData.StartedOnUtc);

        var result = await Handler().Handle(new SaveMyTestimonialCommand(3, "Changed my mind.", false), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(existing, Assert.Single(_testimonials.Testimonials));
        Assert.Equal(3, existing.Rating);
        Assert.False(existing.ShowPublicly);
        Assert.Equal(TestimonialStatus.Pending, existing.Status);
    }

    [Fact]
    public async Task Handle_WhenNoInterviewIsFinished_ReportsInterviewRequired()
    {
        _interviews.AddInProgress(_currentUser.UserId);
        _interviews.AddFinished(Guid.NewGuid());

        var result = await Handler().Handle(new SaveMyTestimonialCommand(5, "Great", true), default);

        Assert.Equal(TestimonialErrors.InterviewRequired, result.Error);
        Assert.Empty(_testimonials.Testimonials);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheUserIsUnknown_ReportsTheUsersError()
    {
        _users.PublicNames.Clear();
        _interviews.AddFinished(_currentUser.UserId);

        var result = await Handler().Handle(new SaveMyTestimonialCommand(5, "Great", true), default);

        Assert.True(result.IsFailure);
        Assert.Empty(_testimonials.Testimonials);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private SaveMyTestimonialCommandHandler Handler() =>
        new(_unitOfWork, _testimonials, _interviews, _users, _currentUser, new FakeClock());
}
