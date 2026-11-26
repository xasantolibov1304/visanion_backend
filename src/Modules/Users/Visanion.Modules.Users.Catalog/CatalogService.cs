namespace Visanion.Modules.Users.Catalog;

using MediatR;
using Visanion.Modules.Catalog.Application.VisaTypes.IsVisaTypeActive;
using Visanion.Modules.Users.Application.Abstractions.Catalog;

public sealed class CatalogService(ISender sender) : ICatalogService
{
    public async Task<bool> IsVisaTypeActiveAsync(Guid visaTypeId, CancellationToken cancellationToken = default)
    {
        var isActive = await sender.Send(new IsVisaTypeActiveQuery(visaTypeId), cancellationToken);

        return isActive.IsSuccess && isActive.Data;
    }
}
