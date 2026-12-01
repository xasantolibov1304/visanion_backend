namespace Visanion.Modules.Users.Application.Users.ViewUser;

using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Domain.Accounts;

public sealed record ViewUserCommand(Guid UserId) : ICommand<AdminUserDetailsResponse>;

internal sealed class ViewUserCommandHandler(
    IUnitOfWork unitOfWork,
    IAccountRepository accounts,
    IIdentityProviderClient identityProvider,
    IAuditLog auditLog,
    IDbConnectionFactory dbConnectionFactory) : ICommandHandler<ViewUserCommand, AdminUserDetailsResponse>
{
    public async Task<Result<AdminUserDetailsResponse>> Handle(ViewUserCommand request, CancellationToken cancellationToken)
    {
        if (await accounts.GetAsync(request.UserId, cancellationToken) is null)
        {
            return Result.Failure<AdminUserDetailsResponse>(AccountErrors.NotFound);
        }

        auditLog.RecordView(request.UserId, AuditedResources.User, request.UserId);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var user = await AdminUserReader.ReadAsync(connection, request.UserId, cancellationToken);
        if (user is null)
        {
            return Result.Failure<AdminUserDetailsResponse>(AccountErrors.NotFound);
        }

        var signIn = await identityProvider.GetSignInStatusAsync(request.UserId, cancellationToken);

        return user with { SignIn = signIn.IsSuccess ? AdminSignInResponse.From(signIn.Data) : null };
    }
}
