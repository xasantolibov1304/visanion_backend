namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Modules.Interviews.Application.Interviews.DeleteInterviewsDataForUser;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public class DeleteInterviewsDataForUserCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeSocketTicketRepository _socketTickets = new();
    private readonly FakeTestimonialRepository _testimonials = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_DeletesOnlyTheUsersInterviews()
    {
        var userId = Guid.NewGuid();
        _interviews.AddInProgress(userId);
        var other = _interviews.AddInProgress(Guid.NewGuid());
        _socketTickets.Insert(SocketTicket.Issue("hash-1", userId, Guid.NewGuid(), SocketTicketPurpose.LiveInterview, TimeSpan.FromMinutes(1), TestData.StartedOnUtc));
        var otherTicket = SocketTicket.Issue("hash-2", other.UserId, other.Id, SocketTicketPurpose.LiveInterview, TimeSpan.FromMinutes(1), TestData.StartedOnUtc);
        _socketTickets.Insert(otherTicket);
        _testimonials.Add(userId);
        var otherTestimonial = _testimonials.Add(other.UserId);

        var result = await Handler().Handle(new DeleteInterviewsDataForUserCommand(userId), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(other, Assert.Single(_interviews.Interviews));
        Assert.Equal(otherTicket, Assert.Single(_socketTickets.Tickets));
        Assert.Equal(otherTestimonial, Assert.Single(_testimonials.Testimonials));
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheUserHasNoInterviews_Succeeds()
    {
        var result = await Handler().Handle(new DeleteInterviewsDataForUserCommand(Guid.NewGuid()), default);

        Assert.True(result.IsSuccess);
    }

    private DeleteInterviewsDataForUserCommandHandler Handler() => new(_unitOfWork, _interviews, _socketTickets, _testimonials);
}
