namespace Visanion.Modules.Interviews.Application.Testimonials.ApproveTestimonial;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record ApproveTestimonialCommand(Guid Id) : ICommand;

internal sealed class ApproveTestimonialCommandHandler(
    IUnitOfWork unitOfWork,
    ITestimonialRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<ApproveTestimonialCommand>
{
    public async Task<Result> Handle(ApproveTestimonialCommand request, CancellationToken cancellationToken)
    {
        var testimonial = await repository.GetAsync(request.Id, cancellationToken);
        if (testimonial is null)
        {
            return Result.Failure(TestimonialErrors.NotFound);
        }

        testimonial.Approve(dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
