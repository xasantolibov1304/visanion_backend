namespace Visanion.Modules.Interviews.Application.Interviews;

using Visanion.Modules.Interviews.Application.Abstractions.Events;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

internal static class InterviewCompletion
{
    internal static void Record(
        Interview interview,
        IFeedbackReportRepository feedbackReports,
        IEventOutbox eventOutbox,
        DateTime utcNow)
    {
        if (interview.AnsweredTurns.Count > 0)
        {
            feedbackReports.Insert(FeedbackReport.Request(interview, utcNow));
        }

        eventOutbox.Add(InterviewIntegrationEvents.Finished(interview, utcNow));
    }
}
