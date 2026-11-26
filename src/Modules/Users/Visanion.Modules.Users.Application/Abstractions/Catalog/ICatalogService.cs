namespace Visanion.Modules.Users.Application.Abstractions.Catalog;

public interface ICatalogService
{
    Task<bool> IsVisaTypeActiveAsync(Guid visaTypeId, CancellationToken cancellationToken = default);
}
