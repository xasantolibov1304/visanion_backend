namespace Visanion.Modules.Catalog.Application.Countries.UpdateCountry;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.Countries;

public sealed record UpdateCountryCommand(Guid Id, IReadOnlyDictionary<string, string> Names, bool IsActive) : ICommand;

internal sealed class UpdateCountryCommandHandler(
    IUnitOfWork unitOfWork,
    ICountryRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateCountryCommand>
{
    public async Task<Result> Handle(UpdateCountryCommand request, CancellationToken cancellationToken)
    {
        var country = await repository.GetAsync(request.Id, cancellationToken);
        if (country is null)
        {
            return Result.Failure(CountryErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        country.Rename(request.Names.Trimmed(), utcNow);

        if (request.IsActive)
        {
            country.Activate(utcNow);
        }
        else
        {
            country.Deactivate(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
