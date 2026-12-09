namespace Visanion.Modules.Interviews.Application.Testimonials.GetAllTestimonials;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record GetAllTestimonialsQuery(
    PagingRequest<AdminTestimonialSummaryResponse> Paging,
    TestimonialStatus? Status = null) : IPagedListQuery<AdminTestimonialSummaryResponse>;

internal sealed class GetAllTestimonialsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IPagedListQueryHandler<GetAllTestimonialsQuery, AdminTestimonialSummaryResponse>
{
    private const string WhereSql = "WHERE (@Status::integer IS NULL OR t.status = @Status)";

    private const string CountSql = $"SELECT COUNT(*) FROM interviews.testimonials t {WhereSql}";

    public async Task<PagedList<AdminTestimonialSummaryResponse>> Handle(
        GetAllTestimonialsQuery request,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            Status = (int?)request.Status,
            Offset = request.Paging.First,
            PageSize = request.Paging.Rows
        };

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var items = (await connection.QueryAsync<AdminTestimonialSummaryResponse>(
            new CommandDefinition(DataSql(request.Paging), parameters, cancellationToken: cancellationToken))).AsList();

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<AdminTestimonialSummaryResponse>(items, totalCount);
    }

    private static string DataSql(PagingRequest<AdminTestimonialSummaryResponse> paging) =>
        $"""
        SELECT
            t.id AS {nameof(AdminTestimonialSummaryResponse.Id)},
            t.user_id AS {nameof(AdminTestimonialSummaryResponse.UserId)},
            t.rating AS {nameof(AdminTestimonialSummaryResponse.Rating)},
            t.text AS {nameof(AdminTestimonialSummaryResponse.Text)},
            t.author_name AS {nameof(AdminTestimonialSummaryResponse.AuthorName)},
            t.country_code AS {nameof(AdminTestimonialSummaryResponse.CountryCode)},
            t.visa_type_code AS {nameof(AdminTestimonialSummaryResponse.VisaTypeCode)},
            t.show_publicly AS {nameof(AdminTestimonialSummaryResponse.ShowPublicly)},
            t.status AS {nameof(AdminTestimonialSummaryResponse.Status)},
            t.created_on_utc AS {nameof(AdminTestimonialSummaryResponse.CreatedOnUtc)},
            t.updated_on_utc AS {nameof(AdminTestimonialSummaryResponse.UpdatedOnUtc)},
            t.moderated_on_utc AS {nameof(AdminTestimonialSummaryResponse.ModeratedOnUtc)}
        FROM interviews.testimonials t
        {WhereSql}
        ORDER BY t.{paging.SortBy} {paging.SortDirection}, t.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;
}
