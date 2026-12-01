namespace Visanion.Modules.Documents.Application.DocumentChecks.RunDocumentCheck;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Documents.Application.Abstractions.Data;
using Visanion.Modules.Documents.Application.Abstractions.Events;
using Visanion.Modules.Documents.Application.Abstractions.Users;
using Visanion.Modules.Documents.Application.DocumentChecks.Prompts;
using Visanion.Modules.Documents.Domain.DocumentChecks;
using Visanion.Modules.Documents.Domain.Documents;
using Visanion.Modules.Documents.Domain.DocumentUsages;

public sealed record RunDocumentCheckCommand(Guid DocumentCheckId) : ICommand;

internal sealed class RunDocumentCheckCommandHandler(
    IUnitOfWork unitOfWork,
    IDocumentCheckRepository repository,
    IDocumentUsageRepository usages,
    IUsersService usersService,
    CheckRequestBuilder requestBuilder,
    ILanguageModel languageModel,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    IOptions<DocumentOptions> options) : ICommandHandler<RunDocumentCheckCommand>
{
    private const int ModelCallsPerAttempt = 2;

    public async Task<Result> Handle(RunDocumentCheckCommand request, CancellationToken cancellationToken)
    {
        var check = await repository.GetAsync(request.DocumentCheckId, cancellationToken);
        if (check is null || !check.IsPending)
        {
            return Result.Success();
        }

        if (!await usersService.HasAiProcessingConsentAsync(check.UserId, cancellationToken))
        {
            return await FailAsync(check, DocumentErrors.ConsentMissing, cancellationToken);
        }

        var checkRequest = await requestBuilder.BuildAsync(check, cancellationToken);
        if (checkRequest.IsFailure)
        {
            return checkRequest.Error == DocumentCheckErrors.PromptUnavailable
                ? await RecordFailedAttemptAsync(check, checkRequest.Error, cancellationToken)
                : await FailAsync(check, checkRequest.Error, cancellationToken);
        }

        return await WriteAsync(check, checkRequest.Data, cancellationToken);
    }

    private async Task<Result> WriteAsync(DocumentCheck check, CheckRequest checkRequest, CancellationToken cancellationToken)
    {
        for (var call = 0; call < ModelCallsPerAttempt; call++)
        {
            var reply = await languageModel.CompleteAsync(checkRequest.ModelRequest, cancellationToken);
            if (reply.IsFailure)
            {
                return await RecordFailedAttemptAsync(check, DocumentCheckErrors.ModelUnavailable, cancellationToken);
            }

            var utcNow = dateTimeProvider.UtcNow;
            eventOutbox.Add(DocumentIntegrationEvents.AiUsage(
                check.UserId,
                check.Id,
                DocumentIntegrationEvents.CheckPurpose,
                reply.Data.Usage,
                utcNow));

            var draft = CheckDraftReader.Read(reply.Data.Text);
            if (draft.IsSuccess)
            {
                check.Complete(checkRequest.PromptVersionId, draft.Data.RiskLevel, draft.Data.Summary, draft.Data.Findings, utcNow);

                await unitOfWork.SaveChangesAsync(cancellationToken);

                return Result.Success();
            }
        }

        return await FailAsync(check, DocumentCheckErrors.ModelOutputInvalid, cancellationToken);
    }

    private async Task<Result> RecordFailedAttemptAsync(DocumentCheck check, Error error, CancellationToken cancellationToken)
    {
        check.RecordFailedAttempt(error.Code, options.Value.MaxAttempts, dateTimeProvider.UtcNow);

        await ReturnCheckIfFailedAsync(check, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return check.IsPending ? Result.Failure(error) : Result.Success();
    }

    private async Task<Result> FailAsync(DocumentCheck check, Error error, CancellationToken cancellationToken)
    {
        check.Fail(error.Code, dateTimeProvider.UtcNow);

        await ReturnCheckIfFailedAsync(check, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task ReturnCheckIfFailedAsync(DocumentCheck check, CancellationToken cancellationToken)
    {
        if (check.Status != DocumentCheckStatus.Failed)
        {
            return;
        }

        var usage = await usages.GetAsync(check.UserId, cancellationToken);

        usage?.ReturnCheck(dateTimeProvider.UtcNow);
    }
}
