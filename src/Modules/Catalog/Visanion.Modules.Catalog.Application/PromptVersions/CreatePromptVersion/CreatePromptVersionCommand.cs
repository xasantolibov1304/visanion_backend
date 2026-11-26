namespace Visanion.Modules.Catalog.Application.PromptVersions.CreatePromptVersion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record CreatePromptVersionCommand(
    PromptPurpose Purpose,
    Guid VisaTypeId,
    string Text,
    string Description) : ICommand<Guid>;

internal sealed class CreatePromptVersionCommandHandler(
    IUnitOfWork unitOfWork,
    IPromptVersionRepository repository,
    IVisaTypeRepository visaTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreatePromptVersionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreatePromptVersionCommand request, CancellationToken cancellationToken)
    {
        if (!await visaTypes.ExistsAsync(request.VisaTypeId, cancellationToken))
        {
            return Result.Failure<Guid>(VisaTypeErrors.NotFound);
        }

        var lastVersion = await repository.GetLastVersionNumberAsync(request.Purpose, request.VisaTypeId, cancellationToken);

        var promptVersion = PromptVersion.Draft(
            request.Purpose,
            request.VisaTypeId,
            lastVersion + 1,
            request.Text.Trim(),
            request.Description.Trim(),
            dateTimeProvider.UtcNow);

        repository.Insert(promptVersion);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return promptVersion.Id;
    }
}
