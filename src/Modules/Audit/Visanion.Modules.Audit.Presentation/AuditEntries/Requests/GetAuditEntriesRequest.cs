namespace Visanion.Modules.Audit.Presentation.AuditEntries.Requests;

internal sealed record GetAuditEntriesRequest
{
    public int? First { get; init; }
    public int? Rows { get; init; }
    public string? SortField { get; init; }
    public int? SortOrder { get; init; }

    public Guid? AdminId { get; init; }
    public Guid? UserId { get; init; }
    public Guid? ResourceId { get; init; }
}
