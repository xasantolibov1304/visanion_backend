namespace Visanion.Modules.Documents.Application.Documents.Prompts;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Files;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;
using Visanion.Modules.Documents.Domain.Documents;

public sealed class ExtractionRequestBuilder(
    ICatalogService catalogService,
    IFileStorage fileStorage,
    IOptions<DocumentOptions> options)
{
    public async Task<Result<ExtractionRequest>> BuildAsync(Document document, CancellationToken cancellationToken = default)
    {
        var prompt = await catalogService.GetActiveExtractionPromptAsync(
            document.CountryCode,
            document.VisaTypeCode,
            cancellationToken);

        if (prompt.IsFailure)
        {
            return Result.Failure<ExtractionRequest>(DocumentErrors.PromptUnavailable);
        }

        var documentType = await catalogService.GetDocumentTypeAsync(document.Kind, cancellationToken);
        var kindName = documentType.IsSuccess ? documentType.Data.Name : document.Kind;

        var file = await fileStorage.DownloadAsync(document.StorageKey, cancellationToken);
        if (file is null)
        {
            return Result.Failure<ExtractionRequest>(DocumentErrors.FileDeleted);
        }

        var modelRequest = new ModelRequest(
            ModelTier.Strong,
            ExtractionPromptRenderer.RenderSystemPrompt(prompt.Data.Text, document, kindName),
            [
                new ModelMessage(
                    ModelRole.User,
                    ExtractionPromptRenderer.RenderUserMessage(document),
                    [new ModelAttachment(file.Content, document.ContentType)])
            ],
            options.Value.ExtractionMaxOutputTokens,
            ExtractionDraftSchema.Json);

        return new ExtractionRequest(prompt.Data.Id, modelRequest);
    }
}
