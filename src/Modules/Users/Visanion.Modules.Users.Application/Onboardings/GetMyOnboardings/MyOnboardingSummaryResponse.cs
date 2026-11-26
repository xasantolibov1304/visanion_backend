namespace Visanion.Modules.Users.Application.Onboardings.GetMyOnboardings;

public sealed record MyOnboardingSummaryResponse(Guid VisaTypeId, int AnswerCount, DateTime UpdatedOnUtc);
