namespace Visanion.Modules.Catalog.UnitTests.Questions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.Questions.CreateQuestion;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreateQuestionCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeQuestionRepository _questions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_CreatesAnActiveQuestion()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        var texts = new Dictionary<string, string> { ["en"] = "Why this university?", ["uz"] = "Nega aynan shu universitet?" };

        var result = await Handler().Handle(new CreateQuestionCommand(visaType.Id, 5, texts), default);

        Assert.True(result.IsSuccess);
        var question = Assert.Single(_questions.Questions);
        Assert.True(question.IsActive);
        Assert.Equal(5, question.SortOrder);
        Assert.Equal(2, question.Texts.Count);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsVisaTypeNotFound()
    {
        var result = await Handler().Handle(new CreateQuestionCommand(Guid.NewGuid(), 1, TestData.English("Why?")), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Empty(_questions.Questions);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    private CreateQuestionCommandHandler Handler() => new(_unitOfWork, _questions, _visaTypes, _clock);
}
