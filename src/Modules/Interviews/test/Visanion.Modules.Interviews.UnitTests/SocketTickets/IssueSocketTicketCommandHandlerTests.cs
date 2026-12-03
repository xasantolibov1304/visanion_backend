namespace Visanion.Modules.Interviews.UnitTests.SocketTickets;

using Microsoft.Extensions.Options;
using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.SocketTickets;
using Visanion.Modules.Interviews.Application.SocketTickets.IssueSocketTicket;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public class IssueSocketTicketCommandHandlerTests
{
    private const int TicketSeconds = 60;
    private const int MinimumTicketLength = 43;

    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeSocketTicketRepository _tickets = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeCurrentUser _currentUser = new();
    private readonly FakeClock _clock = new();

    [Theory]
    [InlineData(SocketTicketPurpose.LiveInterview)]
    [InlineData(SocketTicketPurpose.FeedbackDiscussion)]
    public async Task Handle_IssuesATicketBoundToTheUserInterviewAndPurpose(SocketTicketPurpose purpose)
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var result = await Handler().Handle(new IssueSocketTicketCommand(interview.Id, purpose), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(_clock.UtcNow.AddSeconds(TicketSeconds), result.Data.ExpiresOnUtc);
        var ticket = Assert.Single(_tickets.Tickets);
        Assert.Equal(_currentUser.UserId, ticket.UserId);
        Assert.Equal(interview.Id, ticket.InterviewId);
        Assert.Equal(purpose, ticket.Purpose);
        Assert.Equal(result.Data.ExpiresOnUtc, ticket.ExpiresOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_StoresOnlyTheHashOfARandomUrlSafeTicket()
    {
        var interview = _interviews.AddInProgress(_currentUser.UserId);

        var first = await Handler().Handle(new IssueSocketTicketCommand(interview.Id, SocketTicketPurpose.LiveInterview), default);
        var second = await Handler().Handle(new IssueSocketTicketCommand(interview.Id, SocketTicketPurpose.LiveInterview), default);

        Assert.NotEqual(first.Data.Ticket, second.Data.Ticket);
        Assert.True(first.Data.Ticket.Length >= MinimumTicketLength);
        Assert.Matches("^[A-Za-z0-9_-]+$", first.Data.Ticket);
        Assert.DoesNotContain(_tickets.Tickets, ticket => ticket.TokenHash == first.Data.Ticket);
        Assert.Contains(_tickets.Tickets, ticket => ticket.TokenHash == SocketTicketToken.Hash(first.Data.Ticket));
    }

    [Fact]
    public async Task Handle_WhenAnotherUserOwnsTheInterview_ReportsNotFound()
    {
        var interview = _interviews.AddInProgress(Guid.NewGuid());

        var result = await Handler().Handle(new IssueSocketTicketCommand(interview.Id, SocketTicketPurpose.LiveInterview), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Empty(_tickets.Tickets);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewDoesNotExist_ReportsNotFound()
    {
        var result = await Handler().Handle(new IssueSocketTicketCommand(Guid.NewGuid(), SocketTicketPurpose.FeedbackDiscussion), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private IssueSocketTicketCommandHandler Handler() =>
        new(
            _unitOfWork,
            _interviews,
            _tickets,
            _currentUser,
            _clock,
            Options.Create(new InterviewOptions { SocketTicketSeconds = TicketSeconds }));
}
