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

public sealed record UploadDocumentCommand(
    string CountryCode,
    string VisaTypeCode,
    DocumentKind Kind,
    string FileName,
    byte[] Content,
    string ContentType) : ICommand<Guid>;

internal sealed class UploadDocumentCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentRepository repository,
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

        var allowed = await EnsureAllowedAsync(userId, cancellationToken);
        if (allowed.IsFailure)
        {
            return Result.Failure<Guid>(allowed.Error);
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

        eventOutbox.Add(DocumentIntegrationEvents.Uploaded(document, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return document.Id;
    }

    private async Task<Result> EnsureAllowedAsync(Guid userId, CancellationToken cancellationToken)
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
            return Result.Failure(DocumentErrors.PaidPlanRequired);
        }

        var uploadedToday = await repository.CountUploadedSinceAsync(userId, timeZoneContext.StartOfTodayUtc(), cancellationToken);

        return uploadedToday >= allowance.Data.UploadsPerDay
            ? Result.Failure(DocumentErrors.DailyLimitReached)
            : Result.Success();
    }
}
