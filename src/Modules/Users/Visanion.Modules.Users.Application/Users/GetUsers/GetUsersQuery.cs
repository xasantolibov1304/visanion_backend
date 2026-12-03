namespace Visanion.Modules.Users.Application.Users.GetUsers;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;
using Visanion.Modules.Users.Application.Abstractions.Billing;

public sealed record GetUsersQuery(
    PagingRequest<AdminUserSummaryResponse> Paging,
    AdminUserFilter? Filter = null) : IPagedListQuery<AdminUserSummaryResponse>;

internal sealed class GetUsersQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    IBillingService billingService)
    : IPagedListQueryHandler<GetUsersQuery, AdminUserSummaryResponse>
{
    private const string UsersSql =
        """
        SELECT
            a.id,
            a.email,
            a.email_verified AS email_confirmed,
            u.first_name,
            u.last_name,
            u.country_code,
            u.preferred_locale,
            COALESCE(
                (SELECT array_agg(r.role ORDER BY r.role) FROM users.user_roles r WHERE r.user_id = a.id),
                ARRAY[]::text[]) AS roles,
            a.id = ANY(@SubscriberIds) AS is_subscriber,
            a.created_on_utc
        FROM users.accounts a
        LEFT JOIN users.users u ON u.id = a.id
        """;

    private const string WhereSql =
        """
        WHERE (@Search::text IS NULL
               OR x.email ILIKE @Search
               OR x.first_name ILIKE @Search
               OR x.last_name ILIKE @Search)
          AND (@Role::text IS NULL OR @Role = ANY(x.roles))
          AND (@IsSubscriber::boolean IS NULL OR x.is_subscriber = @IsSubscriber)
        """;

    private const string CountSql = $"SELECT COUNT(*) FROM ({UsersSql}) x {WhereSql}";

    public async Task<PagedList<AdminUserSummaryResponse>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter ?? AdminUserFilter.None;

        var subscriberIds = await billingService.GetSubscriberIdsAsync(cancellationToken);

        var parameters = new
        {
            Search = LikePatterns.Contains(filter.Search),
            Role = string.IsNullOrWhiteSpace(filter.Role) ? null : filter.Role.Trim(),
            SubscriberIds = subscriberIds.ToArray(),
            filter.IsSubscriber,
            Offset = request.Paging.First,
            PageSize = request.Paging.Rows
        };

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var rows = await connection.QueryAsync<AdminUserRow>(
            new CommandDefinition(DataSql(request.Paging), parameters, cancellationToken: cancellationToken));

        var totalCount = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(CountSql, parameters, cancellationToken: cancellationToken));

        return new PagedList<AdminUserSummaryResponse>([.. rows.Select(row => row.ToResponse())], totalCount);
    }

    private static string DataSql(PagingRequest<AdminUserSummaryResponse> paging) =>
        $"""
        SELECT
            x.id AS {nameof(AdminUserRow.Id)},
            x.email AS {nameof(AdminUserRow.Email)},
            x.email_confirmed AS {nameof(AdminUserRow.EmailConfirmed)},
            x.first_name AS {nameof(AdminUserRow.FirstName)},
            x.last_name AS {nameof(AdminUserRow.LastName)},
            x.country_code AS {nameof(AdminUserRow.CountryCode)},
            x.preferred_locale AS {nameof(AdminUserRow.PreferredLocale)},
            x.roles AS {nameof(AdminUserRow.Roles)},
            x.is_subscriber AS {nameof(AdminUserRow.IsSubscriber)},
            x.created_on_utc AS {nameof(AdminUserRow.CreatedOnUtc)}
        FROM ({UsersSql}) x
        {WhereSql}
        ORDER BY x.{paging.SortBy} {paging.SortDirection} NULLS LAST, x.id
        OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
        """;

    private sealed class AdminUserRow
    {
        public Guid Id { get; init; }

        public string Email { get; init; } = string.Empty;

        public bool EmailConfirmed { get; init; }

        public string? FirstName { get; init; }

        public string? LastName { get; init; }

        public string? CountryCode { get; init; }

        public string? PreferredLocale { get; init; }

        public string[] Roles { get; init; } = [];

        public bool IsSubscriber { get; init; }

        public DateTime? CreatedOnUtc { get; init; }

        public AdminUserSummaryResponse ToResponse() =>
            new(Id, Email, EmailConfirmed, FirstName, LastName, CountryCode, PreferredLocale, Roles, IsSubscriber, CreatedOnUtc);
    }
}
