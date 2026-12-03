namespace Visanion.Modules.Interviews.Application.SocketTickets.RedeemSocketTicket;

using FluentValidation;
using Visanion.Common.Application.Validation;
using Visanion.Modules.Interviews.Domain.SocketTickets;

internal sealed class RedeemSocketTicketCommandValidator : AbstractValidator<RedeemSocketTicketCommand>
{
    public RedeemSocketTicketCommandValidator()
    {
        RuleFor(x => x.Ticket).NotEmpty().MaximumLength(SocketTicketToken.MaxLength).WithError(SocketTicketErrors.Invalid);
        RuleFor(x => x.InterviewId).NotEmpty().WithError(SocketTicketErrors.Invalid);
        RuleFor(x => x.Purpose).IsInEnum().WithError(SocketTicketErrors.Invalid);
    }
}
