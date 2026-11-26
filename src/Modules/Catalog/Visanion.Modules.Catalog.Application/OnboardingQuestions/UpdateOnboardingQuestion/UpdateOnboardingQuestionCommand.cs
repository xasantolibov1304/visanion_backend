namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.UpdateOnboardingQuestion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;

public sealed record UpdateOnboardingQuestionCommand(
    Guid Id,
    bool IsRequired,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, string> Texts) : ICommand;

internal sealed class UpdateOnboardingQuestionCommandHandler(
    IUnitOfWork unitOfWork,
    IOnboardingQuestionRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateOnboardingQuestionCommand>
{
    public async Task<Result> Handle(UpdateOnboardingQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = await repository.GetAsync(request.Id, cancellationToken);
        if (question is null)
        {
            return Result.Failure(OnboardingQuestionErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        question.Reword(request.Texts.Trimmed(), utcNow);
        question.ChangeRules(request.IsRequired, request.SortOrder, utcNow);

        if (request.IsActive)
        {
            question.Activate(utcNow);
        }
        else
        {
            question.Deactivate(utcNow);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
