namespace Visanion.Modules.Interviews.Domain.SocketTickets;

public sealed class SocketTicket
{
    public Guid Id { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public Guid InterviewId { get; set; }
    public SocketTicketPurpose Purpose { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime ExpiresOnUtc { get; set; }

    public static SocketTicket Issue(
        string tokenHash,
        Guid userId,
        Guid interviewId,
        SocketTicketPurpose purpose,
        TimeSpan lifetime,
        DateTime utcNow) =>
        new()
        {
            Id = Guid.NewGuid(),
            TokenHash = tokenHash,
            UserId = userId,
            InterviewId = interviewId,
            Purpose = purpose,
            CreatedOnUtc = utcNow,
            ExpiresOnUtc = utcNow.Add(lifetime)
        };

    public bool Admits(Guid interviewId, SocketTicketPurpose purpose, DateTime utcNow) =>
        InterviewId == interviewId && Purpose == purpose && utcNow < ExpiresOnUtc;
}
