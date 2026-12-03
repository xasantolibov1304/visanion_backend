namespace Visanion.Modules.Interviews.Application.SocketTickets.IssueSocketTicket;

using Microsoft.Extensions.Options;
using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Interviews;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;

public sealed record IssueSocketTicketCommand(Guid InterviewId, SocketTicketPurpose Purpose) : ICommand<SocketTicketResponse>;

internal sealed class IssueSocketTicketCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository interviews,
    ISocketTicketRepository tickets,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider,
    IOptions<InterviewOptions> options) : ICommandHandler<IssueSocketTicketCommand, SocketTicketResponse>
{
    public async Task<Result<SocketTicketResponse>> Handle(IssueSocketTicketCommand request, CancellationToken cancellationToken)
    {
        var interview = await interviews.GetAsync(request.InterviewId, cancellationToken);
        if (interview is null || !interview.IsOwnedBy(currentUser.UserId))
        {
            return Result.Failure<SocketTicketResponse>(InterviewErrors.NotFound);
        }

        var token = SocketTicketToken.Generate();

        var ticket = SocketTicket.Issue(
            SocketTicketToken.Hash(token),
            interview.UserId,
            interview.Id,
            request.Purpose,
            TimeSpan.FromSeconds(options.Value.SocketTicketSeconds),
            dateTimeProvider.UtcNow);

        tickets.Insert(ticket);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(new SocketTicketResponse(token, ticket.ExpiresOnUtc));
    }
}
