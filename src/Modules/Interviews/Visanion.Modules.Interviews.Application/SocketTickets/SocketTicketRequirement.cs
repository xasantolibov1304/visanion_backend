namespace Visanion.Modules.Interviews.Application.SocketTickets;

using Visanion.Modules.Interviews.Domain.SocketTickets;

public sealed record SocketTicketRequirement(SocketTicketPurpose Purpose)
{
    public const string InterviewIdRouteValue = "id";
}
