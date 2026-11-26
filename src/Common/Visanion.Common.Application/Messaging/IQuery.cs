namespace Visanion.Common.Application.Messaging;

using MediatR;
using Visanion.Common.Domain;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>;
