namespace Visanion.Common.Domain;

public sealed record FieldError(string Field, string Code, LocalizedMessage Message);
