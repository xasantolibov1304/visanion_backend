namespace Visanion.Modules.Interviews.Application.FeedbackReports.Prompts;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Application.Interviews.Prompts;
using Visanion.Modules.Interviews.Domain.FeedbackReports;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed class FeedbackRequestBuilder(
    ICatalogService catalogService,
    IUsersService usersService,
    IDocumentsService documentsService,
    IOptions<InterviewOptions> options)
{
    public async Task<Result<FeedbackRequest>> BuildAsync(Interview interview, CancellationToken cancellationToken = default)
    {
        var profile = await usersService.GetApplicantProfileAsync(interview.UserId, cancellationToken);
        if (profile.IsFailure)
        {
            return Result.Failure<FeedbackRequest>(InterviewErrors.ProfileRequired);
        }

        if (!profile.Data.HasAiProcessingConsent)
        {
            return Result.Failure<FeedbackRequest>(InterviewErrors.ConsentMissing);
        }

        var prompt = await catalogService.GetActiveFeedbackPromptAsync(
            interview.CountryCode,
            interview.VisaTypeCode,
            cancellationToken);

        if (prompt.IsFailure)
        {
            return Result.Failure<FeedbackRequest>(FeedbackReportErrors.PromptUnavailable);
        }

        var documents = await documentsService.GetApplicantDocumentsAsync(
            interview.UserId,
            interview.CountryCode,
            interview.VisaTypeCode,
            cancellationToken);

        var transcript = FeedbackPromptRenderer.RenderTranscript(interview.AnsweredTurns);

        var modelRequest = new ModelRequest(
            ModelTier.Strong,
            FeedbackPromptRenderer.RenderSystemPrompt(prompt.Data.Text, interview, profile.Data),
            [new ModelMessage(ModelRole.User, InterviewPromptRenderer.WithDocuments(documents, transcript))],
            options.Value.FeedbackMaxOutputTokens,
            FeedbackDraftSchema.Json);

        return new FeedbackRequest(prompt.Data.Id, modelRequest);
    }
}
