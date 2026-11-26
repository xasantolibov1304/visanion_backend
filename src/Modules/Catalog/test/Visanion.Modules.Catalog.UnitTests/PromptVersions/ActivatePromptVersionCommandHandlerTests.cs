namespace Visanion.Modules.Catalog.UnitTests.PromptVersions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.PromptVersions.ActivatePromptVersion;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public class ActivatePromptVersionCommandHandlerTests
{
    private readonly FakePromptVersionRepository _versions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();
    private readonly Guid _visaTypeId = Guid.NewGuid();

    [Fact]
    public async Task Handle_ActivatesTheVersionAndRetiresThePreviousOne()
    {
        var previous = _versions.AddDraft(_visaTypeId, 1);
        previous.Activate(TestData.CreatedOnUtc);
        var next = _versions.AddDraft(_visaTypeId, 2);

        var result = await Handler().Handle(new ActivatePromptVersionCommand(next.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(PromptVersionStatus.Active, next.Status);
        Assert.Equal(_clock.UtcNow, next.ActivatedOnUtc);
        Assert.Equal(PromptVersionStatus.Retired, previous.Status);
        Assert.Equal(_clock.UtcNow, previous.RetiredOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_LeavesTheActiveVersionOfAnotherPurposeAlone()
    {
        var feedback = _versions.AddDraft(_visaTypeId, 1, PromptPurpose.InterviewFeedback);
        feedback.Activate(TestData.CreatedOnUtc);
        var consul = _versions.AddDraft(_visaTypeId, 1);

        await Handler().Handle(new ActivatePromptVersionCommand(consul.Id), default);

        Assert.Equal(PromptVersionStatus.Active, feedback.Status);
        Assert.Equal(PromptVersionStatus.Active, consul.Status);
    }

    [Fact]
    public async Task Handle_RollsBackToARetiredVersion()
    {
        var first = _versions.AddDraft(_visaTypeId, 1);
        first.Activate(TestData.CreatedOnUtc);
        var second = _versions.AddDraft(_visaTypeId, 2);
        second.Activate(TestData.CreatedOnUtc);
        first.Retire(TestData.CreatedOnUtc);

        var result = await Handler().Handle(new ActivatePromptVersionCommand(first.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(PromptVersionStatus.Active, first.Status);
        Assert.Null(first.RetiredOnUtc);
        Assert.Equal(PromptVersionStatus.Retired, second.Status);
    }

    [Fact]
    public async Task Handle_WhenTheVersionIsAlreadyActive_ReportsAlreadyActive()
    {
        var version = _versions.AddDraft(_visaTypeId, 1);
        version.Activate(TestData.CreatedOnUtc);

        var result = await Handler().Handle(new ActivatePromptVersionCommand(version.Id), default);

        Assert.Equal(PromptVersionErrors.AlreadyActive, result.Error);
        Assert.Equal(PromptVersionStatus.Active, version.Status);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVersionIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(new ActivatePromptVersionCommand(Guid.NewGuid()), default);

        Assert.Equal(PromptVersionErrors.NotFound, result.Error);
    }

    private ActivatePromptVersionCommandHandler Handler() => new(_unitOfWork, _versions, _clock);
}
