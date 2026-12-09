namespace Visanion.Modules.Catalog.Application.SuccessStories.RemoveSuccessStoryImage;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.SuccessStories;

public sealed record RemoveSuccessStoryImageCommand(Guid Id) : ICommand;

internal sealed class RemoveSuccessStoryImageCommandHandler(
    IUnitOfWork unitOfWork,
    ISuccessStoryRepository repository,
    IFileStorage fileStorage,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RemoveSuccessStoryImageCommand>
{
    public async Task<Result> Handle(RemoveSuccessStoryImageCommand request, CancellationToken cancellationToken)
    {
        var story = await repository.GetAsync(request.Id, cancellationToken);
        if (story is null)
        {
            return Result.Failure(SuccessStoryErrors.NotFound);
        }

        if (story.ImageKey is not { } imageKey)
        {
            return Result.Success();
        }

        await fileStorage.DeleteAsync(imageKey, cancellationToken);

        story.RemoveImage(dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
