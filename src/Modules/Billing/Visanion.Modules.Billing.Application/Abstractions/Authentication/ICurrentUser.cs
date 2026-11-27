namespace Visanion.Modules.Billing.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    Guid UserId { get; }
}
