namespace Visanion.Modules.Documents.Application.Abstractions.Catalog;

using Visanion.Common.Domain;

public interface ICatalogService
{
    Task<Result<DocumentPrompt>> GetActiveExtractionPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);

    Task<Result<string>> GetDocumentTypeNameAsync(string code, CancellationToken cancellationToken = default);

    Task<Result<DocumentPrompt>> GetActiveCheckPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);
}

public sealed record DocumentPrompt(Guid Id, string Text);
