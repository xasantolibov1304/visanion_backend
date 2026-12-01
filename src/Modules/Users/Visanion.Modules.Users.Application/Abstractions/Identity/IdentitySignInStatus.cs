namespace Visanion.Modules.Users.Application.Abstractions.Identity;

public sealed record IdentitySignInStatus(
    bool IsLockedOut,
    int FailedSignInCount,
    int ActiveSessionCount,
    DateTime? LastSignInOnUtc);
