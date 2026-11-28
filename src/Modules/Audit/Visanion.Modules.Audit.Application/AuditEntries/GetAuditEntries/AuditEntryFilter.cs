namespace Visanion.Modules.Audit.Application.AuditEntries.GetAuditEntries;

public sealed record AuditEntryFilter(Guid? AdminId = null, Guid? UserId = null, Guid? ResourceId = null)
{
    public static readonly AuditEntryFilter None = new();
}
