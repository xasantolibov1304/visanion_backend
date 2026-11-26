namespace Visanion.Modules.Users.Application.Users.GetMyProfile;

using Visanion.Modules.Users.Domain.UserOnboardings;

public sealed record MyOnboardingResponse
{
    public Guid VisaTypeId { get; init; }
    public Ds160Status Ds160Status { get; init; }
    public InterviewBooking? InterviewBooking { get; init; }
    public DateOnly? InterviewDate { get; init; }
    public IReadOnlyList<ReadyDocument> ReadyDocuments { get; init; } = [];
    public PreviousVisaOutcome PreviousVisaOutcome { get; init; }
    public int? RefusalCount { get; init; }
    public DateOnly? LastRefusedOn { get; init; }
    public EnglishLevel EnglishLevel { get; init; }
    public IReadOnlyList<InterviewConcern> Concerns { get; init; } = [];
    public DateTime CompletedOnUtc { get; init; }
    public DateTime UpdatedOnUtc { get; init; }
}
