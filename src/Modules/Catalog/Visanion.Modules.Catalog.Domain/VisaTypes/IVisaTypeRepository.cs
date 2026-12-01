namespace Visanion.Modules.Catalog.Domain.VisaTypes;

public interface IVisaTypeRepository
{
    Task<VisaType?> GetAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);

    Task<bool> IsCodeTakenAsync(Guid countryId, string code, CancellationToken cancellationToken = default);

    Task<bool> AnyRequiresDocumentTypeAsync(string documentTypeCode, CancellationToken cancellationToken = default);

    void Insert(VisaType visaType);
}
