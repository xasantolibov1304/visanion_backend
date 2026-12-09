namespace Visanion.Modules.Catalog.Application.Questions;

using System.Data.Common;
using Dapper;
using Visanion.Common.Application.Localization;

internal static class VisaTypeQuestionReader
{
    private const string Sql =
        $"""
        SELECT
            q.id AS {nameof(VisaTypeQuestionResponse.Id)},
            COALESCE(t.text, d.text) AS {nameof(VisaTypeQuestionResponse.Text)},
            q.sort_order AS {nameof(VisaTypeQuestionResponse.SortOrder)}
        FROM catalog.questions q
        JOIN catalog.question_translations d ON d.question_id = q.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.question_translations t ON t.question_id = q.id AND t.locale = @Locale
        WHERE q.visa_type_id = @VisaTypeId
          AND q.is_active
        ORDER BY q.sort_order, q.id
        """;

    public static async Task<IReadOnlyList<VisaTypeQuestionResponse>> ReadActiveAsync(
        DbConnection connection,
        Guid visaTypeId,
        string locale,
        CancellationToken cancellationToken) =>
        (await connection.QueryAsync<VisaTypeQuestionResponse>(
            new CommandDefinition(
                Sql,
                new { VisaTypeId = visaTypeId, Locale = locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken))).AsList();
}
