namespace Visanion.Modules.Interviews.UnitTests.SocketTickets;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Interviews.Application.SocketTickets.PurgeExpiredSocketTickets;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public class PurgeExpiredSocketTicketsCommandHandlerTests
{
    private readonly FakeSocketTicketRepository _tickets = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_DeletesOnlyExpiredTickets()
    {
        _tickets.Insert(Ticket("expired", TimeSpan.FromSeconds(-1)));
        var live = Ticket("live", TimeSpan.FromSeconds(30));
        _tickets.Insert(live);

        var result = await new PurgeExpiredSocketTicketsCommandHandler(_tickets, _clock)
            .Handle(new PurgeExpiredSocketTicketsCommand(), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(live, Assert.Single(_tickets.Tickets));
    }

    private SocketTicket Ticket(string hash, TimeSpan lifetime) =>
        SocketTicket.Issue(hash, Guid.NewGuid(), Guid.NewGuid(), SocketTicketPurpose.LiveInterview, lifetime, _clock.UtcNow);
}
