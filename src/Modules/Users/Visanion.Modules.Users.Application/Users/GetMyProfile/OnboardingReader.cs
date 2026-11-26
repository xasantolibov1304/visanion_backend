namespace Visanion.Modules.Users.Application.Users.GetMyProfile;

using System.Data.Common;
using Dapper;
using Visanion.Modules.Users.Domain.UserOnboardings;

internal static class OnboardingReader
{
    private const string Sql =
        $"""
        SELECT
            o.visa_type_id AS {nameof(OnboardingRow.VisaTypeId)},
            o.ds160_status AS {nameof(OnboardingRow.Ds160Status)},
            o.interview_booking AS {nameof(OnboardingRow.InterviewBooking)},
            o.interview_date AS {nameof(OnboardingRow.InterviewDate)},
            o.ready_documents AS {nameof(OnboardingRow.ReadyDocuments)},
            o.previous_visa_outcome AS {nameof(OnboardingRow.PreviousVisaOutcome)},
            o.refusal_count AS {nameof(OnboardingRow.RefusalCount)},
            o.last_refused_on AS {nameof(OnboardingRow.LastRefusedOn)},
            o.english_level AS {nameof(OnboardingRow.EnglishLevel)},
            o.concerns AS {nameof(OnboardingRow.Concerns)},
            o.completed_on_utc AS {nameof(OnboardingRow.CompletedOnUtc)},
            o.updated_on_utc AS {nameof(OnboardingRow.UpdatedOnUtc)}
        FROM users.user_onboardings o
        WHERE o.user_id = @UserId
        """;

    public static async Task<MyOnboardingResponse?> ReadAsync(
        DbConnection connection,
        Guid userId,
        CancellationToken cancellationToken)
    {
        var row = await connection.QuerySingleOrDefaultAsync<OnboardingRow>(
            new CommandDefinition(Sql, new { UserId = userId }, cancellationToken: cancellationToken));

        return row is null
            ? null
            : new MyOnboardingResponse
            {
                VisaTypeId = row.VisaTypeId,
                Ds160Status = (Ds160Status)row.Ds160Status,
                InterviewBooking = (InterviewBooking?)row.InterviewBooking,
                InterviewDate = row.InterviewDate,
                ReadyDocuments = [.. row.ReadyDocuments.Select(document => (ReadyDocument)document)],
                PreviousVisaOutcome = (PreviousVisaOutcome)row.PreviousVisaOutcome,
                RefusalCount = row.RefusalCount,
                LastRefusedOn = row.LastRefusedOn,
                EnglishLevel = (EnglishLevel)row.EnglishLevel,
                Concerns = [.. row.Concerns.Select(concern => (InterviewConcern)concern)],
                CompletedOnUtc = row.CompletedOnUtc,
                UpdatedOnUtc = row.UpdatedOnUtc
            };
    }

    private sealed class OnboardingRow
    {
        public Guid VisaTypeId { get; init; }
        public int Ds160Status { get; init; }
        public int? InterviewBooking { get; init; }
        public DateOnly? InterviewDate { get; init; }
        public int[] ReadyDocuments { get; init; } = [];
        public int PreviousVisaOutcome { get; init; }
        public int? RefusalCount { get; init; }
        public DateOnly? LastRefusedOn { get; init; }
        public int EnglishLevel { get; init; }
        public int[] Concerns { get; init; } = [];
        public DateTime CompletedOnUtc { get; init; }
        public DateTime UpdatedOnUtc { get; init; }
    }
}
