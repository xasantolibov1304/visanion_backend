namespace Visanion.Common.Infrastructure.Ai;

using System.Text.Json;

internal static class JsonElementExtensions
{
    internal static int IntOrZero(this JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt32() : 0;

    internal static string? StringOrNull(this JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
