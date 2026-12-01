namespace Visanion.Modules.Catalog.Application.VisaTypes.CreateVisaType;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Domain.Countries;
using Visanion.Modules.Catalog.Domain.DocumentTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record CreateVisaTypeCommand(
    Guid CountryId,
    string Code,
    IReadOnlyDictionary<string, string> Names,
    IReadOnlyCollection<string> RequiredDocumentTypes) : ICommand<Guid>;

internal sealed class CreateVisaTypeCommandHandler(
    IUnitOfWork unitOfWork,
    IVisaTypeRepository repository,
    ICountryRepository countries,
    IDocumentTypeRepository documentTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateVisaTypeCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateVisaTypeCommand request, CancellationToken cancellationToken)
    {
        if (!await countries.ExistsAsync(request.CountryId, cancellationToken))
        {
            return Result.Failure<Guid>(CountryErrors.NotFound);
        }

        if (await repository.IsCodeTakenAsync(request.CountryId, request.Code, cancellationToken))
        {
            return Result.Failure<Guid>(VisaTypeErrors.CodeTaken);
        }

        var known = await RequiredDocumentTypeCheck.EnsureKnownAsync(documentTypes, request.RequiredDocumentTypes, cancellationToken);
        if (known.IsFailure)
        {
            return Result.Failure<Guid>(known.Error);
        }

        var visaType = VisaType.Create(
            request.CountryId,
            request.Code,
            request.Names.Trimmed(),
            request.RequiredDocumentTypes,
            dateTimeProvider.UtcNow);

        repository.Insert(visaType);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return visaType.Id;
    }
}
