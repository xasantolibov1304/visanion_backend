namespace Visanion.Modules.Interviews.Application.Interviews.SpeakQuestion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record SpeakQuestionCommand(Guid InterviewId, Guid TurnId) : ICommand<SpeechResponse>;

internal sealed class SpeakQuestionCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    ICurrentUser currentUser,
    ITextToSpeech textToSpeech,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<SpeakQuestionCommand, SpeechResponse>
{
    public async Task<Result<SpeechResponse>> Handle(SpeakQuestionCommand request, CancellationToken cancellationToken)
    {
        var interview = await repository.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure<SpeechResponse>(InterviewErrors.NotFound);
        }

        var turn = interview.FindTurn(request.TurnId);
        if (turn is null)
        {
            return Result.Failure<SpeechResponse>(InterviewErrors.TurnNotFound);
        }

        if (!turn.IsAsked)
        {
            return Result.Failure<SpeechResponse>(InterviewErrors.QuestionNotAsked);
        }

        var speech = await textToSpeech.SynthesizeAsync(turn.Question!, interview.Language, cancellationToken);
        if (speech.IsFailure)
        {
            return Result.Failure<SpeechResponse>(speech.Error);
        }

        eventOutbox.Add(InterviewIntegrationEvents.AiUsage(
            interview,
            InterviewIntegrationEvents.SpeechPurpose,
            speech.Data.Usage,
            dateTimeProvider.UtcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new SpeechResponse(speech.Data.Content, speech.Data.ContentType);
    }
}
