namespace Visanion.Modules.Users.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    Guid UserId { get; }
}
