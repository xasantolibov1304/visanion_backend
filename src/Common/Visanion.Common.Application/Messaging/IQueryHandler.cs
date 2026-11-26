namespace Visanion.Common.Application.Messaging;

using MediatR;
using Visanion.Common.Domain;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, Result<TResponse>>
    where TQuery : IQuery<TResponse>;
