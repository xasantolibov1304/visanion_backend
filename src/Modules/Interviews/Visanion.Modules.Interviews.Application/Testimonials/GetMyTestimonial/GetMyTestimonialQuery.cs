namespace Visanion.Modules.Interviews.Application.Testimonials.GetMyTestimonial;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record GetMyTestimonialQuery : IQuery<MyTestimonialResponse>;

internal sealed class GetMyTestimonialQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyTestimonialQuery, MyTestimonialResponse>
{
    private const string Sql =
        $"""
        SELECT
            t.id AS {nameof(MyTestimonialResponse.Id)},
            t.rating AS {nameof(MyTestimonialResponse.Rating)},
            t.text AS {nameof(MyTestimonialResponse.Text)},
            t.show_publicly AS {nameof(MyTestimonialResponse.ShowPublicly)},
            t.status AS {nameof(MyTestimonialResponse.Status)},
            t.created_on_utc AS {nameof(MyTestimonialResponse.CreatedOnUtc)},
            t.updated_on_utc AS {nameof(MyTestimonialResponse.UpdatedOnUtc)}
        FROM interviews.testimonials t
        WHERE t.user_id = @UserId
        """;

    public async Task<Result<MyTestimonialResponse>> Handle(GetMyTestimonialQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var testimonial = await connection.QuerySingleOrDefaultAsync<MyTestimonialResponse>(
            new CommandDefinition(Sql, new { currentUser.UserId }, cancellationToken: cancellationToken));

        return testimonial is null
            ? Result.Failure<MyTestimonialResponse>(TestimonialErrors.NotFound)
            : testimonial;
    }
}
