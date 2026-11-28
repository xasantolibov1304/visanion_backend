namespace Visanion.Modules.Billing.Application.BillingAccounts.DeleteBillingDataForUser;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Domain.AiUsageRecords;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.InterviewCharges;

public sealed record DeleteBillingDataForUserCommand(Guid UserId) : ICommand;

internal sealed class DeleteBillingDataForUserCommandHandler(
    IUnitOfWork unitOfWork,
    IBillingAccountRepository accounts,
    IInterviewChargeRepository charges,
    IAiUsageRecordRepository usageRecords) : ICommandHandler<DeleteBillingDataForUserCommand>
{
    public async Task<Result> Handle(DeleteBillingDataForUserCommand request, CancellationToken cancellationToken)
    {
        await accounts.RemoveAllForUserAsync(request.UserId, cancellationToken);
        await charges.RemoveAllForUserAsync(request.UserId, cancellationToken);
        await usageRecords.RemoveAllForUserAsync(request.UserId, cancellationToken);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
