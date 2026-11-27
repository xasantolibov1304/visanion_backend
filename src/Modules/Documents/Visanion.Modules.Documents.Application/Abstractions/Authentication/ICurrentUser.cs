namespace Visanion.Modules.Documents.Application.Abstractions.Authentication;

public interface ICurrentUser
{
    Guid UserId { get; }
}
