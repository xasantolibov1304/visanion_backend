namespace Visanion.Modules.Catalog.Application.SuccessStories.GetAllSuccessStories;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAllSuccessStoriesQuery : IQuery<IReadOnlyList<SuccessStorySummaryResponse>>;

internal sealed class GetAllSuccessStoriesQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAllSuccessStoriesQuery, IReadOnlyList<SuccessStorySummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            s.id AS {nameof(SuccessStorySummaryResponse.Id)},
            v.code AS {nameof(SuccessStorySummaryResponse.VisaTypeCode)},
            d.title AS {nameof(SuccessStorySummaryResponse.Title)},
            s.sort_order AS {nameof(SuccessStorySummaryResponse.SortOrder)},
            s.is_published AS {nameof(SuccessStorySummaryResponse.IsPublished)},
            s.image_key IS NOT NULL AS {nameof(SuccessStorySummaryResponse.HasImage)},
            s.updated_on_utc AS {nameof(SuccessStorySummaryResponse.UpdatedOnUtc)}
        FROM catalog.success_stories s
        JOIN catalog.visa_types v ON v.id = s.visa_type_id
        JOIN catalog.success_story_translations d ON d.success_story_id = s.id AND d.locale = @DefaultLocale
        ORDER BY s.sort_order, s.created_on_utc DESC, s.id
        """;

    public async Task<Result<IReadOnlyList<SuccessStorySummaryResponse>>> Handle(
        GetAllSuccessStoriesQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var stories = await connection.QueryAsync<SuccessStorySummaryResponse>(
            new CommandDefinition(Sql, new { DefaultLocale = Locales.Default }, cancellationToken: cancellationToken));

        return stories.AsList();
    }
}
