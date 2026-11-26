namespace Visanion.Common.Application.Messaging;

using MediatR;

public interface IStreamCommand<out TChunk> : IStreamRequest<TChunk>, IBaseCommand;
