namespace Visanion.Modules.Users.Application.Onboardings.SaveMyOnboarding;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Users.Application.Abstractions.Authentication;
using Visanion.Modules.Users.Application.Abstractions.Catalog;
using Visanion.Modules.Users.Application.Abstractions.Data;
using Visanion.Modules.Users.Domain.Onboardings;
using Visanion.Modules.Users.Domain.Users;

public sealed record SaveMyOnboardingCommand(Guid VisaTypeId, IReadOnlyDictionary<string, string?> Answers) : ICommand;

internal sealed class SaveMyOnboardingCommandHandler(
    IUnitOfWork unitOfWork,
    IOnboardingRepository repository,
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

        var questions = await catalogService.GetOnboardingQuestionsAsync(request.VisaTypeId, cancellationToken);
        if (questions.IsFailure)
        {
            return questions;
        }

        var answers = OnboardingAnswerRules.Normalize(questions.Data, request.Answers);
        if (answers.IsFailure)
        {
            return answers;
        }

        var utcNow = dateTimeProvider.UtcNow;

        var onboarding = await repository.GetAsync(userId, request.VisaTypeId, cancellationToken);
        if (onboarding is null)
        {
            onboarding = Onboarding.Start(userId, request.VisaTypeId, utcNow);
            repository.Insert(onboarding);
        }

        onboarding.ReplaceAnswers(answers.Data, utcNow);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
