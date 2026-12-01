namespace Visanion.Modules.Catalog.Application.VisaTypes.UpdateVisaType;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record UpdateVisaTypeCommand(
    Guid Id,
    IReadOnlyDictionary<string, string> Names,
    bool IsActive,
    IReadOnlyCollection<string>? RequiredDocumentTypes = null) : ICommand;

internal sealed class UpdateVisaTypeCommandHandler(
    IUnitOfWork unitOfWork,
    IVisaTypeRepository repository,
    IDocumentTypeRepository documentTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateVisaTypeCommand>
{
    public async Task<Result> Handle(UpdateVisaTypeCommand request, CancellationToken cancellationToken)
    {
        var visaType = await repository.GetAsync(request.Id, cancellationToken);
        if (visaType is null)
        {
            return Result.Failure(VisaTypeErrors.NotFound);
        }

        var known = await RequiredDocumentTypeCheck.EnsureKnownAsync(documentTypes, request.RequiredDocumentTypes, cancellationToken);
        if (known.IsFailure)
        {
            return known;
        }

        var utcNow = dateTimeProvider.UtcNow;

        visaType.Rename(request.Names.Trimmed(), utcNow);

        if (request.RequiredDocumentTypes is not null)
        {
            visaType.RequireDocuments(request.RequiredDocumentTypes, utcNow);
        }

        if (request.IsActive)
        {
            visaType.Activate(utcNow);
        }
        else
        {
            visaType.Deactivate(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
