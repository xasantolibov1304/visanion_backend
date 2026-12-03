namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Modules.Interviews.Application.Abstractions.Speech;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed class FeedbackDiscussionSetupBuilder(
    ICatalogService catalogService,
    IUsersService usersService,
    IDocumentsService documentsService)
{
    public async Task<Result<LiveConsulSetup>> BuildAsync(
        Interview interview,
        FeedbackReport report,
        CancellationToken cancellationToken = default)
    {
        var profile = await usersService.GetApplicantProfileAsync(interview.UserId, cancellationToken);
        if (profile.IsFailure)
        {
            return Result.Failure<LiveConsulSetup>(InterviewErrors.ProfileRequired);
        }

        if (!profile.Data.HasAiProcessingConsent)
        {
            return Result.Failure<LiveConsulSetup>(InterviewErrors.ConsentMissing);
        }

        var prompt = await catalogService.GetActiveFeedbackDiscussionPromptAsync(
            interview.CountryCode,
            interview.VisaTypeCode,
            cancellationToken);

        if (prompt.IsFailure)
        {
            return Result.Failure<LiveConsulSetup>(FeedbackReportErrors.DiscussionUnavailable);
        }

        var documents = await documentsService.GetApplicantDocumentsAsync(
            interview.UserId,
            interview.CountryCode,
            interview.VisaTypeCode,
            cancellationToken);

        var context = InterviewPromptRenderer.WithDocuments(
            documents,
            $"{FeedbackPromptRenderer.RenderTranscript(interview.AnsweredTurns)}\n{FeedbackDiscussionPromptRenderer.RenderReport(report)}");

        return new LiveConsulSetup(
            FeedbackPromptRenderer.RenderSystemPrompt(prompt.Data.Text, interview, profile.Data),
            [new ModelMessage(ModelRole.User, context)],
            ConsulSpeaksFirst: true,
            LiveSessionKind.FeedbackDiscussion);
    }
}
