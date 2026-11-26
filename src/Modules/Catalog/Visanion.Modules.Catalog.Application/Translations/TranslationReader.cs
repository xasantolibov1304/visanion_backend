namespace Visanion.Modules.Catalog.Application.Translations;

using System.Data.Common;
using Dapper;

internal static class TranslationReader
{
    public static async Task<IReadOnlyDictionary<string, string>> ReadAsync(
        DbConnection connection,
        string sql,
        Guid ownerId,
        CancellationToken cancellationToken)
    {
        var rows = await connection.QueryAsync<(string Locale, string Text)>(
            new CommandDefinition(sql, new { OwnerId = ownerId }, cancellationToken: cancellationToken));

        return rows.ToDictionary(row => row.Locale, row => row.Text, StringComparer.Ordinal);
    }
}
