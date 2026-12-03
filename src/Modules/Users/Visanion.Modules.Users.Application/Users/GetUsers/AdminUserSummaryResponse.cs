namespace Visanion.Modules.Users.Application.Users.GetUsers;

public sealed record AdminUserSummaryResponse(
    Guid Id,
    string Email,
    bool EmailConfirmed,
    string? FirstName,
    string? LastName,
    string? CountryCode,
    string? PreferredLocale,
    string[] Roles,
    bool IsSubscriber,
    DateTime? CreatedOnUtc);
