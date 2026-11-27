namespace Visanion.Modules.Billing.Application.Abstractions.Users;

public interface IUsersService
{
    Task<bool> UserExistsAsync(Guid userId, CancellationToken cancellationToken = default);
}
