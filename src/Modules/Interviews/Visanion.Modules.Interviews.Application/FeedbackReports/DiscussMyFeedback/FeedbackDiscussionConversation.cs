namespace Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;

using Visanion.Common.Application.Clock;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed class FeedbackDiscussionConversation(
    Interview interview,
    IFeedbackDiscussionChannel channel,
    IUnitOfWork unitOfWork,
    IEventOutbox eventOutbox,
    IDateTimeProvider dateTimeProvider,
    TimeSpan silenceLimit) : IDisposable
{
    private readonly CancellationTokenSource _silence = new();
    private bool _hasUnsavedUsage;
    private bool _applicantLeft;

    internal async Task<Result> RunAsync(ILiveConsulSession session, CancellationToken cancellationToken)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _silence.Token);
        var audio = ForwardApplicantAudioAsync(session, stop);
        var consulLeft = await RelayConsulAsync(session, stop.Token);

        await stop.CancelAsync();
        await audio;
        await SaveUsageAsync(CancellationToken.None);

        if (_applicantLeft)
        {
            return Result.Success();
        }

        if (consulLeft)
        {
            return Result.Failure(FeedbackReportErrors.DiscussionEnded);
        }

        var ending = _silence.IsCancellationRequested
            ? FeedbackDiscussionEvent.SilenceTimeout()
            : FeedbackDiscussionEvent.TimeUp();

        await channel.SendEventAsync(ending, CancellationToken.None);

        return Result.Success();
    }

    public void Dispose() => _silence.Dispose();

    private async Task<bool> RelayConsulAsync(ILiveConsulSession session, CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var liveEvent in session.ReadEventsAsync(cancellationToken))
            {
                await HandleAsync(liveEvent, cancellationToken);
            }

            return !cancellationToken.IsCancellationRequested;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            return false;
        }
    }

    private async Task ForwardApplicantAudioAsync(ILiveConsulSession session, CancellationTokenSource stop)
    {
        try
        {
            await foreach (var chunk in channel.ReadApplicantAudioAsync(stop.Token))
            {
                await session.SendAudioAsync(chunk, stop.Token);
            }

            _applicantLeft = !stop.IsCancellationRequested;
        }
        catch (OperationCanceledException) when (stop.IsCancellationRequested)
        {
            _applicantLeft = false;
        }
        finally
        {
            await stop.CancelAsync();
        }
    }

    private async Task HandleAsync(LiveConsulEvent liveEvent, CancellationToken cancellationToken)
    {
        switch (liveEvent.Kind)
        {
            case LiveConsulEventKind.ConsulAudio:
                StopSilenceClock();
                await channel.SendConsulAudioAsync(liveEvent.Audio!, cancellationToken);
                break;
            case LiveConsulEventKind.ConsulText:
                StopSilenceClock();
                await channel.SendEventAsync(FeedbackDiscussionEvent.ConsulSpeaking(liveEvent.Text!), cancellationToken);
                break;
            case LiveConsulEventKind.ApplicantText:
                StopSilenceClock();
                await channel.SendEventAsync(FeedbackDiscussionEvent.ApplicantSpeaking(liveEvent.Text!), cancellationToken);
                break;
            case LiveConsulEventKind.Interrupted:
                StopSilenceClock();
                await channel.SendEventAsync(FeedbackDiscussionEvent.Interrupted(), cancellationToken);
                break;
            case LiveConsulEventKind.ConsulTurnEnded:
                _silence.CancelAfter(silenceLimit);
                await SaveUsageAsync(cancellationToken);
                await channel.SendEventAsync(FeedbackDiscussionEvent.ConsulFinishedSpeaking(), cancellationToken);
                break;
            case LiveConsulEventKind.Usage:
                RecordUsage(liveEvent);
                break;
            default:
                break;
        }
    }

    private void StopSilenceClock() => _silence.CancelAfter(Timeout.InfiniteTimeSpan);

    private void RecordUsage(LiveConsulEvent liveEvent)
    {
        eventOutbox.Add(InterviewIntegrationEvents.AiUsage(
            interview,
            InterviewIntegrationEvents.FeedbackDiscussionPurpose,
            liveEvent.Usage!,
            dateTimeProvider.UtcNow));

        _hasUnsavedUsage = true;
    }

    private async Task SaveUsageAsync(CancellationToken cancellationToken)
    {
        if (!_hasUnsavedUsage)
        {
            return;
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        _hasUnsavedUsage = false;
    }
}
