namespace Visanion.Modules.Catalog.Application.SuccessStories.DeleteSuccessStory;

using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.SuccessStories;

public sealed record DeleteSuccessStoryCommand(Guid Id) : ICommand;

internal sealed class DeleteSuccessStoryCommandHandler(
    IUnitOfWork unitOfWork,
    ISuccessStoryRepository repository,
    IFileStorage fileStorage) : ICommandHandler<DeleteSuccessStoryCommand>
{
    public async Task<Result> Handle(DeleteSuccessStoryCommand request, CancellationToken cancellationToken)
    {
        var story = await repository.GetAsync(request.Id, cancellationToken);
        if (story is null)
        {
            return Result.Failure(SuccessStoryErrors.NotFound);
        }

        if (story.ImageKey is { } imageKey)
        {
            await fileStorage.DeleteAsync(imageKey, cancellationToken);
        }

        repository.Remove(story);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
