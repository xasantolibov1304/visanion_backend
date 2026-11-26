namespace Visanion.Common.Application.Messaging;

using MediatR;
using Visanion.Common.Application.Paging;

public interface IPagedListQuery<TResponse> : IRequest<PagedList<TResponse>>;
