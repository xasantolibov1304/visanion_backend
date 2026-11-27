namespace Visanion.Modules.Interviews.Application.Interviews.GetMyInterviewAllowance;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Billing;

public sealed record GetMyInterviewAllowanceQuery : IQuery<InterviewAllowanceResponse>;

internal sealed class GetMyInterviewAllowanceQueryHandler(
    IBillingService billingService,
    ICurrentUser currentUser) : IQueryHandler<GetMyInterviewAllowanceQuery, InterviewAllowanceResponse>
{
    public async Task<Result<InterviewAllowanceResponse>> Handle(
        GetMyInterviewAllowanceQuery request,
        CancellationToken cancellationToken)
    {
        var allowance = await billingService.GetInterviewAllowanceAsync(currentUser.UserId, cancellationToken);

        return allowance.IsSuccess
            ? new InterviewAllowanceResponse(allowance.Data.CanStart, allowance.Data.RemainingInterviews)
            : Result.Failure<InterviewAllowanceResponse>(allowance.Error);
    }
}
