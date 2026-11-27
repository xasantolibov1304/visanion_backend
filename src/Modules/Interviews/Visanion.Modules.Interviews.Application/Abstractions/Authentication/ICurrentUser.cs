namespace Visanion.Modules.Interviews.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    Guid UserId { get; }
}
