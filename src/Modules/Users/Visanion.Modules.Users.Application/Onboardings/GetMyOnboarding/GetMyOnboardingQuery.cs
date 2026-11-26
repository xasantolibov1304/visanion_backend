namespace Visanion.Modules.Users.Application.Onboardings.GetMyOnboarding;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Domain.Onboardings;

public sealed record GetMyOnboardingQuery(Guid VisaTypeId) : IQuery<MyOnboardingResponse>;

internal sealed class GetMyOnboardingQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyOnboardingQuery, MyOnboardingResponse>
{
    private const string OnboardingSql =
        $"""
        SELECT
            o.id AS {nameof(OnboardingRow.Id)},
            o.visa_type_id AS {nameof(OnboardingRow.VisaTypeId)},
            o.created_on_utc AS {nameof(OnboardingRow.CreatedOnUtc)},
            o.updated_on_utc AS {nameof(OnboardingRow.UpdatedOnUtc)}
        FROM users.onboardings o
        WHERE o.user_id = @UserId
          AND o.visa_type_id = @VisaTypeId
        """;

    private const string AnswersSql =
        """
        SELECT a.question_key, a.value
        FROM users.onboarding_answers a
        WHERE a.onboarding_id = @OnboardingId
        """;

    public async Task<Result<MyOnboardingResponse>> Handle(GetMyOnboardingQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var onboarding = await connection.QuerySingleOrDefaultAsync<OnboardingRow>(
            new CommandDefinition(
                OnboardingSql,
                new { currentUser.UserId, request.VisaTypeId },
                cancellationToken: cancellationToken));

        if (onboarding is null)
        {
            return Result.Failure<MyOnboardingResponse>(OnboardingErrors.NotFound);
        }

        var answers = await connection.QueryAsync<(string QuestionKey, string Value)>(
            new CommandDefinition(AnswersSql, new { OnboardingId = onboarding.Id }, cancellationToken: cancellationToken));

        return new MyOnboardingResponse(onboarding.VisaTypeId, onboarding.CreatedOnUtc, onboarding.UpdatedOnUtc)
        {
            Answers = answers.ToDictionary(answer => answer.QuestionKey, answer => answer.Value, StringComparer.Ordinal)
        };
    }

    private sealed record OnboardingRow(Guid Id, Guid VisaTypeId, DateTime CreatedOnUtc, DateTime UpdatedOnUtc);
}
