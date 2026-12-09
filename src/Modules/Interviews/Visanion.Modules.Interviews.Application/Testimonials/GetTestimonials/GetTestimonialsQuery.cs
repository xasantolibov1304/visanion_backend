namespace Visanion.Modules.Interviews.Application.Testimonials.GetTestimonials;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Catalog;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record GetTestimonialsQuery(string Locale) : IQuery<IReadOnlyList<TestimonialResponse>>;

internal sealed class GetTestimonialsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICatalogService catalogService) : IQueryHandler<GetTestimonialsQuery, IReadOnlyList<TestimonialResponse>>
{
    private const string Sql =
        $"""
        SELECT
            t.id AS {nameof(TestimonialRow.Id)},
            t.rating AS {nameof(TestimonialRow.Rating)},
            t.text AS {nameof(TestimonialRow.Text)},
            t.author_name AS {nameof(TestimonialRow.AuthorName)},
            t.country_code AS {nameof(TestimonialRow.CountryCode)},
            t.visa_type_code AS {nameof(TestimonialRow.VisaTypeCode)}
        FROM interviews.testimonials t
        WHERE t.status = @Approved
          AND t.show_publicly
        ORDER BY t.moderated_on_utc DESC, t.id
        LIMIT @Limit
        """;

    public async Task<Result<IReadOnlyList<TestimonialResponse>>> Handle(
        GetTestimonialsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var rows = (await connection.QueryAsync<TestimonialRow>(
            new CommandDefinition(
                Sql,
                new { Approved = (int)TestimonialStatus.Approved, Limit = TestimonialLimits.PublicListSize },
                cancellationToken: cancellationToken))).AsList();

        var visaTypeNames = new Dictionary<string, IReadOnlyDictionary<string, string>>(StringComparer.Ordinal);
        foreach (var countryCode in rows.Select(row => row.CountryCode).Distinct(StringComparer.Ordinal))
        {
            var names = await catalogService.GetVisaTypeNamesAsync(countryCode, request.Locale, cancellationToken);
            visaTypeNames[countryCode] = names.IsSuccess ? names.Data : new Dictionary<string, string>();
        }

        return rows
            .Select(row => row.ToResponse(visaTypeNames[row.CountryCode].GetValueOrDefault(row.VisaTypeCode, row.VisaTypeCode)))
            .ToList();
    }

    private sealed class TestimonialRow
    {
        public Guid Id { get; init; }
        public int Rating { get; init; }
        public string Text { get; init; } = string.Empty;
        public string AuthorName { get; init; } = string.Empty;
        public string CountryCode { get; init; } = string.Empty;
        public string VisaTypeCode { get; init; } = string.Empty;

        public TestimonialResponse ToResponse(string visaTypeName) =>
            new(Id, Rating, Text, AuthorName, CountryCode, VisaTypeCode, visaTypeName);
    }
}
