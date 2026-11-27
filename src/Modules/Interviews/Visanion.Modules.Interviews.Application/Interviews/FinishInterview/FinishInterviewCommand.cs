namespace Visanion.Modules.Interviews.Application.Interviews.FinishInterview;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record FinishInterviewCommand(Guid InterviewId) : ICommand;

internal sealed class FinishInterviewCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    IFeedbackReportRepository feedbackReports,
    ICurrentUser currentUser,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<FinishInterviewCommand>
{
    public async Task<Result> Handle(FinishInterviewCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure(InterviewErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var finished = interview.Finish(utcNow);
        if (finished.IsFailure)
        {
            return finished;
        }

        InterviewCompletion.Record(interview, feedbackReports, eventOutbox, utcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
