namespace Visanion.Modules.Users.Application.Users.ViewUser;

using Visanion.Modules.Users.Domain.UserConsents;

public sealed record AdminConsentResponse(ConsentType Type, string Version, DateTime GrantedOnUtc, DateTime? WithdrawnOnUtc);
