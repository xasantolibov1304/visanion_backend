namespace Visanion.Modules.Catalog.UnitTests.SuccessStories;

using Visanion.Common.Application.Localization;
using Visanion.Modules.Catalog.Application.SuccessStories;
using Visanion.Modules.Catalog.Application.SuccessStories.CreateSuccessStory;
using Visanion.Modules.Catalog.Application.SuccessStories.UploadSuccessStoryImage;
using Visanion.Modules.Catalog.Domain.SuccessStories;

public class SuccessStoryValidatorTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly CreateSuccessStoryCommandValidator _storyValidator = new();
    private readonly UploadSuccessStoryImageCommandValidator _imageValidator = new();

    [Fact]
    public void Story_AcceptsAFullTranslation() =>
        Assert.True(_storyValidator.Validate(CreateSuccessStoryCommandHandlerTests.Command(Guid.NewGuid())).IsValid);

    [Fact]
    public void Story_WhenALanguageMissesItsStory_ReportsTranslationIncomplete()
    {
        var command = CreateSuccessStoryCommandHandlerTests.Command(Guid.NewGuid()) with
        {
            Bodies = TestData.English("Practised for two weeks.")
        };

        var failure = Assert.Single(_storyValidator.Validate(command).Errors);
        Assert.Equal(SuccessStoryErrors.TranslationIncomplete.Code, failure.ErrorCode);
    }

    [Fact]
    public void Story_WithoutEnglish_ReportsEnglishMissing()
    {
        var uzbek = new Dictionary<string, string> { ["uz"] = "Matn" };
        var command = CreateSuccessStoryCommandHandlerTests.Command(Guid.NewGuid()) with
        {
            Cities = uzbek,
            Titles = uzbek,
            Bodies = uzbek
        };

        Assert.Contains(_storyValidator.Validate(command).Errors, failure => failure.ErrorCode == TranslationErrors.EnglishMissing.Code);
    }

    [Fact]
    public void Story_WithATooLongStory_ReportsTextTooLong()
    {
        var command = CreateSuccessStoryCommandHandlerTests.Command(Guid.NewGuid()) with
        {
            Bodies = new Dictionary<string, string>
            {
                ["en"] = new('a', SuccessStoryLimits.BodyMaxLength + 1),
                ["uz"] = "Matn"
            }
        };

        Assert.Contains(_storyValidator.Validate(command).Errors, failure => failure.ErrorCode == TranslationErrors.TextTooLong.Code);
    }

    [Fact]
    public void Image_AcceptsAPng() =>
        Assert.True(_imageValidator.Validate(new UploadSuccessStoryImageCommand(Guid.NewGuid(), Png, "image/png")).IsValid);

    [Fact]
    public void Image_WhenTheContentIsNotTheDeclaredType_ReportsTypeUnsupported()
    {
        var command = new UploadSuccessStoryImageCommand(Guid.NewGuid(), "%PDF-1.7"u8.ToArray(), "image/png");

        var failure = Assert.Single(_imageValidator.Validate(command).Errors);
        Assert.Equal(SuccessStoryErrors.ImageTypeUnsupported.Code, failure.ErrorCode);
    }

    [Fact]
    public void Image_WhenTooLarge_ReportsTooLarge()
    {
        var content = new byte[SuccessStoryLimits.ImageMaxBytes + 1];
        Png.CopyTo(content, 0);

        var failure = Assert.Single(_imageValidator.Validate(new UploadSuccessStoryImageCommand(Guid.NewGuid(), content, "image/png")).Errors);
        Assert.Equal(SuccessStoryErrors.ImageTooLarge.Code, failure.ErrorCode);
    }

    [Fact]
    public void Image_WhenEmpty_ReportsEmpty()
    {
        var failure = Assert.Single(_imageValidator.Validate(new UploadSuccessStoryImageCommand(Guid.NewGuid(), [], "image/png")).Errors);
        Assert.Equal(SuccessStoryErrors.ImageEmpty.Code, failure.ErrorCode);
    }
}
