namespace Visanion.Modules.Users.Application.Users.GetMyProfile;

using Visanion.Modules.Users.Domain.UserConsents;

public sealed record ActiveConsentResponse(ConsentType Type, string Version, DateTime GrantedOnUtc);
