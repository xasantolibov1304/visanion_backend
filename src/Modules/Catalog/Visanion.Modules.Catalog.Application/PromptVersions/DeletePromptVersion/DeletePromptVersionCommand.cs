namespace Visanion.Modules.Catalog.Application.PromptVersions.DeletePromptVersion;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.PromptVersions;

public sealed record DeletePromptVersionCommand(Guid Id) : ICommand;

internal sealed class DeletePromptVersionCommandHandler(
    IUnitOfWork unitOfWork,
    IPromptVersionRepository repository) : ICommandHandler<DeletePromptVersionCommand>
{
    public async Task<Result> Handle(DeletePromptVersionCommand request, CancellationToken cancellationToken)
    {
        var promptVersion = await repository.GetAsync(request.Id, cancellationToken);
        if (promptVersion is null)
        {
            return Result.Failure(PromptVersionErrors.NotFound);
        }

        var deletable = promptVersion.EnsureDeletable();
        if (deletable.IsFailure)
        {
            return deletable;
        }

        repository.Remove(promptVersion);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
