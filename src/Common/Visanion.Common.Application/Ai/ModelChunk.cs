namespace Visanion.Common.Application.Ai;

using Visanion.Common.Domain;

public sealed record ModelChunk(string? TextDelta, ModelUsage? Usage, Error? Error = null)
{
    public static ModelChunk Text(string textDelta) => new(textDelta, null);

    public static ModelChunk Completed(ModelUsage usage) => new(null, usage);

    public static ModelChunk Failed(Error error) => new(null, null, error);
}
