namespace Visanion.Common.Application.Localization;

using System.Data.Common;
using Dapper;

public static class TranslationReader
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
