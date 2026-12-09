namespace Visanion.Modules.Catalog.Application.VisaTypes;

using System.Data.Common;
using Dapper;

internal static class ActiveVisaTypeLookup
{
    private const string ByCodeSql =
        """
        SELECT v.id
        FROM catalog.visa_types v
        JOIN catalog.countries c ON c.id = v.country_id
        WHERE c.code = @CountryCode
          AND v.code = @VisaTypeCode
          AND c.is_active
          AND v.is_active
        """;

    private const string ByIdSql =
        """
        SELECT EXISTS (
            SELECT 1
            FROM catalog.visa_types v
            JOIN catalog.countries c ON c.id = v.country_id
            WHERE v.id = @VisaTypeId
              AND c.is_active
              AND v.is_active)
        """;

    public static async Task<Guid?> FindIdAsync(
        DbConnection connection,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken) =>
        await connection.QuerySingleOrDefaultAsync<Guid?>(
            new CommandDefinition(
                ByCodeSql,
                new { CountryCode = countryCode, VisaTypeCode = visaTypeCode },
                cancellationToken: cancellationToken));

    public static async Task<bool> IsActiveAsync(
        DbConnection connection,
        Guid visaTypeId,
        CancellationToken cancellationToken) =>
        await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(ByIdSql, new { VisaTypeId = visaTypeId }, cancellationToken: cancellationToken));
}
