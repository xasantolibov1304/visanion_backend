namespace Visanion.Modules.Interviews.Application.Abstractions.Catalog;

using Visanion.Common.Domain;

public interface ICatalogService
{
    Task<Result<ConsulPrompt>> GetActiveConsulPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);

    Task<Result<ConsulPrompt>> GetActiveFeedbackPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);

    Task<Result<ConsulPrompt>> GetActiveFeedbackDiscussionPromptAsync(
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken = default);

    Task<Result<ConsulPrompt>> GetPromptAsync(Guid promptVersionId, CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyList<string>>> GetQuestionsAsync(
        string countryCode,
        string visaTypeCode,
        string language,
        CancellationToken cancellationToken = default);

    Task<Result<IReadOnlyDictionary<string, string>>> GetVisaTypeNamesAsync(
        string countryCode,
        string locale,
        CancellationToken cancellationToken = default);
}

public sealed record ConsulPrompt(Guid Id, string Text);
