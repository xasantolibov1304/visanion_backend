namespace Visanion.Modules.Interviews.Catalog;

using MediatR;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.PromptVersions.GetActivePrompt;
using Visanion.Modules.Catalog.Application.PromptVersions.GetPromptVersion;
using Visanion.Modules.Catalog.Application.Questions.GetVisaTypeQuestions;
using Visanion.Modules.Catalog.Application.VisaTypes.GetVisaTypes;
using Visanion.Modules.Catalog.Domain.PromptVersions;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;

public sealed class CatalogService(ISender sender) : ICatalogService
{
    public Task<Result<ConsulPrompt>> GetActiveConsulPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        GetActivePromptAsync(PromptPurpose.InterviewConsul, countryCode, visaTypeCode, cancellationToken);

    public Task<Result<ConsulPrompt>> GetActiveFeedbackPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        GetActivePromptAsync(PromptPurpose.InterviewFeedback, countryCode, visaTypeCode, cancellationToken);

    public Task<Result<ConsulPrompt>> GetActiveFeedbackDiscussionPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default) =>
        GetActivePromptAsync(PromptPurpose.FeedbackDiscussion, countryCode, visaTypeCode, cancellationToken);

    public async Task<Result<ConsulPrompt>> GetPromptAsync(Guid promptVersionId, CancellationToken cancellationToken = default)
    {
        var prompt = await sender.Send(new GetPromptVersionQuery(promptVersionId), cancellationToken);

        return prompt.IsSuccess
            ? new ConsulPrompt(prompt.Data.Id, prompt.Data.Text)
            : Result.Failure<ConsulPrompt>(prompt.Error);
    }

    public async Task<Result<IReadOnlyList<string>>> GetQuestionsAsync(
        string countryCode,
        string visaTypeCode,
        string language,
        CancellationToken cancellationToken = default)
    {
        var questions = await sender.Send(
            new GetVisaTypeQuestionsQuery(countryCode, visaTypeCode, language),
            cancellationToken);

        return questions.IsSuccess
            ? Result.Success<IReadOnlyList<string>>([.. questions.Data.Select(question => question.Text)])
            : Result.Failure<IReadOnlyList<string>>(questions.Error);
    }

    public async Task<Result<IReadOnlyDictionary<string, string>>> GetVisaTypeNamesAsync(
        string countryCode,
        string locale,
        CancellationToken cancellationToken = default)
    {
        var visaTypes = await sender.Send(new GetVisaTypesQuery(countryCode, locale), cancellationToken);

        return visaTypes.IsSuccess
            ? Result.Success<IReadOnlyDictionary<string, string>>(
                visaTypes.Data.ToDictionary(visaType => visaType.Code, visaType => visaType.Name, StringComparer.Ordinal))
            : Result.Failure<IReadOnlyDictionary<string, string>>(visaTypes.Error);
    }

    private async Task<Result<ConsulPrompt>> GetActivePromptAsync(
        PromptPurpose purpose,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken)
    {
        var prompt = await sender.Send(new GetActivePromptQuery(purpose, countryCode, visaTypeCode), cancellationToken);

        return prompt.IsSuccess
            ? new ConsulPrompt(prompt.Data.Id, prompt.Data.Text)
            : Result.Failure<ConsulPrompt>(prompt.Error);
    }
}
