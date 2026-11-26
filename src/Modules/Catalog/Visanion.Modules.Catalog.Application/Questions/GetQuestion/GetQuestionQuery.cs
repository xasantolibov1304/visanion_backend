namespace Visanion.Modules.Catalog.Application.Questions.GetQuestion;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.Questions;

public sealed record GetQuestionQuery(Guid Id) : IQuery<QuestionDetailsResponse>;

internal sealed class GetQuestionQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetQuestionQuery, QuestionDetailsResponse>
{
    private const string QuestionSql =
        $"""
        SELECT
            q.id AS {nameof(QuestionDetailsResponse.Id)},
            q.visa_type_id AS {nameof(QuestionDetailsResponse.VisaTypeId)},
            q.sort_order AS {nameof(QuestionDetailsResponse.SortOrder)},
            q.is_active AS {nameof(QuestionDetailsResponse.IsActive)},
            q.created_on_utc AS {nameof(QuestionDetailsResponse.CreatedOnUtc)},
            q.updated_on_utc AS {nameof(QuestionDetailsResponse.UpdatedOnUtc)}
        FROM catalog.questions q
        WHERE q.id = @Id
        """;

    private const string TextsSql =
        """
        SELECT t.locale, t.text
        FROM catalog.question_translations t
        WHERE t.question_id = @OwnerId
        """;

    public async Task<Result<QuestionDetailsResponse>> Handle(GetQuestionQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var question = await connection.QuerySingleOrDefaultAsync<QuestionDetailsResponse>(
            new CommandDefinition(QuestionSql, new { request.Id }, cancellationToken: cancellationToken));

        if (question is null)
        {
            return Result.Failure<QuestionDetailsResponse>(QuestionErrors.NotFound);
        }

        return question with { Texts = await TranslationReader.ReadAsync(connection, TextsSql, question.Id, cancellationToken) };
    }
}
