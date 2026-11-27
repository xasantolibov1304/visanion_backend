namespace Visanion.Modules.Documents.Application.DocumentChecks.Prompts;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;

public sealed class CheckRequestBuilder(
    ICatalogService catalogService,
    IDocumentRepository documents,
    IOptions<DocumentOptions> options)
{
    public async Task<Result<CheckRequest>> BuildAsync(DocumentCheck check, CancellationToken cancellationToken = default)
    {
        var prompt = await catalogService.GetActiveCheckPromptAsync(check.CountryCode, check.VisaTypeCode, cancellationToken);
        if (prompt.IsFailure)
        {
            return Result.Failure<CheckRequest>(DocumentCheckErrors.PromptUnavailable);
        }

        var readyDocuments = await LoadReadyDocumentsAsync(check, cancellationToken);
        if (readyDocuments.Count == 0)
        {
            return Result.Failure<CheckRequest>(DocumentCheckErrors.NoReadyDocuments);
        }

        var modelRequest = new ModelRequest(
            ModelTier.Strong,
            CheckPromptRenderer.RenderSystemPrompt(prompt.Data.Text, check),
            [new ModelMessage(ModelRole.User, CheckPromptRenderer.RenderDocuments(readyDocuments))],
            options.Value.CheckMaxOutputTokens,
            CheckDraftSchema.Json);

        return new CheckRequest(prompt.Data.Id, modelRequest);
    }

    private async Task<List<Document>> LoadReadyDocumentsAsync(DocumentCheck check, CancellationToken cancellationToken)
    {
        List<Document> readyDocuments = [];

        foreach (var documentId in check.DocumentIds)
        {
            var document = await documents.GetAsync(documentId, cancellationToken);
            if (document is not null && document.IsOwnedBy(check.UserId) && document.Status == DocumentStatus.Ready)
            {
                readyDocuments.Add(document);
            }
        }

        return readyDocuments;
    }
}
