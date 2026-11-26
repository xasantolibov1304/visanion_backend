namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.GetOnboardingQuestions;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Localization;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record GetOnboardingQuestionsQuery(Guid VisaTypeId, string Locale)
    : IQuery<IReadOnlyList<OnboardingQuestionResponse>>;

internal sealed class GetOnboardingQuestionsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetOnboardingQuestionsQuery, IReadOnlyList<OnboardingQuestionResponse>>
{
    private const string VisaTypeSql =
        """
        SELECT EXISTS (
            SELECT 1
            FROM catalog.visa_types v
            JOIN catalog.countries c ON c.id = v.country_id
            WHERE v.id = @VisaTypeId
              AND v.is_active
              AND c.is_active)
        """;

    private const string QuestionsSql =
        $"""
        SELECT
            q.key AS {nameof(OnboardingQuestionResponse.Key)},
            q.answer_type AS {nameof(OnboardingQuestionResponse.AnswerType)},
            q.is_required AS {nameof(OnboardingQuestionResponse.IsRequired)},
            COALESCE(t.text, d.text) AS {nameof(OnboardingQuestionResponse.Text)}
        FROM catalog.onboarding_questions q
        JOIN catalog.onboarding_question_translations d
            ON d.onboarding_question_id = q.id AND d.locale = @DefaultLocale
        LEFT JOIN catalog.onboarding_question_translations t
            ON t.onboarding_question_id = q.id AND t.locale = @Locale
        WHERE q.visa_type_id = @VisaTypeId
          AND q.is_active
        ORDER BY q.sort_order, q.key
        """;

    public async Task<Result<IReadOnlyList<OnboardingQuestionResponse>>> Handle(
        GetOnboardingQuestionsQuery request,
        CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var visaTypeIsActive = await connection.ExecuteScalarAsync<bool>(
            new CommandDefinition(VisaTypeSql, new { request.VisaTypeId }, cancellationToken: cancellationToken));

        if (!visaTypeIsActive)
        {
            return Result.Failure<IReadOnlyList<OnboardingQuestionResponse>>(VisaTypeErrors.NotFound);
        }

        var questions = await connection.QueryAsync<OnboardingQuestionResponse>(
            new CommandDefinition(
                QuestionsSql,
                new { request.VisaTypeId, request.Locale, DefaultLocale = Locales.Default },
                cancellationToken: cancellationToken));

        return questions.AsList();
    }
}
