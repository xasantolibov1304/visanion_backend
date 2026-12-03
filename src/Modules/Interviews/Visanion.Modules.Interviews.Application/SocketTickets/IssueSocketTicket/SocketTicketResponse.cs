namespace Visanion.Modules.Interviews.Application.SocketTickets.IssueSocketTicket;

public sealed record SocketTicketResponse(string Ticket, DateTime ExpiresOnUtc);
