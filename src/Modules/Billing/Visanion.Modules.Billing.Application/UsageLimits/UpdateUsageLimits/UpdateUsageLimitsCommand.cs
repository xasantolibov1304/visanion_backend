namespace Visanion.Modules.Billing.Application.UsageLimits.UpdateUsageLimits;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.UsageLimits;

public sealed record UpdateUsageLimitsCommand(
    int TrialInterviews,
    int TrialDocumentUploads,
    int TrialDocumentChecks,
    int DocumentUploadsPerDay,
    int DocumentChecksPerDay,
    int TrialFeedbackDiscussionsPerInterview,
    int TrialFeedbackDiscussionMinutes) : ICommand;

internal sealed class UpdateUsageLimitsCommandHandler(
    IUnitOfWork unitOfWork,
    IUsageLimitRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateUsageLimitsCommand>
{
    public async Task<Result> Handle(UpdateUsageLimitsCommand request, CancellationToken cancellationToken)
    {
        var limits = await repository.GetCurrentAsync(cancellationToken);

        limits.Change(
            request.TrialInterviews,
            request.TrialDocumentUploads,
            request.TrialDocumentChecks,
            request.DocumentUploadsPerDay,
            request.DocumentChecksPerDay,
            request.TrialFeedbackDiscussionsPerInterview,
            request.TrialFeedbackDiscussionMinutes,
            dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
