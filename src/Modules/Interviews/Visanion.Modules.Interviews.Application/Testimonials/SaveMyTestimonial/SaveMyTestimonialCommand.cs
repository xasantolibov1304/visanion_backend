namespace Visanion.Modules.Interviews.Application.Testimonials.SaveMyTestimonial;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Application.Abstractions.Authentication;
using Visanion.Modules.Interviews.Application.Abstractions.Data;
using Visanion.Modules.Interviews.Application.Abstractions.Users;
using Visanion.Modules.Interviews.Domain.Interviews;
using Visanion.Modules.Interviews.Domain.Testimonials;

public sealed record SaveMyTestimonialCommand(int Rating, string Text, bool ShowPublicly) : ICommand;

internal sealed class SaveMyTestimonialCommandHandler(
    IUnitOfWork unitOfWork,
    ITestimonialRepository repository,
    IInterviewRepository interviews,
    IUsersService usersService,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<SaveMyTestimonialCommand>
{
    public async Task<Result> Handle(SaveMyTestimonialCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        var interview = await interviews.GetLatestFinishedAsync(userId, cancellationToken);
        if (interview is null)
        {
            return Result.Failure(TestimonialErrors.InterviewRequired);
        }

        var authorName = await usersService.GetPublicNameAsync(userId, cancellationToken);
        if (authorName.IsFailure)
        {
            return Result.Failure(authorName.Error);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var testimonial = await repository.GetByUserIdAsync(userId, cancellationToken);
        if (testimonial is null)
        {
            testimonial = Testimonial.Create(userId, utcNow);
            repository.Insert(testimonial);
        }

        testimonial.Write(request.Rating, request.Text.Trim(), request.ShowPublicly, utcNow);
        testimonial.Attribute(authorName.Data, interview.CountryCode, interview.VisaTypeCode);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
