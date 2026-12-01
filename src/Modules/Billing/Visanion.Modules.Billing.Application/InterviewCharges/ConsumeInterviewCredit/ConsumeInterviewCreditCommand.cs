namespace Visanion.Modules.Billing.Application.InterviewCharges.ConsumeInterviewCredit;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;
using Visanion.Modules.Billing.Domain.UsageLimits;

public sealed record ConsumeInterviewCreditCommand(Guid InterviewId, Guid UserId, int AnsweredTurns) : ICommand;

internal sealed class ConsumeInterviewCreditCommandHandler(
    IUnitOfWork unitOfWork,
    IBillingAccountRepository accounts,
    IInterviewChargeRepository charges,
    IUsageLimitRepository usageLimits,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<ConsumeInterviewCreditCommand>
{
    public async Task<Result> Handle(ConsumeInterviewCreditCommand request, CancellationToken cancellationToken)
    {
        if (request.AnsweredTurns == 0 || await charges.IsChargedAsync(request.InterviewId, cancellationToken))
        {
            return Result.Success();
        }

        var utcNow = dateTimeProvider.UtcNow;

        var account = await accounts.GetAsync(request.UserId, cancellationToken);
        if (account is null)
        {
            account = BillingAccount.Open(request.UserId, utcNow);
            accounts.Insert(account);
        }

        var limits = await usageLimits.GetCurrentAsync(cancellationToken);

        charges.Insert(account.Charge(request.InterviewId, limits.TrialInterviews, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
