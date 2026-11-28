namespace Visanion.Modules.Audit.Application.AuditEntries.GetAuditEntries;

public sealed record AuditEntryResponse(
    Guid Id,
    Guid AdminId,
    Guid UserId,
    string SourceModule,
    string Resource,
    Guid ResourceId,
    DateTime OccurredOnUtc);
