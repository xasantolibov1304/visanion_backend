namespace Visanion.Modules.Catalog.Application.Questions.CreateQuestion;

using Visanion.Common.Application.Clock;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Domain;
using Visanion.Modules.Catalog.Application.Abstractions.Data;
using Visanion.Modules.Catalog.Application.Translations;
using Visanion.Modules.Catalog.Domain.Questions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public sealed record CreateQuestionCommand(
    Guid VisaTypeId,
    int SortOrder,
    IReadOnlyDictionary<string, string> Texts) : ICommand<Guid>;

internal sealed class CreateQuestionCommandHandler(
    IUnitOfWork unitOfWork,
    IQuestionRepository repository,
    IVisaTypeRepository visaTypes,
    IDateTimeProvider dateTimeProvider) : ICommandHandler<CreateQuestionCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
    {
        if (!await visaTypes.ExistsAsync(request.VisaTypeId, cancellationToken))
        {
            return Result.Failure<Guid>(VisaTypeErrors.NotFound);
        }

        var question = Question.Create(request.VisaTypeId, request.SortOrder, request.Texts.Trimmed(), dateTimeProvider.UtcNow);

        repository.Insert(question);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return question.Id;
    }
}
