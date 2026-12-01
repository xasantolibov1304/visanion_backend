namespace Visanion.Modules.Documents.Application.DocumentChecks.RequestDocumentCheck;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Billing;
using Visanion.Modules.Documents.Application.Abstractions.Catalog;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;

public sealed record RequestDocumentCheckCommand(string CountryCode, string VisaTypeCode, string Language) : ICommand<Guid>;

internal sealed class RequestDocumentCheckCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentCheckRepository checks,
    IDocumentRepository documents,
    IDocumentUsageRepository usages,
    ICurrentUser currentUser,
    IUsersService usersService,
    IBillingService billingService,
    ICatalogService catalogService,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    ITimeZoneContext timeZoneContext) : ICommandHandler<RequestDocumentCheckCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RequestDocumentCheckCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;
        var usage = await usages.GetAsync(userId, cancellationToken);

        var allowed = await EnsureAllowedAsync(userId, usage, cancellationToken);
        if (allowed.IsFailure)
        {
            return Result.Failure<Guid>(allowed.Error);
        }

        var documentIds = await documents.GetReadyIdsAsync(userId, request.CountryCode, request.VisaTypeCode, cancellationToken);
        if (documentIds.Count == 0)
        {
            return Result.Failure<Guid>(DocumentCheckErrors.NoReadyDocuments);
        }

        var prompt = await catalogService.GetActiveCheckPromptAsync(request.CountryCode, request.VisaTypeCode, cancellationToken);
        if (prompt.IsFailure)
        {
            return Result.Failure<Guid>(DocumentCheckErrors.Unavailable);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var check = DocumentCheck.Request(
            userId,
            request.CountryCode,
            request.VisaTypeCode,
            request.Language,
            documentIds,
            utcNow);

        checks.Insert(check);

        if (usage is null)
        {
            usage = DocumentUsage.Start(userId, utcNow);
            usages.Insert(usage);
        }

        usage.RecordCheck(utcNow);

        eventOutbox.Add(DocumentIntegrationEvents.CheckRequested(check, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return check.Id;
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

        if (await checks.HasPendingAsync(userId, cancellationToken))
        {
            return Result.Failure(DocumentCheckErrors.AlreadyPending);
        }

        if (!allowance.Data.HasPaidPlan)
        {
            return FreeCheckAllowed(usage, allowance.Data.TrialChecks);
        }

        var checksToday = await checks.CountRequestedSinceAsync(userId, timeZoneContext.StartOfTodayUtc(), cancellationToken);

        return checksToday >= allowance.Data.ChecksPerDay
            ? Result.Failure(DocumentCheckErrors.DailyLimitReached)
            : Result.Success();
    }

    private static Result FreeCheckAllowed(DocumentUsage? usage, int trialChecks)
    {
        if (trialChecks == 0)
        {
            return Result.Failure(DocumentErrors.PaidPlanRequired);
        }

        return (usage?.ChecksUsed ?? 0) < trialChecks
            ? Result.Success()
            : Result.Failure(DocumentCheckErrors.FreeCheckUsed);
    }
}
