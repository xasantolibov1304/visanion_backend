namespace Visanion.Modules.Users.Application.UserOnboardings.SaveMyOnboarding;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.UserOnboardings;
using Visanion.Modules.Users.Domain.Users;

public sealed record SaveMyOnboardingCommand : ICommand
{
    public Guid VisaTypeId { get; init; }
    public Ds160Status Ds160Status { get; init; }
    public InterviewBooking? InterviewBooking { get; init; }
    public DateOnly? InterviewDate { get; init; }
    public IReadOnlyCollection<ReadyDocument> ReadyDocuments { get; init; } = [];
    public PreviousVisaOutcome PreviousVisaOutcome { get; init; }
    public int? RefusalCount { get; init; }
    public DateOnly? LastRefusedOn { get; init; }
    public EnglishLevel EnglishLevel { get; init; }
    public IReadOnlyCollection<InterviewConcern> Concerns { get; init; } = [];
}

internal sealed class SaveMyOnboardingCommandHandler(
    IUnitOfWork unitOfWork,
    IUserOnboardingRepository repository,
    IUserRepository users,
    ICatalogService catalogService,
    ICurrentUser currentUser,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<SaveMyOnboardingCommand>
{
    public async Task<Result> Handle(SaveMyOnboardingCommand request, CancellationToken cancellationToken)
    {
        var userId = currentUser.UserId;

        if (!await users.ExistsAsync(userId, cancellationToken))
        {
            return Result.Failure(UserErrors.NotFound);
        }

        if (!await catalogService.IsVisaTypeActiveAsync(request.VisaTypeId, cancellationToken))
        {
            return Result.Failure(UserOnboardingErrors.VisaTypeNotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        var onboarding = await repository.GetAsync(userId, cancellationToken);
        if (onboarding is null)
        {
            onboarding = UserOnboarding.Start(userId, utcNow);
            repository.Insert(onboarding);
        }

        onboarding.ChooseVisaType(request.VisaTypeId, utcNow);
        onboarding.DescribeApplication(request.Ds160Status, request.InterviewBooking, request.InterviewDate);
        onboarding.ListReadyDocuments(request.ReadyDocuments);
        onboarding.DescribeVisaHistory(request.PreviousVisaOutcome, request.RefusalCount, request.LastRefusedOn);
        onboarding.DescribeReadiness(request.EnglishLevel, request.Concerns);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
