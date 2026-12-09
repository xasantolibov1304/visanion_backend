namespace Visanion.Modules.Catalog.UnitTests.SuccessStories;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.SuccessStories.DeleteSuccessStory;
using Visanion.Modules.Catalog.Application.SuccessStories.RemoveSuccessStoryImage;
using Visanion.Modules.Catalog.Application.SuccessStories.UploadSuccessStoryImage;
using Visanion.Modules.Catalog.Domain.SuccessStories;

public class SuccessStoryImageCommandHandlerTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];

    private readonly FakeSuccessStoryRepository _stories = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeFileStorage _fileStorage;

    public SuccessStoryImageCommandHandlerTests()
    {
        _fileStorage = new FakeFileStorage(_unitOfWork);
    }

    [Fact]
    public async Task Upload_StoresTheImageUnderTheStory()
    {
        var story = _stories.Add(Guid.NewGuid());

        var result = await UploadHandler().Handle(new UploadSuccessStoryImageCommand(story.Id, Png, "image/png"), default);

        Assert.True(result.IsSuccess);
        Assert.NotNull(story.ImageKey);
        Assert.Equal("image/png", _fileStorage.Files[story.ImageKey].ContentType);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Upload_WhenAnImageExists_ReplacesAndDeletesTheOldOne()
    {
        var story = _stories.Add(Guid.NewGuid());
        var oldKey = story.AttachImage(TestData.CreatedOnUtc);
        _fileStorage.Put(oldKey);

        await UploadHandler().Handle(new UploadSuccessStoryImageCommand(story.Id, Png, "image/png"), default);

        Assert.NotEqual(oldKey, story.ImageKey);
        Assert.Equal([oldKey], _fileStorage.Deleted);
        Assert.Equal([story.ImageKey], _fileStorage.Files.Keys);
    }

    [Fact]
    public async Task Upload_WhenTheStoryIsMissing_StoresNothing()
    {
        var result = await UploadHandler().Handle(new UploadSuccessStoryImageCommand(Guid.NewGuid(), Png, "image/png"), default);

        Assert.Equal(SuccessStoryErrors.NotFound, result.Error);
        Assert.Empty(_fileStorage.Files);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Remove_DeletesTheImage()
    {
        var story = _stories.Add(Guid.NewGuid());
        var key = story.AttachImage(TestData.CreatedOnUtc);
        _fileStorage.Put(key);

        var result = await RemoveHandler().Handle(new RemoveSuccessStoryImageCommand(story.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Null(story.ImageKey);
        Assert.Equal([key], _fileStorage.Deleted);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Remove_WhenThereIsNoImage_Succeeds()
    {
        var story = _stories.Add(Guid.NewGuid());

        var result = await RemoveHandler().Handle(new RemoveSuccessStoryImageCommand(story.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_fileStorage.Deleted);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_RemovesTheStoryAndItsImage()
    {
        var story = _stories.Add(Guid.NewGuid());
        var key = story.AttachImage(TestData.CreatedOnUtc);
        _fileStorage.Put(key);

        var result = await new DeleteSuccessStoryCommandHandler(_unitOfWork, _stories, _fileStorage)
            .Handle(new DeleteSuccessStoryCommand(story.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_stories.Stories);
        Assert.Equal([key], _fileStorage.Deleted);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_WhenTheStoryIsMissing_ReportsNotFound()
    {
        var result = await new DeleteSuccessStoryCommandHandler(_unitOfWork, _stories, _fileStorage)
            .Handle(new DeleteSuccessStoryCommand(Guid.NewGuid()), default);

        Assert.Equal(SuccessStoryErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private UploadSuccessStoryImageCommandHandler UploadHandler() => new(_unitOfWork, _stories, _fileStorage, new FakeClock());

    private RemoveSuccessStoryImageCommandHandler RemoveHandler() => new(_unitOfWork, _stories, _fileStorage, new FakeClock());
}
