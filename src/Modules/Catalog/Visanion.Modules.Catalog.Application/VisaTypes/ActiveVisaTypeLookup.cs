namespace Visanion.Modules.Catalog.Application.VisaTypes;

using System.Data.Common;
using Dapper;

internal static class ActiveVisaTypeLookup
{
    private const string Sql =
        """
        SELECT v.id
        FROM catalog.visa_types v
        JOIN catalog.countries c ON c.id = v.country_id
        WHERE c.code = @CountryCode
          AND v.code = @VisaTypeCode
          AND c.is_active
          AND v.is_active
        """;

    public static async Task<Guid?> FindIdAsync(
        DbConnection connection,
        string countryCode,
        string visaTypeCode,
        CancellationToken cancellationToken) =>
        await connection.QuerySingleOrDefaultAsync<Guid?>(
            new CommandDefinition(
                Sql,
                new { CountryCode = countryCode, VisaTypeCode = visaTypeCode },
                cancellationToken: cancellationToken));
}
