namespace Visanion.Modules.Interviews.Application.Interviews.Prompts;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Application.Abstractions.Documents;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.InterviewTurns;

public sealed class ConsulRequestBuilder(
    ICatalogService catalogService,
    IUsersService usersService,
    IDocumentsService documentsService,
    IOptions<InterviewOptions> options)
{
    public async Task<Result<ModelRequest>> BuildAsync(
        Interview interview,
        InterviewTurn turn,
        CancellationToken cancellationToken = default)
    {
        if (interview.PromptVersionId is not { } promptVersionId)
        {
            return Result.Failure<ModelRequest>(InterviewErrors.NotAiInterview);
        }

        var profile = await usersService.GetApplicantProfileAsync(interview.UserId, cancellationToken);
        if (profile.IsFailure)
        {
            return Result.Failure<ModelRequest>(InterviewErrors.ProfileRequired);
        }

        if (!profile.Data.HasAiProcessingConsent)
        {
            return Result.Failure<ModelRequest>(InterviewErrors.ConsentMissing);
        }

        var prompt = await catalogService.GetPromptAsync(promptVersionId, cancellationToken);
        var questions = await catalogService.GetQuestionsAsync(
            interview.CountryCode,
            interview.VisaTypeCode,
            interview.Language,
            cancellationToken);

        if (prompt.IsFailure || questions.IsFailure)
        {
            return Result.Failure<ModelRequest>(InterviewErrors.VisaTypeUnavailable);
        }

        var documents = await documentsService.GetApplicantDocumentsAsync(
            interview.UserId,
            interview.CountryCode,
            interview.VisaTypeCode,
            cancellationToken);

        return new ModelRequest(
            ModelTier.Fast,
            InterviewPromptRenderer.RenderSystemPrompt(prompt.Data.Text, interview, profile.Data, questions.Data, options.Value),
            InterviewPromptRenderer.RenderMessages(interview.TurnsBefore(turn), documents),
            options.Value.ReplyMaxOutputTokens);
    }
}
