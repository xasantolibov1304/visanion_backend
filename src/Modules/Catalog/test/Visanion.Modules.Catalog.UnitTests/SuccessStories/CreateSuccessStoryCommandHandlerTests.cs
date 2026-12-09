namespace Visanion.Modules.Catalog.UnitTests.SuccessStories;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.SuccessStories.CreateSuccessStory;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreateSuccessStoryCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeSuccessStoryRepository _stories = new();
    private readonly FakeUnitOfWork _unitOfWork = new();

    [Fact]
    public async Task Handle_CreatesAStoryWithItsTranslations()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");

        var result = await Handler().Handle(Command(visaType.Id), default);

        Assert.True(result.IsSuccess);
        var story = Assert.Single(_stories.Stories);
        Assert.Equal(result.Data, story.Id);
        Assert.True(story.IsPublished);
        var english = Assert.Single(story.Texts, text => text.Locale == "en");
        Assert.Equal("Tashkent", english.City);
        Assert.Equal("Visa approved", english.Title);
        Assert.Equal(2, story.Texts.Count);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsVisaTypeNotFound()
    {
        var result = await Handler().Handle(Command(Guid.NewGuid()), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Empty(_stories.Stories);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenPublishedWithoutConsent_ReportsConsentMissing()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");

        var result = await Handler().Handle(Command(visaType.Id) with { HasApplicantConsent = false }, default);

        Assert.Equal(SuccessStoryErrors.ConsentMissing, result.Error);
        Assert.Empty(_stories.Stories);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    internal static CreateSuccessStoryCommand Command(Guid visaTypeId) =>
        new(
            visaTypeId,
            1,
            true,
            true,
            new Dictionary<string, string> { ["en"] = " Tashkent ", ["uz"] = "Toshkent" },
            new Dictionary<string, string> { ["en"] = "Visa approved", ["uz"] = "Viza tasdiqlandi" },
            new Dictionary<string, string> { ["en"] = "Practised for two weeks.", ["uz"] = "Ikki hafta mashq qildim." });

    private CreateSuccessStoryCommandHandler Handler() => new(_unitOfWork, _stories, _visaTypes, new FakeClock());
}
