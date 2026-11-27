namespace Visanion.Modules.Interviews.Application.FeedbackReports.GenerateFeedback;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record GenerateFeedbackCommand(Guid InterviewId) : ICommand;

internal sealed class GenerateFeedbackCommandHandler(
    IUnitOfWork unitOfWork,
    IFeedbackReportRepository feedbackReports,
    IInterviewRepository interviews,
    FeedbackRequestBuilder requestBuilder,
    ILanguageModel languageModel,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    IOptions<InterviewOptions> options) : ICommandHandler<GenerateFeedbackCommand>
{
    private const int ModelCallsPerAttempt = 2;

    public async Task<Result> Handle(GenerateFeedbackCommand request, CancellationToken cancellationToken)
    {
        var report = await feedbackReports.GetByInterviewIdAsync(request.InterviewId, cancellationToken);
        if (report is null || !report.IsPending)
        {
            return Result.Success();
        }

        var interview = await interviews.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null)
        {
            return await FailAsync(report, InterviewErrors.NotFound, cancellationToken);
        }

        var feedbackRequest = await requestBuilder.BuildAsync(interview, cancellationToken);
        if (feedbackRequest.IsFailure)
        {
            return feedbackRequest.Error == FeedbackReportErrors.PromptUnavailable
                ? await RecordFailedAttemptAsync(report, feedbackRequest.Error, cancellationToken)
                : await FailAsync(report, feedbackRequest.Error, cancellationToken);
        }

        return await WriteAsync(report, interview, feedbackRequest.Data, cancellationToken);
    }

    private async Task<Result> WriteAsync(
        FeedbackReport report,
        Interview interview,
        FeedbackRequest feedbackRequest,
        CancellationToken cancellationToken)
    {
        int[] answeredTurnNumbers = [.. interview.AnsweredTurns.Select(turn => turn.Number)];

        for (var call = 0; call < ModelCallsPerAttempt; call++)
        {
            var reply = await languageModel.CompleteAsync(feedbackRequest.ModelRequest, cancellationToken);
            if (reply.IsFailure)
            {
                return await RecordFailedAttemptAsync(report, FeedbackReportErrors.ModelUnavailable, cancellationToken);
            }

            var utcNow = dateTimeProvider.UtcNow;
            eventOutbox.Add(InterviewIntegrationEvents.AiUsage(
                interview,
                InterviewIntegrationEvents.FeedbackPurpose,
                reply.Data.Usage,
                utcNow));

            var draft = FeedbackDraftReader.Read(reply.Data.Text, answeredTurnNumbers);
            if (draft.IsSuccess)
            {
                return await CompleteAsync(report, feedbackRequest.PromptVersionId, draft.Data, utcNow, cancellationToken);
            }
        }

        return await FailAsync(report, FeedbackReportErrors.ModelOutputInvalid, cancellationToken);
    }

    private async Task<Result> CompleteAsync(
        FeedbackReport report,
        Guid promptVersionId,
        FeedbackDraft draft,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var completed = report.Complete(
            promptVersionId,
            draft.OverallScore,
            draft.RiskLevel,
            draft.Summary,
            draft.Criteria,
            draft.AnswerReviews,
            utcNow);

        if (completed.IsSuccess)
        {
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success();
    }

    private async Task<Result> RecordFailedAttemptAsync(FeedbackReport report, Error error, CancellationToken cancellationToken)
    {
        report.RecordFailedAttempt(error.Code, options.Value.FeedbackMaxAttempts, dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return report.IsPending ? Result.Failure(error) : Result.Success();
    }

    private async Task<Result> FailAsync(FeedbackReport report, Error error, CancellationToken cancellationToken)
    {
        report.Fail(error.Code, dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
