namespace Visanion.Common.Application.Messaging;

using MediatR;

public interface IStreamCommandHandler<in TCommand, out TChunk> : IStreamRequestHandler<TCommand, TChunk>
    where TCommand : IStreamCommand<TChunk>;
