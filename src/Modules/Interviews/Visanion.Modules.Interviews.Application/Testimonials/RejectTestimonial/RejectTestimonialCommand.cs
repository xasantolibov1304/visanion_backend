namespace Visanion.Modules.Interviews.Application.Testimonials.RejectTestimonial;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record RejectTestimonialCommand(Guid Id) : ICommand;

internal sealed class RejectTestimonialCommandHandler(
    IUnitOfWork unitOfWork,
    ITestimonialRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<RejectTestimonialCommand>
{
    public async Task<Result> Handle(RejectTestimonialCommand request, CancellationToken cancellationToken)
    {
        var testimonial = await repository.GetAsync(request.Id, cancellationToken);
        if (testimonial is null)
        {
            return Result.Failure(TestimonialErrors.NotFound);
        }

        testimonial.Reject(dateTimeProvider.UtcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
