namespace Visanion.Modules.Catalog.Application.PromptVersions.ActivatePromptVersion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record ActivatePromptVersionCommand(Guid Id) : ICommand;

internal sealed class ActivatePromptVersionCommandHandler(
    IUnitOfWork unitOfWork,
    IPromptVersionRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<ActivatePromptVersionCommand>
{
    public async Task<Result> Handle(ActivatePromptVersionCommand request, CancellationToken cancellationToken)
    {
        var promptVersion = await repository.GetAsync(request.Id, cancellationToken);
        if (promptVersion is null)
        {
            return Result.Failure(PromptVersionErrors.NotFound);
        }

        var current = await repository.GetActiveAsync(promptVersion.Purpose, promptVersion.VisaTypeId, cancellationToken);
        var utcNow = dateTimeProvider.UtcNow;

        var activated = promptVersion.Activate(utcNow);
        if (activated.IsFailure)
        {
            return activated;
        }

        current?.Retire(utcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
