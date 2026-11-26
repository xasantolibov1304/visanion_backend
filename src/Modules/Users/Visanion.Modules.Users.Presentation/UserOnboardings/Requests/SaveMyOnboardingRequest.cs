namespace Visanion.Modules.Users.Presentation.UserOnboardings.Requests;

using Visanion.Modules.Users.Domain.UserOnboardings;

internal sealed record SaveMyOnboardingRequest
{
    public Guid VisaTypeId { get; init; }
    public Ds160Status Ds160Status { get; init; }
    public InterviewBooking? InterviewBooking { get; init; }
    public DateOnly? InterviewDate { get; init; }
    public IReadOnlyCollection<ReadyDocument> ReadyDocuments { get; init; } = [];
    public PreviousVisaOutcome PreviousVisaOutcome { get; init; }
    public int? RefusalCount { get; init; }
    public DateOnly? LastRefusedOn { get; init; }
    public EnglishLevel EnglishLevel { get; init; }
    public IReadOnlyCollection<InterviewConcern> Concerns { get; init; } = [];
}
