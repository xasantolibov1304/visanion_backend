namespace Visanion.Modules.Interviews.Application.Interviews.SubmitAnswer;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record SubmitAnswerCommand(Guid InterviewId, string Text) : ICommand<SubmitAnswerResponse>;

internal sealed class SubmitAnswerCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<SubmitAnswerCommand, SubmitAnswerResponse>
{
    public async Task<Result<SubmitAnswerResponse>> Handle(SubmitAnswerCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure<SubmitAnswerResponse>(InterviewErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var submitted = interview.SubmitAnswer(request.Text.Trim(), utcNow);
        if (submitted.IsFailure)
        {
            return Result.Failure<SubmitAnswerResponse>(submitted.Error);
        }

        if (!interview.IsInProgress)
        {
            InterviewCompletion.Record(interview, feedbackReports, eventOutbox, utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return interview.IsInProgress
            ? new SubmitAnswerResponse(interview.CurrentTurn.Id, false)
            : new SubmitAnswerResponse(null, true);
    }
}
