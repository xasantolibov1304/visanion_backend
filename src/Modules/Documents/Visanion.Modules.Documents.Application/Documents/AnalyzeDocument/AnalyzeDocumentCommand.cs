namespace Visanion.Modules.Documents.Application.Documents.AnalyzeDocument;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Application.Documents.Prompts;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;

public sealed record AnalyzeDocumentCommand(Guid DocumentId) : ICommand;

internal sealed class AnalyzeDocumentCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository repository,
    IDocumentUsageRepository usages,
    IUsersService usersService,
    ExtractionRequestBuilder requestBuilder,
    ILanguageModel languageModel,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    IOptions<DocumentOptions> options) : ICommandHandler<AnalyzeDocumentCommand>
{
    private const int ModelCallsPerAttempt = 2;

    public async Task<Result> Handle(AnalyzeDocumentCommand request, CancellationToken cancellationToken)
    {
        var document = await repository.GetAsync(request.DocumentId, cancellationToken);
        if (document is null || !document.IsPending)
        {
            return Result.Success();
        }

        if (!await usersService.HasAiProcessingConsentAsync(document.UserId, cancellationToken))
        {
            return await FailAsync(document, DocumentErrors.ConsentMissing, cancellationToken);
        }

        if (!document.HasFile)
        {
            return await FailAsync(document, DocumentErrors.FileDeleted, cancellationToken);
        }

        var extractionRequest = await requestBuilder.BuildAsync(document, cancellationToken);
        if (extractionRequest.IsFailure)
        {
            return extractionRequest.Error == DocumentErrors.PromptUnavailable
                ? await RecordFailedAttemptAsync(document, extractionRequest.Error, cancellationToken)
                : await FailAsync(document, extractionRequest.Error, cancellationToken);
        }

        return await ExtractAsync(document, extractionRequest.Data, cancellationToken);
    }

    private async Task<Result> ExtractAsync(
        Document document,
        ExtractionRequest extractionRequest,
        CancellationToken cancellationToken)
    {
        for (var call = 0; call < ModelCallsPerAttempt; call++)
        {
            var reply = await languageModel.CompleteAsync(extractionRequest.ModelRequest, cancellationToken);
            if (reply.IsFailure)
            {
                return await RecordFailedAttemptAsync(document, DocumentErrors.ModelUnavailable, cancellationToken);
            }

            var utcNow = dateTimeProvider.UtcNow;
            eventOutbox.Add(DocumentIntegrationEvents.AiUsage(
                document.UserId,
                document.Id,
                DocumentIntegrationEvents.ExtractionPurpose,
                reply.Data.Usage,
                utcNow));

            var draft = ExtractionDraftReader.Read(reply.Data.Text);
            if (draft.IsSuccess)
            {
                document.CompleteAnalysis(extractionRequest.PromptVersionId, draft.Data.KindMatches, draft.Data.Fields, utcNow);

                await unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Success();
            }
        }

        return await FailAsync(document, DocumentErrors.ModelOutputInvalid, cancellationToken);
    }

    private async Task<Result> RecordFailedAttemptAsync(Document document, Error error, CancellationToken cancellationToken)
    {
        document.RecordFailedAttempt(error.Code, options.Value.MaxAttempts, dateTimeProvider.UtcNow);

        await ReturnUploadIfFailedAsync(document, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return document.IsPending ? Result.Failure(error) : Result.Success();
    }

    private async Task<Result> FailAsync(Document document, Error error, CancellationToken cancellationToken)
    {
        document.Fail(error.Code, dateTimeProvider.UtcNow);

        await ReturnUploadIfFailedAsync(document, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task ReturnUploadIfFailedAsync(Document document, CancellationToken cancellationToken)
    {
        if (document.Status != DocumentStatus.Failed)
        {
            return;
        }

        var usage = await usages.GetAsync(document.UserId, cancellationToken);

        usage?.ReturnUpload(dateTimeProvider.UtcNow);
    }
}
