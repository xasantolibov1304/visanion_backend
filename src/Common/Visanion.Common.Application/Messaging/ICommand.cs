namespace Visanion.Common.Application.Messaging;

using MediatR;
using Visanion.Common.Domain;

public interface ICommand : IRequest<Result>, IBaseCommand;

public interface ICommand<TResponse> : IRequest<Result<TResponse>>, IBaseCommand;
