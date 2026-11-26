namespace Visanion.Modules.Catalog.UnitTests.Questions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.Questions.UpdateQuestion;
using Visanion.Modules.Catalog.Domain.Questions;

public class UpdateQuestionCommandHandlerTests
{
    private readonly FakeQuestionRepository _questions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_RewordsMovesAndDeactivatesTheQuestion()
    {
        var question = _questions.Add(Guid.NewGuid());

        var result = await Handler().Handle(
            new UpdateQuestionCommand(question.Id, 7, IsActive: false, TestData.English(" Who pays for your trip? ")),
            default);

        Assert.True(result.IsSuccess);
        Assert.False(question.IsActive);
        Assert.Equal(7, question.SortOrder);
        Assert.Equal("Who pays for your trip?", Assert.Single(question.Texts).Text);
        Assert.Equal(_clock.UtcNow, question.UpdatedOnUtc);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheQuestionIsMissing_ReportsNotFound()
    {
        var result = await Handler().Handle(
            new UpdateQuestionCommand(Guid.NewGuid(), 1, IsActive: true, TestData.English("Why?")),
            default);

        Assert.Equal(QuestionErrors.NotFound, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private UpdateQuestionCommandHandler Handler() => new(_unitOfWork, _questions, _clock);
}
