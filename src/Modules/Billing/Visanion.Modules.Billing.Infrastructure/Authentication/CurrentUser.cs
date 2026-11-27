namespace Visanion.Modules.Billing.Infrastructure.Authentication;

using Microsoft.AspNetCore.Http;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Modules.Billing.Application.Abstractions.Authentication;

internal sealed class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
{
    public Guid UserId => httpContextAccessor.HttpContext?.User.GetUserId() ??
                          throw new InvalidOperationException("User identifier is unavailable");
}
