namespace Visanion.Modules.Catalog.Application.VisaTypes.IsVisaTypeActive;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record IsVisaTypeActiveQuery(Guid VisaTypeId) : IQuery<bool>;

internal sealed class IsVisaTypeActiveQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<IsVisaTypeActiveQuery, bool>
{
    private const string Sql =
        """
        SELECT EXISTS (
            SELECT 1
            FROM catalog.visa_types v
            JOIN catalog.countries c ON c.id = v.country_id
            WHERE v.id = @VisaTypeId
              AND v.is_active
              AND c.is_active)
        """;

    public async Task<Result<bool>> Handle(IsVisaTypeActiveQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        return await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(Sql, new { request.VisaTypeId }, cancellationToken: cancellationToken));
    }
}
