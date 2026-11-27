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

public sealed record RequestDocumentCheckCommand(string CountryCode, string VisaTypeCode, string Language) : ICommand<Guid>;

internal sealed class RequestDocumentCheckCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentCheckRepository checks,
    IDocumentRepository documents,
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

        var allowed = await EnsureAllowedAsync(userId, cancellationToken);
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

        eventOutbox.Add(DocumentIntegrationEvents.CheckRequested(check, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return check.Id;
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

        if (await checks.HasPendingAsync(userId, cancellationToken))
        {
            return Result.Failure(DocumentCheckErrors.AlreadyPending);
        }

        var checksToday = await checks.CountRequestedSinceAsync(userId, timeZoneContext.StartOfTodayUtc(), cancellationToken);

        return checksToday >= allowance.Data.ChecksPerDay
            ? Result.Failure(DocumentCheckErrors.DailyLimitReached)
            : Result.Success();
    }
}
