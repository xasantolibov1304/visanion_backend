namespace Visanion.Modules.Billing.Application.BillingAccounts.GrantPackage;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Billing.Application.Abstractions.Authentication;
using Visanion.Modules.Billing.Application.Abstractions.Data;
using Visanion.Modules.Billing.Application.Abstractions.Users;
using Visanion.Modules.Billing.Domain.BillingAccounts;
using Visanion.Modules.Billing.Domain.Entitlements;
using Visanion.Modules.Billing.Domain.Packages;

public sealed record GrantPackageCommand(Guid UserId, Guid PackageId) : ICommand<Guid>;

internal sealed class GrantPackageCommandHandler(
    IUnitOfWork unitOfWork,
    IBillingAccountRepository accounts,
    IPackageRepository packages,
    IUsersService usersService,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<GrantPackageCommand, Guid>
{
    public async Task<Result<Guid>> Handle(GrantPackageCommand request, CancellationToken cancellationToken)
    {
        if (!await usersService.UserExistsAsync(request.UserId, cancellationToken))
        {
            return Result.Failure<Guid>(BillingAccountErrors.UserNotFound);
        }

        var package = await packages.GetAsync(request.PackageId, cancellationToken);
        if (package is null)
        {
            return Result.Failure<Guid>(PackageErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var account = await accounts.GetAsync(request.UserId, cancellationToken);
        if (account is null)
        {
            account = BillingAccount.Open(request.UserId, utcNow);
            accounts.Insert(account);
        }

        var entitlement = account.Grant(package, EntitlementSource.Admin, currentUser.UserId, utcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return entitlement.Id;
    }
}
