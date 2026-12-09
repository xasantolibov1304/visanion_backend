namespace Visanion.Modules.Interviews.Application.Testimonials.DeleteMyTestimonial;

using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record DeleteMyTestimonialCommand : ICommand;

internal sealed class DeleteMyTestimonialCommandHandler(
    IUnitOfWork unitOfWork,
    ITestimonialRepository repository,
    ICurrentUser currentUser) : ICommandHandler<DeleteMyTestimonialCommand>
{
    public async Task<Result> Handle(DeleteMyTestimonialCommand request, CancellationToken cancellationToken)
    {
        var testimonial = await repository.GetByUserIdAsync(currentUser.UserId, cancellationToken);
        if (testimonial is null)
        {
            return Result.Failure(TestimonialErrors.NotFound);
        }

        repository.Remove(testimonial);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
