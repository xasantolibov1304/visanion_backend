namespace Visanion.Modules.Interviews.Application.FeedbackReports.DiscussMyFeedback;

using Visanion.Common.Domain;

public sealed record FeedbackDiscussionEvent(
    FeedbackDiscussionEventKind Kind,
    Guid? ReportId = null,
    int? SessionsLeft = null,
    int? SessionMinutes = null,
    string? Text = null,
    string? ErrorCode = null,
    LocalizedMessage? ErrorMessages = null)
{
    public static FeedbackDiscussionEvent Ready(Guid reportId, int sessionsLeft, int sessionMinutes) =>
        new(FeedbackDiscussionEventKind.Ready, reportId, sessionsLeft, sessionMinutes);

    public static FeedbackDiscussionEvent ConsulSpeaking(string text) => new(FeedbackDiscussionEventKind.ConsulText, Text: text);

    public static FeedbackDiscussionEvent ApplicantSpeaking(string text) => new(FeedbackDiscussionEventKind.ApplicantText, Text: text);

    public static FeedbackDiscussionEvent Interrupted() => new(FeedbackDiscussionEventKind.Interrupted);

    public static FeedbackDiscussionEvent ConsulFinishedSpeaking() => new(FeedbackDiscussionEventKind.ConsulTurnEnded);

    public static FeedbackDiscussionEvent TimeUp() => new(FeedbackDiscussionEventKind.TimeUp);

    public static FeedbackDiscussionEvent SilenceTimeout() => new(FeedbackDiscussionEventKind.SilenceTimeout);

    public static FeedbackDiscussionEvent Failed(Error error) =>
        new(FeedbackDiscussionEventKind.Error, ErrorCode: error.Code, ErrorMessages: error.Message);
}

public enum FeedbackDiscussionEventKind
{
    Ready = 1,
    ConsulText = 2,
    ApplicantText = 3,
    Interrupted = 4,
    ConsulTurnEnded = 5,
    TimeUp = 6,
    Error = 7,
    SilenceTimeout = 8
}
