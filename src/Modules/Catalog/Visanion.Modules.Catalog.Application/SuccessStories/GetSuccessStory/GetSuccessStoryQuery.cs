namespace Visanion.Modules.Catalog.Application.SuccessStories.GetSuccessStory;

using Dapper;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.SuccessStories;

public sealed record GetSuccessStoryQuery(Guid Id) : IQuery<SuccessStoryDetailsResponse>;

internal sealed class GetSuccessStoryQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IFileStorage fileStorage,
    IOptions<CatalogOptions> options) : IQueryHandler<GetSuccessStoryQuery, SuccessStoryDetailsResponse>
{
    private const string StorySql =
        $"""
        SELECT
            s.id AS {nameof(StoryRow.Id)},
            s.visa_type_id AS {nameof(StoryRow.VisaTypeId)},
            s.sort_order AS {nameof(StoryRow.SortOrder)},
            s.has_applicant_consent AS {nameof(StoryRow.HasApplicantConsent)},
            s.is_published AS {nameof(StoryRow.IsPublished)},
            s.image_key AS {nameof(StoryRow.ImageKey)},
            s.created_on_utc AS {nameof(StoryRow.CreatedOnUtc)},
            s.updated_on_utc AS {nameof(StoryRow.UpdatedOnUtc)}
        FROM catalog.success_stories s
        WHERE s.id = @Id
        """;

    private const string TextsSql =
        $"""
        SELECT
            t.locale AS {nameof(TextRow.Locale)},
            t.city AS {nameof(TextRow.City)},
            t.title AS {nameof(TextRow.Title)},
            t.body AS {nameof(TextRow.Body)}
        FROM catalog.success_story_translations t
        WHERE t.success_story_id = @Id
        """;

    public async Task<Result<SuccessStoryDetailsResponse>> Handle(GetSuccessStoryQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var story = await connection.QuerySingleOrDefaultAsync<StoryRow>(
            new CommandDefinition(StorySql, new { request.Id }, cancellationToken: cancellationToken));

        if (story is null)
        {
            return Result.Failure<SuccessStoryDetailsResponse>(SuccessStoryErrors.NotFound);
        }

        var texts = (await connection.QueryAsync<TextRow>(
            new CommandDefinition(TextsSql, new { request.Id }, cancellationToken: cancellationToken))).AsList();

        return story.ToResponse() with
        {
            Cities = texts.ToDictionary(text => text.Locale, text => text.City, StringComparer.Ordinal),
            Titles = texts.ToDictionary(text => text.Locale, text => text.Title, StringComparer.Ordinal),
            Bodies = texts.ToDictionary(text => text.Locale, text => text.Body, StringComparer.Ordinal),
            ImageUrl = await SuccessStoryImageUrl.CreateAsync(fileStorage, story.ImageKey, options.Value, cancellationToken)
        };
    }

    private sealed class StoryRow
    {
        public Guid Id { get; init; }
        public Guid VisaTypeId { get; init; }
        public int SortOrder { get; init; }
        public bool HasApplicantConsent { get; init; }
        public bool IsPublished { get; init; }
        public string? ImageKey { get; init; }
        public DateTime CreatedOnUtc { get; init; }
        public DateTime UpdatedOnUtc { get; init; }

        public SuccessStoryDetailsResponse ToResponse() =>
            new(Id, VisaTypeId, SortOrder, HasApplicantConsent, IsPublished, CreatedOnUtc, UpdatedOnUtc);
    }

    private sealed class TextRow
    {
        public string Locale { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Body { get; init; } = string.Empty;
    }
}
