namespace Visanion.Modules.Interviews.UnitTests.SocketTickets;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.SocketTickets;
using Visanion.Modules.Interviews.Application.SocketTickets.RedeemSocketTicket;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public class RedeemSocketTicketCommandHandlerTests
{
    private const string Token = "a-random-ticket-value-that-is-long-enough-for-tests";
    private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(60);

    private readonly FakeSocketTicketRepository _tickets = new();
    private readonly FakeClock _clock = new();
    private readonly Guid _userId = Guid.NewGuid();
    private readonly Guid _interviewId = Guid.NewGuid();

    [Fact]
    public async Task Handle_RunsAsTheUserTheTicketWasIssuedTo()
    {
        Issue(SocketTicketPurpose.LiveInterview);

        var result = await Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.LiveInterview), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(_userId, result.Data);
        Assert.Empty(_tickets.Tickets);
    }

    [Fact]
    public async Task Handle_WhenTheTicketIsUsedTwice_RejectsTheSecondUse()
    {
        Issue(SocketTicketPurpose.FeedbackDiscussion);

        var first = await Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.FeedbackDiscussion), default);
        var second = await Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.FeedbackDiscussion), default);

        Assert.True(first.IsSuccess);
        Assert.Equal(SocketTicketErrors.Invalid, second.Error);
    }

    [Fact]
    public async Task Handle_WhenTheTicketHasExpired_RejectsAndDeletesIt()
    {
        Issue(SocketTicketPurpose.LiveInterview);
        _clock.UtcNow = _clock.UtcNow.Add(Lifetime);

        var result = await Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.LiveInterview), default);

        Assert.Equal(SocketTicketErrors.Invalid, result.Error);
        Assert.Empty(_tickets.Tickets);
    }

    [Fact]
    public async Task Handle_WhenTheTicketWasIssuedForAnotherInterview_RejectsAndBurnsIt()
    {
        Issue(SocketTicketPurpose.LiveInterview);

        var wrong = await Handler().Handle(Redeem(Guid.NewGuid(), SocketTicketPurpose.LiveInterview), default);
        var retry = await Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.LiveInterview), default);

        Assert.Equal(SocketTicketErrors.Invalid, wrong.Error);
        Assert.Equal(SocketTicketErrors.Invalid, retry.Error);
    }

    [Fact]
    public async Task Handle_WhenTheTicketWasIssuedForAnotherPurpose_Rejects()
    {
        Issue(SocketTicketPurpose.FeedbackDiscussion);

        var result = await Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.LiveInterview), default);

        Assert.Equal(SocketTicketErrors.Invalid, result.Error);
    }

    [Fact]
    public async Task Handle_WhenTheTicketIsUnknown_Rejects()
    {
        Issue(SocketTicketPurpose.LiveInterview);

        var result = await Handler().Handle(
            new RedeemSocketTicketCommand("not-a-ticket", _interviewId, SocketTicketPurpose.LiveInterview),
            default);

        Assert.Equal(SocketTicketErrors.Invalid, result.Error);
        Assert.Single(_tickets.Tickets);
    }

    [Fact]
    public async Task Handle_WhenTwoRequestsRedeemTheSameTicketAtOnce_OnlyOneSucceeds()
    {
        Issue(SocketTicketPurpose.LiveInterview);
        _tickets.HoldReadsUntil(readers: 2);

        var results = await Task.WhenAll(
            Task.Run(() => Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.LiveInterview), default)),
            Task.Run(() => Handler().Handle(Redeem(_interviewId, SocketTicketPurpose.LiveInterview), default)));

        Assert.Single(results, result => result.IsSuccess);
        Assert.Single(results, result => result.Error == SocketTicketErrors.Invalid);
    }

    private void Issue(SocketTicketPurpose purpose) =>
        _tickets.Insert(SocketTicket.Issue(SocketTicketToken.Hash(Token), _userId, _interviewId, purpose, Lifetime, _clock.UtcNow));

    private static RedeemSocketTicketCommand Redeem(Guid interviewId, SocketTicketPurpose purpose) =>
        new(Token, interviewId, purpose);

    private RedeemSocketTicketCommandHandler Handler() => new(_tickets, _clock);
}
