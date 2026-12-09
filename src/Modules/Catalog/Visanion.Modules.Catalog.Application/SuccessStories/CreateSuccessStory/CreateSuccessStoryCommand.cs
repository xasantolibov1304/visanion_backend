namespace Visanion.Modules.Catalog.Application.SuccessStories.CreateSuccessStory;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.SuccessStories;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record CreateSuccessStoryCommand(
    Guid VisaTypeId,
    int SortOrder,
    bool HasApplicantConsent,
    bool IsPublished,
    IReadOnlyDictionary<string, string> Cities,
    IReadOnlyDictionary<string, string> Titles,
    IReadOnlyDictionary<string, string> Bodies) : ICommand<Guid>, ISuccessStoryInput;

internal sealed class CreateSuccessStoryCommandHandler(
    IUnitOfWork unitOfWork,
    ISuccessStoryRepository repository,
    IVisaTypeRepository visaTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateSuccessStoryCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateSuccessStoryCommand request, CancellationToken cancellationToken)
    {
        if (!await visaTypes.ExistsAsync(request.VisaTypeId, cancellationToken))
        {
            return Result.Failure<Guid>(VisaTypeErrors.NotFound);
        }

        var created = SuccessStory.Create(
            request.VisaTypeId,
            request.SortOrder,
            request.HasApplicantConsent,
            request.IsPublished,
            dateTimeProvider.UtcNow);

        if (created.IsFailure)
        {
            return Result.Failure<Guid>(created.Error);
        }

        var story = created.Data;
        story.Rewrite(request.Cities.Trimmed(), request.Titles.Trimmed(), request.Bodies.Trimmed());

        repository.Insert(story);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return story.Id;
    }
}
