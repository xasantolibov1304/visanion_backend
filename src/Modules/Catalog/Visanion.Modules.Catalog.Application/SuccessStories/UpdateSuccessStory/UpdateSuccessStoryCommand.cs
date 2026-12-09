namespace Visanion.Modules.Catalog.Application.SuccessStories.UpdateSuccessStory;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record UpdateSuccessStoryCommand(
    Guid Id,
    Guid VisaTypeId,
    int SortOrder,
    bool HasApplicantConsent,
    bool IsPublished,
    IReadOnlyDictionary<string, string> Cities,
    IReadOnlyDictionary<string, string> Titles,
    IReadOnlyDictionary<string, string> Bodies) : ICommand, ISuccessStoryInput;

internal sealed class UpdateSuccessStoryCommandHandler(
    IUnitOfWork unitOfWork,
    ISuccessStoryRepository repository,
    IVisaTypeRepository visaTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateSuccessStoryCommand>
{
    public async Task<Result> Handle(UpdateSuccessStoryCommand request, CancellationToken cancellationToken)
    {
        var story = await repository.GetAsync(request.Id, cancellationToken);
        if (story is null)
        {
            return Result.Failure(SuccessStoryErrors.NotFound);
        }

        if (!await visaTypes.ExistsAsync(request.VisaTypeId, cancellationToken))
        {
            return Result.Failure(VisaTypeErrors.NotFound);
        }

        var changed = story.Change(
            request.VisaTypeId,
            request.SortOrder,
            request.HasApplicantConsent,
            request.IsPublished,
            dateTimeProvider.UtcNow);

        if (changed.IsFailure)
        {
            return changed;
        }

        story.Rewrite(request.Cities.Trimmed(), request.Titles.Trimmed(), request.Bodies.Trimmed());

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
