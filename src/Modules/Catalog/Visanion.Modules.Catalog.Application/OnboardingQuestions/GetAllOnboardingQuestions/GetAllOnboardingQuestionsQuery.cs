namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetAllOnboardingQuestions;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;

public sealed record GetAllOnboardingQuestionsQuery(Guid VisaTypeId) : IQuery<IReadOnlyList<OnboardingQuestionSummaryResponse>>;

internal sealed class GetAllOnboardingQuestionsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetAllOnboardingQuestionsQuery, IReadOnlyList<OnboardingQuestionSummaryResponse>>
{
    private const string Sql =
        $"""
        SELECT
            q.id AS {nameof(OnboardingQuestionSummaryResponse.Id)},
            q.key AS {nameof(OnboardingQuestionSummaryResponse.Key)},
            q.answer_type AS {nameof(OnboardingQuestionSummaryResponse.AnswerType)},
            d.text AS {nameof(OnboardingQuestionSummaryResponse.Text)},
            q.is_required AS {nameof(OnboardingQuestionSummaryResponse.IsRequired)},
            q.sort_order AS {nameof(OnboardingQuestionSummaryResponse.SortOrder)},
            q.is_active AS {nameof(OnboardingQuestionSummaryResponse.IsActive)}
        FROM catalog.onboarding_questions q
        JOIN catalog.onboarding_question_translations d
            ON d.onboarding_question_id = q.id AND d.locale = @DefaultLocale
        WHERE q.visa_type_id = @VisaTypeId
        ORDER BY q.sort_order, q.key
        """;

    public async Task<Result<IReadOnlyList<OnboardingQuestionSummaryResponse>>> Handle(
        GetAllOnboardingQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var questions = await connection.QueryAsync<OnboardingQuestionSummaryResponse>(
            new CommandDefinition(
                Sql,
                new { request.VisaTypeId, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return questions.AsList();
    }
}
