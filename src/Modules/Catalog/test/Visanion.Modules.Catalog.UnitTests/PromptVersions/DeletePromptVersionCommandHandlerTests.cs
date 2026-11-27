namespace Visanion.Modules.Catalog.UnitTests.PromptVersions;

using Visanion.Modules.Catalog.Application.PromptVersions.DeletePromptVersion;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public class DeletePromptVersionCommandHandlerTests
{
    private readonly FakePromptVersionRepository _versions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_DeletesADraft()
    {
        var draft = _versions.AddDraft(Guid.NewGuid(), 1);

        var result = await Handler().Handle(new DeletePromptVersionCommand(draft.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_versions.Versions);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVersionIsActive_KeepsIt()
    {
        var version = _versions.AddDraft(Guid.NewGuid(), 1);
        version.Activate(TestData.CreatedOnUtc);

        var result = await Handler().Handle(new DeletePromptVersionCommand(version.Id), default);

        Assert.Equal(PromptVersionErrors.NotDeletable, result.Error);
        Assert.Single(_versions.Versions);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVersionWasRetired_KeepsIt()
    {
        var version = _versions.AddDraft(Guid.NewGuid(), 1);
        version.Activate(TestData.CreatedOnUtc);
        version.Retire(TestData.CreatedOnUtc);

        var result = await Handler().Handle(new DeletePromptVersionCommand(version.Id), default);

        Assert.Equal(PromptVersionErrors.NotDeletable, result.Error);
        Assert.Single(_versions.Versions);
    }

    [Fact]
    public async Task Handle_WhenTheVersionIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(new DeletePromptVersionCommand(Guid.NewGuid()), default);

        Assert.Equal(PromptVersionErrors.NotFound, result.Error);
    }

    private DeletePromptVersionCommandHandler Handler() => new(_unitOfWork, _versions);
}
