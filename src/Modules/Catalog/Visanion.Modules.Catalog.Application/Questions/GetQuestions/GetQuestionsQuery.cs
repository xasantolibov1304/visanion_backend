namespace Visanion.Modules.Catalog.Application.Questions.GetQuestions;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Paging;

public sealed record GetQuestionsQuery(
    PagingRequest<QuestionSummaryResponse> Paging,
    QuestionFilter? Filter = null) : IPagedListQuery<QuestionSummaryResponse>;

internal sealed class GetQuestionsQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IPagedListQueryHandler<GetQuestionsQuery, QuestionSummaryResponse>
{
    public async Task<PagedList<QuestionSummaryResponse>> Handle(GetQuestionsQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        return await QuestionList.ReadAsync(
            connection,
            request.Paging,
            request.Filter ?? QuestionFilter.None,
            cancellationToken);
    }
}
