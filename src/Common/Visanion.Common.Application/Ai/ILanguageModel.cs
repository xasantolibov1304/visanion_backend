namespace Visanion.Common.Application.Ai;

using Visanion.Common.Domain;

public interface ILanguageModel
{
    Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default);

    IAsyncEnumerable<ModelChunk> StreamAsync(ModelRequest request, CancellationToken cancellationToken = default);
}
