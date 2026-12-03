namespace Visanion.Modules.Interviews.Presentation.SocketTickets.Requests;

using Visanion.Modules.Interviews.Domain.SocketTickets;

internal sealed record IssueSocketTicketRequest
{
    public SocketTicketPurpose Purpose { get; init; }
}
