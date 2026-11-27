namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;

using Dapper;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record GetMyInterviewQuery(Guid Id) : IQuery<InterviewResponse>;

internal sealed class GetMyInterviewQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyInterviewQuery, InterviewResponse>
{
    private const string InterviewSql =
        $"""
        SELECT
            i.id AS {nameof(InterviewResponse.Id)},
            i.country_code AS {nameof(InterviewResponse.CountryCode)},
            i.visa_type_code AS {nameof(InterviewResponse.VisaTypeCode)},
            i.language AS {nameof(InterviewResponse.Language)},
            i.difficulty AS {nameof(InterviewResponse.Difficulty)},
            i.interviewer AS {nameof(InterviewResponse.Interviewer)},
            i.status AS {nameof(InterviewResponse.Status)},
            i.max_turns AS {nameof(InterviewResponse.MaxTurns)},
            i.started_on_utc AS {nameof(InterviewResponse.StartedOnUtc)},
            i.finished_on_utc AS {nameof(InterviewResponse.FinishedOnUtc)}
        FROM interviews.interviews i
        WHERE i.id = @Id
          AND i.user_id = @UserId
        """;

    private const string TurnsSql =
        $"""
        SELECT
            t.id AS {nameof(InterviewTurnResponse.Id)},
            t.number AS {nameof(InterviewTurnResponse.Number)},
            t.question AS {nameof(InterviewTurnResponse.Question)},
            t.answer AS {nameof(InterviewTurnResponse.Answer)},
            t.asked_on_utc AS {nameof(InterviewTurnResponse.AskedOnUtc)},
            t.answered_on_utc AS {nameof(InterviewTurnResponse.AnsweredOnUtc)}
        FROM interviews.interview_turns t
        WHERE t.interview_id = @Id
        ORDER BY t.number
        """;

    public async Task<Result<InterviewResponse>> Handle(GetMyInterviewQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var parameters = new { request.Id, currentUser.UserId };

        var interview = await connection.QuerySingleOrDefaultAsync<InterviewResponse>(
            new CommandDefinition(InterviewSql, parameters, cancellationToken: cancellationToken));

        if (interview is null)
        {
            return Result.Failure<InterviewResponse>(InterviewErrors.NotFound);
        }

        var turns = await connection.QueryAsync<InterviewTurnResponse>(
            new CommandDefinition(TurnsSql, parameters, cancellationToken: cancellationToken));

        return interview with { Turns = turns.AsList() };
    }
}
