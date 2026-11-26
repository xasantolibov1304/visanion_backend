namespace Visanion.Modules.Catalog.UnitTests.PromptVersions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.PromptVersions.CreatePromptVersion;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreatePromptVersionCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakePromptVersionRepository _versions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_CreatesTheFirstVersionAsADraft()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");

        var result = await Handler().Handle(Command(visaType.Id, PromptPurpose.InterviewConsul), default);

        Assert.True(result.IsSuccess);
        var version = Assert.Single(_versions.Versions);
        Assert.Equal(1, version.Version);
        Assert.Equal(PromptVersionStatus.Draft, version.Status);
        Assert.Equal("Act as a consular officer.", version.Text);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_NumbersVersionsPerPurposeAndVisaType()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        _versions.AddDraft(visaType.Id, 1);
        _versions.AddDraft(visaType.Id, 2);
        _versions.AddDraft(visaType.Id, 1, PromptPurpose.InterviewFeedback);

        var result = await Handler().Handle(Command(visaType.Id, PromptPurpose.InterviewConsul), default);

        Assert.Equal(3, _versions.Versions.Single(version => version.Id == result.Data).Version);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsVisaTypeNotFound()
    {
        var result = await Handler().Handle(Command(Guid.NewGuid(), PromptPurpose.InterviewConsul), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static CreatePromptVersionCommand Command(Guid visaTypeId, PromptPurpose purpose) =>
        new(purpose, visaTypeId, " Act as a consular officer. ", "Stricter follow-up questions");

    private CreatePromptVersionCommandHandler Handler() => new(_unitOfWork, _versions, _visaTypes, _clock);
}
