namespace Visanion.Modules.Users.Application.Users.ViewUser;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Data;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Auditing;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Application.Abstractions.Identity;
using Visanion.Modules.Users.Application.Accounts;

public sealed record ViewUserCommand(Guid UserId) : ICommand<AdminUserDetailsResponse>;

internal sealed class ViewUserCommandHandler(
    IUnitOfWork unitOfWork,
    IIdentityProvider identityProvider,
    IAuditLog auditLog,
    IDbConnectionFactory dbConnectionFactory,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<ViewUserCommand, AdminUserDetailsResponse>
{
    public async Task<Result<AdminUserDetailsResponse>> Handle(ViewUserCommand request, CancellationToken cancellationToken)
    {
        if (!await identityProvider.AccountExistsAsync(request.UserId, cancellationToken))
        {
            return Result.Failure<AdminUserDetailsResponse>(AccountErrors.NotFound);
        }

        auditLog.RecordView(request.UserId, AuditedResources.User, request.UserId);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        await using var connection = await dbConnectionFactory.OpenConnectionAsync(cancellationToken);

        var user = await AdminUserReader.ReadAsync(connection, request.UserId, dateTimeProvider.UtcNow, cancellationToken);

        return user is null
            ? Result.Failure<AdminUserDetailsResponse>(AccountErrors.NotFound)
            : user;
    }
}
