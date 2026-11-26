namespace Visanion.Modules.Catalog.Application.PromptVersions.UpdatePromptVersion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record UpdatePromptVersionCommand(Guid Id, string Text, string Description) : ICommand;

internal sealed class UpdatePromptVersionCommandHandler(
    IUnitOfWork unitOfWork,
    IPromptVersionRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdatePromptVersionCommand>
{
    public async Task<Result> Handle(UpdatePromptVersionCommand request, CancellationToken cancellationToken)
    {
        var promptVersion = await repository.GetAsync(request.Id, cancellationToken);
        if (promptVersion is null)
        {
            return Result.Failure(PromptVersionErrors.NotFound);
        }

        var edited = promptVersion.Edit(request.Text.Trim(), request.Description.Trim(), dateTimeProvider.UtcNow);
        if (edited.IsFailure)
        {
            return edited;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
