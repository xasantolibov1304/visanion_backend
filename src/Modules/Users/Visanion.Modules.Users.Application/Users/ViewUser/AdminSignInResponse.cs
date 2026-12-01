namespace Visanion.Modules.Users.Application.Users.ViewUser;

using Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record AdminSignInResponse(
    bool IsLockedOut,
    int FailedSignInCount,
    int ActiveSessionCount,
    DateTime? LastSignInOnUtc)
{
    internal static AdminSignInResponse From(IdentitySignInStatus status) =>
        new(status.IsLockedOut, status.FailedSignInCount, status.ActiveSessionCount, status.LastSignInOnUtc);
}
