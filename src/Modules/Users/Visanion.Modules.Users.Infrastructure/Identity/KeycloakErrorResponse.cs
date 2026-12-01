namespace Visanion.Modules.Users.Infrastructure.Identity;

using System.Text.Json.Serialization;

internal sealed record KeycloakErrorResponse(
    [property: JsonPropertyName("error")] string? Error,
    [property: JsonPropertyName("error_description")] string? Description);
