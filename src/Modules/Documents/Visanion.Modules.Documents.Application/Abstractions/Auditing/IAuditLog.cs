namespace Visanion.Modules.Documents.Application.Abstractions.Auditing;

public interface IAuditLog
{
    void RecordView(Guid userId, string resource, Guid resourceId);
}
