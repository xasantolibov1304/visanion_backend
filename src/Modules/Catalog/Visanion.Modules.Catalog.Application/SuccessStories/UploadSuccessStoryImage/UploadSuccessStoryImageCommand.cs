namespace Visanion.Modules.Catalog.Application.SuccessStories.UploadSuccessStoryImage;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.SuccessStories;

public sealed record UploadSuccessStoryImageCommand(Guid Id, byte[] Content, string ContentType) : ICommand;

internal sealed class UploadSuccessStoryImageCommandHandler(
    IUnitOfWork unitOfWork,
    ISuccessStoryRepository repository,
    IFileStorage fileStorage,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UploadSuccessStoryImageCommand>
{
    public async Task<Result> Handle(UploadSuccessStoryImageCommand request, CancellationToken cancellationToken)
    {
        var story = await repository.GetAsync(request.Id, cancellationToken);
        if (story is null)
        {
            return Result.Failure(SuccessStoryErrors.NotFound);
        }

        var previousImageKey = story.ImageKey;
        var imageKey = story.AttachImage(dateTimeProvider.UtcNow);

        await fileStorage.UploadAsync(
            imageKey,
            new StoredFile(request.Content, ImageFileTypes.Normalize(request.ContentType)!),
            cancellationToken);

        if (previousImageKey is not null)
        {
            await fileStorage.DeleteAsync(previousImageKey, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
