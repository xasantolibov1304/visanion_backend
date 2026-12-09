namespace Visanion.Modules.Interviews.Application.Interviews.DeleteInterviewsDataForUser;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.SocketTickets;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record DeleteInterviewsDataForUserCommand(Guid UserId) : ICommand;

internal sealed class DeleteInterviewsDataForUserCommandHandler(
    IUnitOfWork unitOfWork,
    IInterviewRepository repository,
    ISocketTicketRepository socketTickets,
    ITestimonialRepository testimonials) : ICommandHandler<DeleteInterviewsDataForUserCommand>
{
    public async Task<Result> Handle(DeleteInterviewsDataForUserCommand request, CancellationToken cancellationToken)
    {
        await repository.RemoveAllForUserAsync(request.UserId, cancellationToken);
        await socketTickets.RemoveAllForUserAsync(request.UserId, cancellationToken);

        if (await testimonials.GetByUserIdAsync(request.UserId, cancellationToken) is { } testimonial)
        {
            testimonials.Remove(testimonial);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
