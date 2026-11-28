namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterview;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record GetMyInterviewQuery(Guid Id) : IQuery<InterviewResponse>;

internal sealed class GetMyInterviewQueryHandler(
    IDbConnectionFactory dbConnectionFactory,
    ICurrentUser currentUser) : IQueryHandler<GetMyInterviewQuery, InterviewResponse>
{
    public async Task<Result<InterviewResponse>> Handle(GetMyInterviewQuery request, CancellationToken cancellationToken)
    {
        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var interview = await InterviewReader.ReadOwnedAsync(connection, request.Id, currentUser.UserId, cancellationToken);

        return interview is null
            ? Result.Failure<InterviewResponse>(InterviewErrors.NotFound)
            : interview;
    }
}
