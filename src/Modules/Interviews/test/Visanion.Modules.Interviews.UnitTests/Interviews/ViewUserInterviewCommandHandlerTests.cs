namespace Visanion.Modules.Interviews.UnitTests.Interviews;

using Visanion.Modules.Interviews.Application.Abstractions.Auditing;
using Visanion.Modules.Interviews.Application.Interviews.ViewUserInterview;
using Visanion.Modules.Interviews.Domain.Interviews;

public class ViewUserInterviewCommandHandlerTests
{
    private readonly FakeInterviewRepository _interviews = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeAuditLog _auditLog;
    private readonly FakeDbConnectionFactory _database;

    public ViewUserInterviewCommandHandlerTests()
    {
        _auditLog = new FakeAuditLog(_unitOfWork);
        _database = new FakeDbConnectionFactory(_unitOfWork);
    }

    [Fact]
    public async Task Handle_RecordsTheViewForTheOwnerAndSavesItBeforeReading()
    {
        var ownerId = Guid.NewGuid();
        var interview = _interviews.AddInProgress(ownerId);

        await Assert.ThrowsAsync<DatabaseReachedException>(() =>
            Handler().Handle(new ViewUserInterviewCommand(interview.Id), default));

        Assert.Equal((ownerId, AuditedResources.Interview, interview.Id), Assert.Single(_auditLog.Views));
        Assert.Equal(1, _database.SaveCountWhenOpened);
    }

    [Fact]
    public async Task Handle_WhenTheInterviewDoesNotExist_ReportsNotFoundWithoutAuditing()
    {
        var result = await Handler().Handle(new ViewUserInterviewCommand(Guid.NewGuid()), default);

        Assert.Equal(InterviewErrors.NotFound, result.Error);
        Assert.Empty(_auditLog.Views);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private ViewUserInterviewCommandHandler Handler() => new(_unitOfWork, _interviews, _auditLog, _database);
}
