namespace Visanion.Modules.Documents.Catalog;

using MediatR;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.DocumentTypes.GetDocumentTypeName;
using Visanion.Modules.Catalog.Application.PromptVersions.GetActivePrompt;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;

public sealed class CatalogService(ISender sender) : ICatalogService
{
    public Task<Result<DocumentPrompt>> GetActiveExtractionPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        GetActivePromptAsync(PromptPurpose.DocumentExtraction, countryCode, visaTypeCode, cancellationToken);

    public async Task<Result<string>> GetDocumentTypeNameAsync(string code, CancellationToken cancellationToken = default) =>
        await sender.Send(new GetDocumentTypeNameQuery(code), cancellationToken);

    public Task<Result<DocumentPrompt>> GetActiveCheckPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        GetActivePromptAsync(PromptPurpose.DocumentCheck, countryCode, visaTypeCode, cancellationToken);

    private async Task<Result<DocumentPrompt>> GetActivePromptAsync(
        PromptPurpose purpose,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken)
    {
        var prompt = await sender.Send(new GetActivePromptQuery(purpose, countryCode, visaTypeCode), cancellationToken);

        return prompt.IsSuccess
            ? new DocumentPrompt(prompt.Data.Id, prompt.Data.Text)
            : Result.Failure<DocumentPrompt>(prompt.Error);
    }
}
