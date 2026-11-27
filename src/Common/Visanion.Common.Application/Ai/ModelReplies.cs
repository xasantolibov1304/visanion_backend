namespace Visanion.Common.Application.Ai;

using System.Text;
using Visanion.Common.Domain;

public static class ModelReplies
{
    public static async Task<Result<ModelReply>> CollectAsync(
        IAsyncEnumerable<ModelChunk> chunks,
        CancellationToken cancellationToken = default)
    {
        var text = new StringBuilder();
        ModelUsage? usage = null;

        await foreach (var chunk in chunks.WithCancellation(cancellationToken))
        {
            if (chunk.Error is not null)
            {
                return Result.Failure<ModelReply>(chunk.Error);
            }

            text.Append(chunk.TextDelta);
            usage = chunk.Usage ?? usage;
        }

        var reply = text.ToString().Trim();
        if (usage is null || reply.Length == 0)
        {
            return Result.Failure<ModelReply>(AiErrors.EmptyReply);
        }

        return new ModelReply(reply, usage);
    }
}
