namespace Visanion.Modules.Audit.Application.AuditEntries.RecordAuditEntry;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Audit.Application.Abstractions.Data;
using Visanion.Modules.Audit.Domain.AuditEntries;

public sealed record RecordAuditEntryCommand(
    Guid EntryId,
    Guid AdminId,
    Guid UserId,
    string SourceModule,
    string Resource,
    Guid ResourceId,
    DateTime OccurredOnUtc) : ICommand;

internal sealed class RecordAuditEntryCommandHandler(
    IUnitOfWork unitOfWork,
    IAuditEntryRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RecordAuditEntryCommand>
{
    public async Task<Result> Handle(RecordAuditEntryCommand request, CancellationToken cancellationToken)
    {
        if (await repository.ExistsAsync(request.EntryId, cancellationToken))
        {
            return Result.Success();
        }

        repository.Insert(AuditEntry.RecordView(
            request.EntryId,
            request.AdminId,
            request.UserId,
            request.SourceModule,
            request.Resource,
            request.ResourceId,
            request.OccurredOnUtc,
            dateTimeProvider.UtcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
