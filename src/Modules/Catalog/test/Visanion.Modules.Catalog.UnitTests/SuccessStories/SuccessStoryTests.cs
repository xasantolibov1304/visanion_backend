namespace Visanion.Modules.Catalog.UnitTests.SuccessStories;

using Visanion.Modules.Catalog.Domain.SuccessStories;

public class SuccessStoryTests
{
    [Fact]
    public void Create_WhenPublishedWithoutConsent_ReportsConsentMissing()
    {
        var result = SuccessStory.Create(Guid.NewGuid(), 1, hasApplicantConsent: false, isPublished: true, TestData.CreatedOnUtc);

        Assert.Equal(SuccessStoryErrors.ConsentMissing, result.Error);
    }

    [Fact]
    public void Create_AllowsADraftWithoutConsent()
    {
        var result = SuccessStory.Create(Guid.NewGuid(), 1, hasApplicantConsent: false, isPublished: false, TestData.CreatedOnUtc);

        Assert.True(result.IsSuccess);
        Assert.False(result.Data.IsPublished);
    }

    [Fact]
    public void Change_WhenConsentIsWithdrawnFromAPublishedStory_KeepsTheStoryUnchanged()
    {
        var story = SuccessStory.Create(Guid.NewGuid(), 1, true, true, TestData.CreatedOnUtc).Data;

        var result = story.Change(story.VisaTypeId, 2, hasApplicantConsent: false, isPublished: true, TestData.CreatedOnUtc.AddDays(1));

        Assert.Equal(SuccessStoryErrors.ConsentMissing, result.Error);
        Assert.True(story.HasApplicantConsent);
        Assert.Equal(1, story.SortOrder);
    }

    [Fact]
    public void Rewrite_ReplacesTheLanguages()
    {
        var story = SuccessStory.Create(Guid.NewGuid(), 1, true, false, TestData.CreatedOnUtc).Data;
        story.Rewrite(Texts("en", "uz"), Texts("en", "uz"), Texts("en", "uz"));

        story.Rewrite(Texts("en", "ru"), Texts("en", "ru"), Texts("en", "ru"));

        Assert.Equal(["en", "ru"], story.Texts.Select(text => text.Locale).Order());
    }

    [Fact]
    public void AttachImage_GivesEveryImageANewKey()
    {
        var story = SuccessStory.Create(Guid.NewGuid(), 1, true, false, TestData.CreatedOnUtc).Data;

        var first = story.AttachImage(TestData.CreatedOnUtc);
        var second = story.AttachImage(TestData.CreatedOnUtc);

        Assert.NotEqual(first, second);
        Assert.Equal(second, story.ImageKey);
        Assert.StartsWith($"success-stories/{story.Id:N}/", second);
    }

    private static Dictionary<string, string> Texts(params string[] locales) =>
        locales.ToDictionary(locale => locale, locale => $"text {locale}");
}
