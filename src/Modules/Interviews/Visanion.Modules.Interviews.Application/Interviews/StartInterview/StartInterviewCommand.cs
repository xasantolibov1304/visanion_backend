namespace Visanion.Modules.Interviews.Application.Interviews.StartInterview;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record StartInterviewCommand(
    string CountryCode,
    string VisaTypeCode,
    string Language,
    string FeedbackLanguage,
    InterviewDifficulty Difficulty,
    InterviewMode Mode) : ICommand<StartInterviewResponse>;

internal sealed class StartInterviewCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    ICurrentUser currentUser,
    IUsersService usersService,
    ICatalogService catalogService,
    IBillingService billingService,
    IDateTimeProvider dateTimeProvider,
    IOptions<InterviewOptions> options) : ICommandHandler<StartInterviewCommand, StartInterviewResponse>
{
    public async Task<Result<StartInterviewResponse>> Handle(StartInterviewCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var profile = await usersService.GetApplicantProfileAsync(userId, cancellationToken);
        if (profile.IsFailure)
        {
            return Result.Failure<StartInterviewResponse>(InterviewErrors.ProfileRequired);
        }

        if (!profile.Data.HasAiProcessingConsent)
        {
            return Result.Failure<StartInterviewResponse>(InterviewErrors.ConsentMissing);
        }

        if (await repository.HasInProgressAsync(userId, cancellationToken))
        {
            return Result.Failure<StartInterviewResponse>(InterviewErrors.AlreadyInProgress);
        }

        var allowance = await billingService.GetInterviewAllowanceAsync(userId, cancellationToken);
        if (allowance.IsFailure)
        {
            return Result.Failure<StartInterviewResponse>(allowance.Error);
        }

        if (!allowance.Data.CanStart)
        {
            return Result.Failure<StartInterviewResponse>(InterviewErrors.LimitReached);
        }

        var prompt = await catalogService.GetActiveConsulPromptAsync(request.CountryCode, request.VisaTypeCode, cancellationToken);
        if (prompt.IsFailure)
        {
            return Result.Failure<StartInterviewResponse>(InterviewErrors.VisaTypeUnavailable);
        }

        var interview = Interview.StartWithAi(
            userId,
            request.CountryCode,
            request.VisaTypeCode,
            request.Language,
            request.FeedbackLanguage,
            request.Difficulty,
            request.Mode,
            prompt.Data.Id,
            options.Value.MinTurns,
            options.Value.MaxTurns,
            dateTimeProvider.UtcNow);

        repository.Insert(interview);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new StartInterviewResponse(interview.Id, interview.CurrentTurn.Id);
    }
}
