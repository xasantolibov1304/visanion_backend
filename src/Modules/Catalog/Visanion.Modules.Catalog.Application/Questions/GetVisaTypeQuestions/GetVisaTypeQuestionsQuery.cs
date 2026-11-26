namespace Visanion.Modules.Catalog.Application.Questions.GetVisaTypeQuestions;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.VisaTypes;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetVisaTypeQuestionsQuery(string CountryCode, string VisaTypeCode, string Locale)
    : IQuery<IReadOnlyList<VisaTypeQuestionResponse>>;

internal sealed class GetVisaTypeQuestionsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetVisaTypeQuestionsQuery, IReadOnlyList<VisaTypeQuestionResponse>>
{
    private const string Sql =
        $"""
        SELECT
            q.id AS {nameof(VisaTypeQuestionResponse.Id)},
            COALESCE(t.text, d.text) AS {nameof(VisaTypeQuestionResponse.Text)}
        FROM catalog.questions q
        JOIN catalog.question_translations d ON d.question_id = q.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.question_translations t ON t.question_id = q.id AND t.locale = @Locale
        WHERE q.visa_type_id = @VisaTypeId
          AND q.is_active
        ORDER BY q.sort_order, q.id
        """;

    public async Task<Result<IReadOnlyList<VisaTypeQuestionResponse>>> Handle(
        GetVisaTypeQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var visaTypeId = await ActiveVisaTypeLookup.FindIdAsync(
            connection,
            request.CountryCode,
            request.VisaTypeCode,
            cancellationToken);

        if (visaTypeId is null)
        {
            return Result.Failure<IReadOnlyList<VisaTypeQuestionResponse>>(VisaTypeErrors.NotFound);
        }

        var questions = await connection.QueryAsync<VisaTypeQuestionResponse>(
            new CommandDefinition(
                Sql,
                new { VisaTypeId = visaTypeId, request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return questions.AsList();
    }
}
