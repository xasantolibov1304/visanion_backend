namespace Visanion.Modules.Catalog.Application.Countries.CreateCountry;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.Countries;

public sealed record CreateCountryCommand(string Code, IReadOnlyDictionary<string, string> Names) : ICommand<Guid>;

internal sealed class CreateCountryCommandHandler(
    IUnitOfWork unitOfWork,
    ICountryRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateCountryCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateCountryCommand request, CancellationToken cancellationToken)
    {
        if (await repository.IsCodeTakenAsync(request.Code, cancellationToken))
        {
            return Result.Failure<Guid>(CountryErrors.CodeTaken);
        }

        var country = Country.Create(request.Code, request.Names.Trimmed(), dateTimeProvider.UtcNow);

        repository.Insert(country);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return country.Id;
    }
}
