namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestion;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public sealed record GetOnboardingQuestionQuery(Guid Id) : IQuery<OnboardingQuestionDetailsResponse>;

internal sealed class GetOnboardingQuestionQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetOnboardingQuestionQuery, OnboardingQuestionDetailsResponse>
{
    private const string QuestionSql =
        $"""
        SELECT
            q.id AS {nameof(OnboardingQuestionDetailsResponse.Id)},
            q.visa_type_id AS {nameof(OnboardingQuestionDetailsResponse.VisaTypeId)},
            q.key AS {nameof(OnboardingQuestionDetailsResponse.Key)},
            q.answer_type AS {nameof(OnboardingQuestionDetailsResponse.AnswerType)},
            q.is_required AS {nameof(OnboardingQuestionDetailsResponse.IsRequired)},
            q.sort_order AS {nameof(OnboardingQuestionDetailsResponse.SortOrder)},
            q.is_active AS {nameof(OnboardingQuestionDetailsResponse.IsActive)},
            q.created_on_utc AS {nameof(OnboardingQuestionDetailsResponse.CreatedOnUtc)},
            q.updated_on_utc AS {nameof(OnboardingQuestionDetailsResponse.UpdatedOnUtc)}
        FROM catalog.onboarding_questions q
        WHERE q.id = @Id
        """;

    private const string TextsSql =
        """
        SELECT t.locale, t.text
        FROM catalog.onboarding_question_translations t
        WHERE t.onboarding_question_id = @OwnerId
        """;

    public async Task<Result<OnboardingQuestionDetailsResponse>> Handle(
        GetOnboardingQuestionQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var question = await connection.QuerySingleOrDefaultAsync<OnboardingQuestionDetailsResponse>(
            new CommandDefinition(QuestionSql, new { request.Id }, cancellationToken: cancellationToken));

        if (question is null)
        {
            return Result.Failure<OnboardingQuestionDetailsResponse>(OnboardingQuestionErrors.NotFound);
        }

        return question with { Texts = await TranslationReader.ReadAsync(connection, TextsSql, question.Id, cancellationToken) };
    }
}
