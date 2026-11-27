namespace Visanion.Common.Infrastructure.Ai;

using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using Visanion.Common.Application.Ai;
using Visanion.Common.Domain;

internal sealed partial class UnavailableLanguageModel(ILogger<UnavailableLanguageModel> logger) : ILanguageModel
{
    public Task<Result<ModelReply>> CompleteAsync(ModelRequest request, CancellationToken cancellationToken = default)
    {
        LogNotConfigured();
        return Task.FromResult(Result.Failure<ModelReply>(AiErrors.NotConfigured));
    }

    public async IAsyncEnumerable<ModelChunk> StreamAsync(
        ModelRequest request,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        LogNotConfigured();
        await Task.CompletedTask;
        yield return ModelChunk.Failed(AiErrors.NotConfigured);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "No AI provider is configured; set Ai:Anthropic:ApiKey or Ai:Gemini:ApiKey")]
    private partial void LogNotConfigured();
}
