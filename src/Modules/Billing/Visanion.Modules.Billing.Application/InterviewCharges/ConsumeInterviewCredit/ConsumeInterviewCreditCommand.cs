namespace Visanion.Modules.Billing.Application.InterviewCharges.ConsumeInterviewCredit;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;

public sealed record ConsumeInterviewCreditCommand(Guid InterviewId, Guid UserId, int AnsweredTurns) : ICommand;

internal sealed class ConsumeInterviewCreditCommandHandler(
    IUnitOfWork unitOfWork,
    IBillingAccountRepository accounts,
    IInterviewChargeRepository charges,
    IDateTimeProvider dateTimeProvider,
    IOptions<BillingOptions> options) : ICommandHandler<ConsumeInterviewCreditCommand>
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

        charges.Insert(account.Charge(request.InterviewId, options.Value.TrialInterviews, utcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
