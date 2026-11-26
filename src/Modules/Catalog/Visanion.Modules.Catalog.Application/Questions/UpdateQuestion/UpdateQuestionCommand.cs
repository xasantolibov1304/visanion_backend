namespace Visanion.Modules.Catalog.Application.Questions.UpdateQuestion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.Questions;

public sealed record UpdateQuestionCommand(
    Guid Id,
    int SortOrder,
    bool IsActive,
    IReadOnlyDictionary<string, string> Texts) : ICommand;

internal sealed class UpdateQuestionCommandHandler(
    IUnitOfWork unitOfWork,
    IQuestionRepository repository,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<UpdateQuestionCommand>
{
    public async Task<Result> Handle(UpdateQuestionCommand request, CancellationToken cancellationToken)
    {
        var question = await repository.GetAsync(request.Id, cancellationToken);
        if (question is null)
        {
            return Result.Failure(QuestionErrors.NotFound);
        }

        var utcNow = dateTimeProvider.UtcNow;

        question.Reword(request.Texts.Trimmed(), utcNow);
        question.MoveTo(request.SortOrder, utcNow);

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
