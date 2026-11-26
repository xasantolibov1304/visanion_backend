namespace Visanion.Modules.Catalog.Application.OnboardingQuestions.CreateOnboardingQuestion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record CreateOnboardingQuestionCommand(
    Guid VisaTypeId,
    string Key,
    OnboardingAnswerType AnswerType,
    bool IsRequired,
    int SortOrder,
    IReadOnlyDictionary<string, string> Texts) : ICommand<Guid>;

internal sealed class CreateOnboardingQuestionCommandHandler(
    IUnitOfWork unitOfWork,
    IOnboardingQuestionRepository repository,
    IVisaTypeRepository visaTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateOnboardingQuestionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateOnboardingQuestionCommand request, CancellationToken cancellationToken)
    {
        if (!await visaTypes.ExistsAsync(request.VisaTypeId, cancellationToken))
        {
            return Result.Failure<Guid>(VisaTypeErrors.NotFound);
        }

        if (await repository.IsKeyTakenAsync(request.VisaTypeId, request.Key, cancellationToken))
        {
            return Result.Failure<Guid>(OnboardingQuestionErrors.KeyTaken);
        }

        var question = OnboardingQuestion.Create(
            request.VisaTypeId,
            request.Key,
            request.AnswerType,
            request.IsRequired,
            request.SortOrder,
            request.Texts.Trimmed(),
            dateTimeProvider.UtcNow);

        repository.Insert(question);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return question.Id;
    }
}
