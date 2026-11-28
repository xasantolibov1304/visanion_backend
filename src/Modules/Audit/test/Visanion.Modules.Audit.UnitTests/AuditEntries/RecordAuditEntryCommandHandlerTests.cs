namespace Visanion.Modules.Audit.UnitTests.AuditEntries;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Audit.Application.AuditEntries.RecordAuditEntry;

public class RecordAuditEntryCommandHandlerTests
{
    private readonly FakeAuditEntryRepository _entries = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    private readonly RecordAuditEntryCommand _command = new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        Guid.NewGuid(),
        "Documents",
        "Document",
        Guid.NewGuid(),
        new DateTime(2026, 1, 1, 8, 0, 0, DateTimeKind.Utc));

    [Fact]
    public async Task Handle_RecordsWhoViewedWhatAndWhen()
    {
        var result = await Handler().Handle(_command, default);

        Assert.True(result.IsSuccess);
        var entry = Assert.Single(_entries.Entries);
        Assert.Equal(_command.EntryId, entry.Id);
        Assert.Equal(_command.AdminId, entry.AdminId);
        Assert.Equal(_command.UserId, entry.UserId);
        Assert.Equal("Document", entry.Resource);
        Assert.Equal(_command.ResourceId, entry.ResourceId);
        Assert.Equal(_command.OccurredOnUtc, entry.OccurredOnUtc);
        Assert.Equal(_clock.UtcNow, entry.RecordedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheEventIsDeliveredTwice_RecordsItOnce()
    {
        await Handler().Handle(_command, default);
        var result = await Handler().Handle(_command, default);

        Assert.True(result.IsSuccess);
        Assert.Single(_entries.Entries);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    private RecordAuditEntryCommandHandler Handler() => new(_unitOfWork, _entries, _clock);
}
