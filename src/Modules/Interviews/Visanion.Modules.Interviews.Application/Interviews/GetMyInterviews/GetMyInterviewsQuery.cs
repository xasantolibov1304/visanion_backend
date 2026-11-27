namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterviews;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;

public sealed record GetMyInterviewsQuery(
    PagingRequest<InterviewSummaryResponse> Paging,
    InterviewFilter? Filter = null) : IPagedListQuery<InterviewSummaryResponse>;

internal sealed class GetMyInterviewsQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IPagedListQueryHandler<GetMyInterviewsQuery, InterviewSummaryResponse>
{
    public async Task<PagedList<InterviewSummaryResponse>> Handle(GetMyInterviewsQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        return await InterviewList.ReadAsync(
            connection,
            currentUser.UserId,
            request.Paging,
            request.Filter ?? InterviewFilter.None,
            cancellationToken);
    }
}
