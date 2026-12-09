namespace Visanion.Modules.Catalog.Application.SuccessStories.GetSuccessStories;

using Dapper;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Files;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetSuccessStoriesQuery(string Locale) : IQuery<IReadOnlyList<SuccessStoryResponse>>;

internal sealed class GetSuccessStoriesQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IFileStorage fileStorage,
    IOptions<CatalogOptions> options) : IQueryHandler<GetSuccessStoriesQuery, IReadOnlyList<SuccessStoryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            s.id AS {nameof(SuccessStoryRow.Id)},
            c.code AS {nameof(SuccessStoryRow.CountryCode)},
            v.code AS {nameof(SuccessStoryRow.VisaTypeCode)},
            COALESCE(vt.name, vd.name) AS {nameof(SuccessStoryRow.VisaTypeName)},
            COALESCE(t.city, d.city) AS {nameof(SuccessStoryRow.City)},
            COALESCE(t.title, d.title) AS {nameof(SuccessStoryRow.Title)},
            COALESCE(t.body, d.body) AS {nameof(SuccessStoryRow.Body)},
            s.image_key AS {nameof(SuccessStoryRow.ImageKey)}
        FROM catalog.success_stories s
        JOIN catalog.visa_types v ON v.id = s.visa_type_id
        JOIN catalog.countries c ON c.id = v.country_id
        JOIN catalog.success_story_translations d ON d.success_story_id = s.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.success_story_translations t ON t.success_story_id = s.id AND t.locale = @Locale
        JOIN catalog.visa_type_translations vd ON vd.visa_type_id = v.id AND vd.locale = @DefaultLocale
        LEFT JOIN catalog.visa_type_translations vt ON vt.visa_type_id = v.id AND vt.locale = @Locale
        WHERE s.is_published
          AND s.has_applicant_consent
          AND v.is_active
          AND c.is_active
        ORDER BY s.sort_order, s.created_on_utc DESC, s.id
        """;

    public async Task<Result<IReadOnlyList<SuccessStoryResponse>>> Handle(
        GetSuccessStoriesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var rows = await connection.QueryAsync<SuccessStoryRow>(
            new CommandDefinition(
                Sql,
                new { request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        var stories = new List<SuccessStoryResponse>();
        foreach (var row in rows)
        {
            stories.Add(row.ToResponse() with
            {
                ImageUrl = await SuccessStoryImageUrl.CreateAsync(fileStorage, row.ImageKey, options.Value, cancellationToken)
            });
        }

        return stories;
    }

    private sealed class SuccessStoryRow
    {
        public Guid Id { get; init; }
        public string CountryCode { get; init; } = string.Empty;
        public string VisaTypeCode { get; init; } = string.Empty;
        public string VisaTypeName { get; init; } = string.Empty;
        public string City { get; init; } = string.Empty;
        public string Title { get; init; } = string.Empty;
        public string Body { get; init; } = string.Empty;
        public string? ImageKey { get; init; }

        public SuccessStoryResponse ToResponse() => new(Id, CountryCode, VisaTypeCode, VisaTypeName, City, Title, Body);
    }
}
