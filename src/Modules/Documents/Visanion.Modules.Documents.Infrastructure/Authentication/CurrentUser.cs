namespace Visanion.Modules.Documents.Infrastructure.Authentication;

using Microsoft.AspNetCore.Http;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Modules.Documents.Application.Abstractions.Authentication;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId => httpContextAccessor.HttpContext?.User.GetUserId() ??
                          throw new InvalidOperationException("User identifier is unavailable");
}
