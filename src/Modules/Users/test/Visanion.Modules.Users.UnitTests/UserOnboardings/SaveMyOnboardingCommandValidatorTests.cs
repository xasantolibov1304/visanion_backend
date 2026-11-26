namespace Visanion.Modules.Users.UnitTests.UserOnboardings;

using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.UserOnboardings.SaveMyOnboarding;
using Visanion.Modules.Users.Domain.UserOnboardings;

public class SaveMyOnboardingCommandValidatorTests
{
    private static readonly SaveMyOnboardingCommand Valid = new()
    {
        VisaTypeId = Guid.NewGuid(),
        Ds160Status = Ds160Status.Submitted,
        InterviewBooking = InterviewBooking.Scheduled,
        InterviewDate = new DateOnly(2026, 1, 1),
        ReadyDocuments = [],
        PreviousVisaOutcome = PreviousVisaOutcome.FirstTime,
        EnglishLevel = EnglishLevel.Beginner,
        Concerns = [InterviewConcern.English]
    };

    private readonly FakeTimeZoneContext _timeZone = new() { TodayDate = new DateOnly(2026, 1, 1) };

    [Fact]
    public void Validate_AcceptsAnInterviewToday() => Assert.True(Validator().Validate(Valid).IsValid);

    [Fact]
    public void Validate_AcceptsANotStartedDs160WithoutBooking() =>
        Assert.True(Validator().Validate(Valid with
        {
            Ds160Status = Ds160Status.NotStarted,
            InterviewBooking = null,
            InterviewDate = null
        }).IsValid);

    [Fact]
    public void Validate_RequiresTheBookingWhenDs160IsSubmitted() =>
        AssertFails(Valid with { InterviewBooking = null, InterviewDate = null }, UserOnboardingErrors.InterviewBookingRequired);

    [Fact]
    public void Validate_RequiresTheDateOfAScheduledInterview() =>
        AssertFails(Valid with { InterviewDate = null }, UserOnboardingErrors.InterviewDateRequired);

    [Fact]
    public void Validate_RejectsAnInterviewDateInThePast() =>
        AssertFails(Valid with { InterviewDate = new DateOnly(2025, 12, 31) }, UserOnboardingErrors.InterviewDateInPast);

    [Fact]
    public void Validate_RequiresTheRefusalDetails()
    {
        var result = Validator().Validate(Valid with { PreviousVisaOutcome = PreviousVisaOutcome.Refused });

        Assert.Contains(result.Errors, failure => failure.ErrorCode == UserOnboardingErrors.RefusalCountRequired.Code);
        Assert.Contains(result.Errors, failure => failure.ErrorCode == UserOnboardingErrors.LastRefusalDateRequired.Code);
    }

    [Fact]
    public void Validate_RejectsALastRefusalInTheFuture() =>
        AssertFails(
            Valid with
            {
                PreviousVisaOutcome = PreviousVisaOutcome.Refused,
                RefusalCount = 1,
                LastRefusedOn = new DateOnly(2026, 1, 2)
            },
            UserOnboardingErrors.LastRefusalDateInFuture);

    [Fact]
    public void Validate_RejectsMoreThanTwoConcerns() =>
        AssertFails(
            Valid with { Concerns = [InterviewConcern.English, InterviewConcern.Nervousness, InterviewConcern.AnswerConsistency] },
            UserOnboardingErrors.TooManyConcerns);

    [Fact]
    public void Validate_RejectsAnUnknownDocument() =>
        Assert.False(Validator().Validate(Valid with { ReadyDocuments = [(ReadyDocument)99] }).IsValid);

    private SaveMyOnboardingCommandValidator Validator() => new(_timeZone);

    private void AssertFails(SaveMyOnboardingCommand command, Error error) =>
        Assert.Contains(Validator().Validate(command).Errors, failure => failure.ErrorCode == error.Code);
}
