namespace Visanion.Modules.Audit.Domain.AuditEntries;

public sealed class AuditEntry
{
    public Guid Id { get; set; }
    public Guid AdminId { get; set; }
    public Guid UserId { get; set; }
    public string SourceModule { get; set; } = string.Empty;
    public string Resource { get; set; } = string.Empty;
    public Guid ResourceId { get; set; }
    public DateTime OccurredOnUtc { get; set; }
    public DateTime RecordedOnUtc { get; set; }

    public static AuditEntry RecordView(
        Guid id,
        Guid adminId,
        Guid userId,
        string sourceModule,
        string resource,
        Guid resourceId,
        DateTime occurredOnUtc,
        DateTime utcNow) =>
        new()
        {
            Id = id,
            AdminId = adminId,
            UserId = userId,
            SourceModule = sourceModule,
            Resource = resource,
            ResourceId = resourceId,
            OccurredOnUtc = occurredOnUtc,
            RecordedOnUtc = utcNow
        };
}
