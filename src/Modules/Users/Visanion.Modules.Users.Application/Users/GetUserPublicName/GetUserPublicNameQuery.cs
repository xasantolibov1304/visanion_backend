namespace Visanion.Modules.Users.Application.Users.GetUserPublicName;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Domain.Users;

public sealed record GetUserPublicNameQuery(Guid UserId) : IQuery<UserPublicNameResponse>;

internal sealed class GetUserPublicNameQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetUserPublicNameQuery, UserPublicNameResponse>
{
    private const string Sql =
        $"""
        SELECT
            u.first_name AS {nameof(NameRow.FirstName)},
            u.last_name AS {nameof(NameRow.LastName)}
        FROM users.users u
        WHERE u.id = @UserId
        """;

    public async Task<Result<UserPublicNameResponse>> Handle(GetUserPublicNameQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var name = await connection.QuerySingleOrDefaultAsync<NameRow>(
            new CommandDefinition(Sql, new { request.UserId }, cancellationToken: cancellationToken));

        return name is null
            ? Result.Failure<UserPublicNameResponse>(UserErrors.NotFound)
            : new UserPublicNameResponse(PublicName.Format(name.FirstName, name.LastName));
    }

    private sealed class NameRow
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
    }
}
