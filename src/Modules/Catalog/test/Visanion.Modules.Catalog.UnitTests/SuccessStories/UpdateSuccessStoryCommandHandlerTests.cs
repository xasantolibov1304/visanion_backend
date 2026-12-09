namespace Visanion.Modules.Catalog.UnitTests.SuccessStories;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.SuccessStories.UpdateSuccessStory;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class UpdateSuccessStoryCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeSuccessStoryRepository _stories = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_ChangesTheStory()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "B1/B2");
        var story = _stories.Add(Guid.NewGuid());

        var result = await Handler().Handle(Command(story.Id, visaType.Id) with { SortOrder = 7, IsPublished = false }, default);

        Assert.True(result.IsSuccess);
        Assert.Equal(visaType.Id, story.VisaTypeId);
        Assert.Equal(7, story.SortOrder);
        Assert.False(story.IsPublished);
        Assert.Equal("Samarkand", Assert.Single(story.Texts).City);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheStoryIsMissing_ReportsNotFound()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");

        var result = await Handler().Handle(Command(Guid.NewGuid(), visaType.Id), default);

        Assert.Equal(SuccessStoryErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsVisaTypeNotFound()
    {
        var story = _stories.Add(Guid.NewGuid());

        var result = await Handler().Handle(Command(story.Id, Guid.NewGuid()), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenConsentIsWithdrawnButTheStoryStaysPublished_ReportsConsentMissing()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        var story = _stories.Add(visaType.Id);

        var result = await Handler().Handle(Command(story.Id, visaType.Id) with { HasApplicantConsent = false }, default);

        Assert.Equal(SuccessStoryErrors.ConsentMissing, result.Error);
        Assert.Equal("Tashkent", Assert.Single(story.Texts).City);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private static UpdateSuccessStoryCommand Command(Guid id, Guid visaTypeId) =>
        new(
            id,
            visaTypeId,
            1,
            true,
            true,
            TestData.English("Samarkand"),
            TestData.English("Visa approved"),
            TestData.English("Practised every evening."));

    private UpdateSuccessStoryCommandHandler Handler() => new(_unitOfWork, _stories, _visaTypes, new FakeClock());
}
