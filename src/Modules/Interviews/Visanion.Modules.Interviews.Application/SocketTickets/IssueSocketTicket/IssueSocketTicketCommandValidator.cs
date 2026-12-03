namespace Visanion.Modules.Interviews.Application.SocketTickets.IssueSocketTicket;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Interviews.Domain.SocketTickets;

internal sealed class IssueSocketTicketCommandValidator : AbstractValidator<IssueSocketTicketCommand>
{
    public IssueSocketTicketCommandValidator()
    {
        RuleFor(x => x.InterviewId).NotEmpty();
        RuleFor(x => x.Purpose).IsInEnum().WithError(SocketTicketErrors.UnknownPurpose);
    }
}
