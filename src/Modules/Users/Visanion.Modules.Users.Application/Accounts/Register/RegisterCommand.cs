namespace Visanion.Modules.Users.Application.Accounts.Register;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;

public sealed record RegisterCommand(string Email, string Password) : ICommand<Guid>;

internal sealed class RegisterCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityProviderClient identityProvider,
    IAccountRepository accounts,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RegisterCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var email = AccountEmails.Normalize(request.Email);

        var created = await identityProvider.CreateAccountAsync(email, request.Password, cancellationToken);
        if (created.IsFailure)
        {
            return created;
        }

        accounts.Insert(Account.Create(created.Data, email, emailVerified: false, dateTimeProvider.UtcNow));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await identityProvider.SendVerificationEmailAsync(created.Data, cancellationToken);

        return created.Data;
    }
}
