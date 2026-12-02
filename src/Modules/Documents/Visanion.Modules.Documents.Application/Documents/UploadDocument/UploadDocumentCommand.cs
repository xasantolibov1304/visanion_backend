namespace Visanion.Modules.Documents.Application.Documents.UploadDocument;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;

public sealed record UploadDocumentCommand(
    string CountryCode,
    string VisaTypeCode,
    string Kind,
    string FileName,
    byte[] Content,
    string ContentType) : ICommand<Guid>;

internal sealed class UploadDocumentCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository repository,
    IDocumentUsageRepository usages,
    ICurrentUser currentUser,
    IUsersService usersService,
    IBillingService billingService,
    ICatalogService catalogService,
    IFileStorage fileStorage,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    ITimeZoneContext timeZoneContext,
    IOptions<DocumentOptions> options) : ICommandHandler<UploadDocumentCommand, Guid>
{
    public async Task<Result<Guid>> Handle(UploadDocumentCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var usage = await usages.GetAsync(userId, cancellationToken);

        var allowed = await EnsureAllowedAsync(userId, usage, cancellationToken);
        if (allowed.IsFailure)
        {
            return Result.Failure<Guid>(allowed.Error);
        }

        var documentType = await catalogService.GetDocumentTypeAsync(request.Kind, cancellationToken);
        if (documentType.IsFailure)
        {
            return Result.Failure<Guid>(DocumentErrors.KindUnknown);
        }

        if (!documentType.Data.AllowsMultipleFiles
            && await repository.HasKindAsync(userId, request.CountryCode, request.VisaTypeCode, request.Kind, cancellationToken))
        {
            return Result.Failure<Guid>(DocumentErrors.KindAlreadyUploaded);
        }

        var prompt = await catalogService.GetActiveExtractionPromptAsync(
            request.CountryCode,
            request.VisaTypeCode,
            cancellationToken);

        if (prompt.IsFailure)
        {
            return Result.Failure<Guid>(DocumentErrors.AnalysisUnavailable);
        }

        var utcNow = dateTimeProvider.UtcNow;
        var contentType = DocumentFileTypes.Normalize(request.ContentType)!;

        var document = Document.Upload(
            userId,
            request.CountryCode,
            request.VisaTypeCode,
            request.Kind,
            Path.GetFileName(request.FileName.Trim()),
            contentType,
            request.Content.LongLength,
            utcNow.AddDays(options.Value.FileRetentionDays),
            utcNow);

        await fileStorage.UploadAsync(document.StorageKey, new StoredFile(request.Content, contentType), cancellationToken);

        repository.Insert(document);

        if (usage is null)
        {
            usage = DocumentUsage.Start(userId, utcNow);
            usages.Insert(usage);
        }

        usage.RecordUpload(utcNow);

        eventOutbox.Add(DocumentIntegrationEvents.Uploaded(document, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return document.Id;
    }

    private async Task<Result> EnsureAllowedAsync(Guid userId, DocumentUsage? usage, CancellationToken cancellationToken)
    {
        if (!await usersService.HasAiProcessingConsentAsync(userId, cancellationToken))
        {
            return Result.Failure(DocumentErrors.ConsentMissing);
        }

        var allowance = await billingService.GetDocumentAllowanceAsync(userId, cancellationToken);
        if (allowance.IsFailure)
        {
            return Result.Failure(allowance.Error);
        }

        if (!allowance.Data.HasPaidPlan)
        {
            return FreeUploadAllowed(usage, allowance.Data.TrialUploads);
        }

        var uploadedToday = await repository.CountUploadedSinceAsync(userId, timeZoneContext.StartOfTodayUtc(), cancellationToken);

        return uploadedToday >= allowance.Data.UploadsPerDay
            ? Result.Failure(DocumentErrors.DailyLimitReached)
            : Result.Success();
    }

    private static Result FreeUploadAllowed(DocumentUsage? usage, int trialUploads)
    {
        if (trialUploads == 0)
        {
            return Result.Failure(DocumentErrors.PaidPlanRequired);
        }

        return (usage?.UploadsUsed ?? 0) < trialUploads
            ? Result.Success()
            : Result.Failure(DocumentErrors.FreeUploadUsed);
    }
}
