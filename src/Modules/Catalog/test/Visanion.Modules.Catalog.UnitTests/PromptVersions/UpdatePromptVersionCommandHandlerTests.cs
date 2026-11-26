namespace Visanion.Modules.Catalog.UnitTests.PromptVersions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.PromptVersions.UpdatePromptVersion;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public class UpdatePromptVersionCommandHandlerTests
{
    private readonly FakePromptVersionRepository _versions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_EditsADraft()
    {
        var draft = _versions.AddDraft(Guid.NewGuid(), 1);

        var result = await Handler().Handle(new UpdatePromptVersionCommand(draft.Id, "New text", "New description"), default);

        Assert.True(result.IsSuccess);
        Assert.Equal("New text", draft.Text);
        Assert.Equal(_clock.UtcNow, draft.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVersionWasActivated_ReportsNotDraft()
    {
        var version = _versions.AddDraft(Guid.NewGuid(), 1);
        version.Activate(TestData.CreatedOnUtc);

        var result = await Handler().Handle(new UpdatePromptVersionCommand(version.Id, "New text", "New description"), default);

        Assert.Equal(PromptVersionErrors.NotDraft, result.Error);
        Assert.Equal("You are a consular officer.", version.Text);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVersionIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(new UpdatePromptVersionCommand(Guid.NewGuid(), "Text", "Description"), default);

        Assert.Equal(PromptVersionErrors.NotFound, result.Error);
    }

    private UpdatePromptVersionCommandHandler Handler() => new(_unitOfWork, _versions, _clock);
}
