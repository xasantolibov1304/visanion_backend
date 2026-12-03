namespace Visanion.Modules.Interviews.Infrastructure.Authentication;

using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Visanion.Common.Application.Authorization;
using Visanion.Common.Infrastructure.Authentication;
using Visanion.Modules.Interviews.Application.SocketTickets;
using Visanion.Modules.Interviews.Application.SocketTickets.RedeemSocketTicket;

internal sealed class SocketTicketAuthenticationHandler(
    IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger,
    UrlEncoder encoder,
    ISender sender) : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    private const string FailureMessage = "The socket ticket was not accepted";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var ticket = SocketTicketAuthentication.ReadTicket(Context);
        var requirement = Context.GetEndpoint()?.Metadata.GetMetadata<SocketTicketRequirement>();

        if (ticket is null || requirement is null || !TryReadInterviewId(out var interviewId))
        {
            return AuthenticateResult.Fail(FailureMessage);
        }

        var redeemed = await sender.Send(
            new RedeemSocketTicketCommand(ticket, interviewId, requirement.Purpose),
            Context.RequestAborted);

        return redeemed.IsSuccess
            ? AuthenticateResult.Success(new AuthenticationTicket(Principal(redeemed.Data), Scheme.Name))
            : AuthenticateResult.Fail(FailureMessage);
    }

    private bool TryReadInterviewId(out Guid interviewId)
    {
        interviewId = Guid.Empty;

        return Request.RouteValues.TryGetValue(SocketTicketRequirement.InterviewIdRouteValue, out var value)
               && Guid.TryParse(Convert.ToString(value, CultureInfo.InvariantCulture), out interviewId);
    }

    private ClaimsPrincipal Principal(Guid userId) =>
        new(new ClaimsIdentity(
            [
                new Claim(TokenClaims.Subject, userId.ToString()),
                new Claim(ClaimTypes.Role, Roles.User)
            ],
            Scheme.Name));
}
