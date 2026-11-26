namespace Visanion.Common.Application.Messaging;

using MediatR;
using Visanion.Common.Application.Paging;

public interface IPagedListQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, PagedList<TResponse>>
    where TQuery : IPagedListQuery<TResponse>;
