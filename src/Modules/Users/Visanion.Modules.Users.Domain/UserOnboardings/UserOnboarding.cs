namespace Visanion.Modules.Users.Domain.UserOnboardings;

public sealed class UserOnboarding
{
    public Guid UserId { get; set; }
    public Guid VisaTypeId { get; set; }
    public Ds160Status Ds160Status { get; set; }
    public InterviewBooking? InterviewBooking { get; set; }
    public DateOnly? InterviewDate { get; set; }
    public List<ReadyDocument> ReadyDocuments { get; set; } = [];
    public PreviousVisaOutcome PreviousVisaOutcome { get; set; }
    public int? RefusalCount { get; set; }
    public DateOnly? LastRefusedOn { get; set; }
    public EnglishLevel EnglishLevel { get; set; }
    public List<InterviewConcern> Concerns { get; set; } = [];
    public DateTime CompletedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }

    public static UserOnboarding Start(Guid userId, DateTime utcNow) =>
        new()
        {
            UserId = userId,
            CompletedOnUtc = utcNow,
            UpdatedOnUtc = utcNow
        };

    public void ChooseVisaType(Guid visaTypeId, DateTime utcNow)
    {
        VisaTypeId = visaTypeId;
        UpdatedOnUtc = utcNow;
    }

    public void DescribeApplication(Ds160Status ds160Status, InterviewBooking? interviewBooking, DateOnly? interviewDate)
    {
        Ds160Status = ds160Status;
        InterviewBooking = ds160Status == Ds160Status.Submitted ? interviewBooking : null;
        InterviewDate = InterviewBooking == UserOnboardings.InterviewBooking.Scheduled ? interviewDate : null;
    }

    public void ListReadyDocuments(IEnumerable<ReadyDocument> documents) => ReadyDocuments = [.. documents.Distinct()];

    public void DescribeVisaHistory(PreviousVisaOutcome outcome, int? refusalCount, DateOnly? lastRefusedOn)
    {
        var wasRefused = outcome == PreviousVisaOutcome.Refused;

        PreviousVisaOutcome = outcome;
        RefusalCount = wasRefused ? refusalCount : null;
        LastRefusedOn = wasRefused ? lastRefusedOn : null;
    }

    public void DescribeReadiness(EnglishLevel englishLevel, IEnumerable<InterviewConcern> concerns)
    {
        EnglishLevel = englishLevel;
        Concerns = [.. concerns.Distinct()];
    }
}
