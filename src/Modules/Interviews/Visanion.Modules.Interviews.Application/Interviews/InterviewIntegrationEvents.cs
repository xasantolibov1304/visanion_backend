namespace Visanion.Modules.Interviews.Application.Interviews;

using Visanion.Common.Application.Ai;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.IntegrationEvents;

internal static class InterviewIntegrationEvents
{
    internal const string ConsulTurnPurpose = "InterviewConsul";
    internal const string FeedbackPurpose = "InterviewFeedback";
    internal const string TranscriptionPurpose = "AnswerTranscription";
    internal const string SpeechPurpose = "QuestionSpeech";
    internal const string LiveConsulPurpose = "LiveConsul";
    internal const string FeedbackDiscussionPurpose = "FeedbackDiscussion";

    internal static InterviewFinishedIntegrationEvent Finished(Interview interview, DateTime utcNow) =>
        new(
            Guid.NewGuid(),
            utcNow,
            interview.Id,
            interview.UserId,
            interview.CountryCode,
            interview.VisaTypeCode,
            interview.Interviewer.ToString(),
            interview.AnsweredTurns.Count);

    internal static FeedbackRequestedIntegrationEvent FeedbackRequested(Guid interviewId, Guid userId, DateTime utcNow) =>
        new(Guid.NewGuid(), utcNow, interviewId, userId);

    internal static AiUsageRecordedIntegrationEvent AiUsage(
        Interview interview,
        string purpose,
        ModelUsage usage,
        DateTime utcNow) =>
        new(
            Guid.NewGuid(),
            utcNow,
            interview.UserId,
            interview.Id,
            purpose,
            usage.ModelId,
            usage.InputTokens,
            usage.OutputTokens,
            usage.CacheReadTokens,
            usage.CacheWriteTokens);
}
