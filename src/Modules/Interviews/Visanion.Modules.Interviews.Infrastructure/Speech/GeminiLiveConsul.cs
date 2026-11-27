namespace Visanion.Modules.Interviews.Infrastructure.Speech;

using System.Net.WebSockets;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Domain;
using Visanion.Common.Infrastructure.Ai;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Domain.Interviews;

internal sealed partial class GeminiLiveConsul(
    IOptions<AiOptions> aiOptions,
    IOptions<SpeechOptions> speechOptions,
    ILogger<GeminiLiveConsul> logger) : ILiveConsul
{
    private const string ApiKeyHeader = "x-goog-api-key";
    private const string LivePath = "ws/google.ai.generativelanguage.v1beta.GenerativeService.BidiGenerateContent";
    private const int SetupTimeoutSeconds = 15;

    public async Task<Result<ILiveConsulSession>> ConnectAsync(LiveConsulSetup setup, CancellationToken cancellationToken = default)
    {
        var gemini = aiOptions.Value.Gemini;
        var speech = speechOptions.Value;

        if (!gemini.IsConfigured || string.IsNullOrWhiteSpace(speech.LiveModel))
        {
            LogNotConfigured();
            return Result.Failure<ILiveConsulSession>(InterviewErrors.SpeechUnavailable);
        }

        var socket = new ClientWebSocket();
        socket.Options.SetRequestHeader(ApiKeyHeader, gemini.ApiKey);

        try
        {
            using var setupTimeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            setupTimeout.CancelAfter(TimeSpan.FromSeconds(SetupTimeoutSeconds));

            await socket.ConnectAsync(LiveUri(gemini.BaseUrl), setupTimeout.Token);
            await GeminiLiveSession.SendAsync(
                socket,
                GeminiLiveMessages.Setup(setup, speech.LiveModel, speech.LiveVoice, speech.LiveSilenceMilliseconds),
                setupTimeout.Token);

            using var reply = await GeminiLiveSession.ReceiveAsync(socket, setupTimeout.Token);
            if (reply is null || !GeminiLiveEvents.IsSetupComplete(reply.RootElement))
            {
                return Fail(socket, nameof(GeminiLiveEvents.IsSetupComplete));
            }

            await GeminiLiveSession.SendAsync(socket, GeminiLiveMessages.History(setup), setupTimeout.Token);

            return new GeminiLiveSession(socket, speech.LiveModel);
        }
        catch (Exception exception) when (exception is WebSocketException or OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            return Fail(socket, exception.GetType().Name);
        }
    }

    private Result<ILiveConsulSession> Fail(ClientWebSocket socket, string reason)
    {
        LogConnectionFailed(reason);
        socket.Abort();
        socket.Dispose();
        return Result.Failure<ILiveConsulSession>(InterviewErrors.SpeechUnavailable);
    }

    private static Uri LiveUri(string baseUrl)
    {
        var builder = new UriBuilder(new Uri(new Uri(baseUrl), LivePath))
        {
            Scheme = Uri.UriSchemeWss,
            Port = -1
        };

        return builder.Uri;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Live voice needs Ai:Gemini:ApiKey and Interviews:Speech:LiveModel")]
    private partial void LogNotConfigured();

    [LoggerMessage(Level = LogLevel.Warning, Message = "Gemini Live session could not start: {Reason}")]
    private partial void LogConnectionFailed(string reason);
}
