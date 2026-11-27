namespace Visanion.Modules.Interviews.Application.Interviews.TranscribeAnswer;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record TranscribeAnswerCommand(Guid InterviewId, byte[] Audio, string ContentType)
    : ICommand<TranscriptResponse>;

internal sealed class TranscribeAnswerCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    ICurrentUser currentUser,
    IUsersService usersService,
    ISpeechToText speechToText,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<TranscribeAnswerCommand, TranscriptResponse>
{
    public async Task<Result<TranscriptResponse>> Handle(TranscribeAnswerCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure<TranscriptResponse>(InterviewErrors.NotFound);
        }

        var ready = await EnsureReadyAsync(interview, cancellationToken);
        if (ready.IsFailure)
        {
            return Result.Failure<TranscriptResponse>(ready.Error);
        }

        var transcript = await speechToText.TranscribeAsync(
            new SpeechAudio(request.Audio, request.ContentType),
            interview.Language,
            cancellationToken);

        if (transcript.IsFailure)
        {
            return Result.Failure<TranscriptResponse>(transcript.Error);
        }

        eventOutbox.Add(InterviewIntegrationEvents.AiUsage(
            interview,
            InterviewIntegrationEvents.TranscriptionPurpose,
            transcript.Data.Usage,
            dateTimeProvider.UtcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var text = transcript.Data.Text.Trim();
        if (text.Length == 0)
        {
            return Result.Failure<TranscriptResponse>(InterviewErrors.SpeechNotRecognized);
        }

        return new TranscriptResponse(interview.CurrentTurn.Id, text[..Math.Min(text.Length, InterviewLimits.AnswerMaxLength)]);
    }

    private async Task<Result> EnsureReadyAsync(Interview interview, CancellationToken cancellationToken)
    {
        if (!interview.IsInProgress)
        {
            return Result.Failure(InterviewErrors.AlreadyFinished);
        }

        if (!interview.CurrentTurn.IsAsked)
        {
            return Result.Failure(InterviewErrors.QuestionPending);
        }

        var profile = await usersService.GetApplicantProfileAsync(interview.UserId, cancellationToken);
        if (profile.IsFailure)
        {
            return Result.Failure(InterviewErrors.ProfileRequired);
        }

        return profile.Data.HasAiProcessingConsent ? Result.Success() : Result.Failure(InterviewErrors.ConsentMissing);
    }
}
