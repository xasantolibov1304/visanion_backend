namespace Visanion.Modules.Catalog.UnitTests.OnboardingQuestions;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.OnboardingQuestions.CreateOnboardingQuestion;
using Visanion.Modules.Catalog.Domain.OnboardingQuestions;
using Visanion.Modules.Catalog.Domain.VisaTypes;

public class CreateOnboardingQuestionCommandHandlerTests
{
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeOnboardingQuestionRepository _questions = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Handle_CreatesAnActiveQuestion()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");

        var result = await Handler().Handle(Command(visaType.Id, "interview_date"), default);

        Assert.True(result.IsSuccess);
        var question = Assert.Single(_questions.Questions);
        Assert.Equal("interview_date", question.Key);
        Assert.Equal(OnboardingAnswerType.Date, question.AnswerType);
        Assert.True(question.IsRequired);
        Assert.True(question.IsActive);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_AllowsTheSameKeyForAnotherVisaType()
    {
        var f1 = _visaTypes.Add(Guid.NewGuid(), "F-1");
        var b1 = _visaTypes.Add(Guid.NewGuid(), "B1/B2");
        _questions.Add(f1.Id, "interview_date");

        var result = await Handler().Handle(Command(b1.Id, "interview_date"), default);

        Assert.True(result.IsSuccess);
    }

    [Fact]
    public async Task Handle_WhenTheKeyIsTaken_ReportsKeyTaken()
    {
        var visaType = _visaTypes.Add(Guid.NewGuid(), "F-1");
        _questions.Add(visaType.Id, "interview_date");

        var result = await Handler().Handle(Command(visaType.Id, "interview_date"), default);

        Assert.Equal(OnboardingQuestionErrors.KeyTaken, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Handle_WhenTheVisaTypeIsMissing_ReportsVisaTypeNotFound()
    {
        var result = await Handler().Handle(Command(Guid.NewGuid(), "interview_date"), default);

        Assert.Equal(VisaTypeErrors.NotFound, result.Error);
        Assert.Empty(_questions.Questions);
    }

    private static CreateOnboardingQuestionCommand Command(Guid visaTypeId, string key) =>
        new(visaTypeId, key, OnboardingAnswerType.Date, IsRequired: true, SortOrder: 1, TestData.English("When is your interview?"));

    private CreateOnboardingQuestionCommandHandler Handler() => new(_unitOfWork, _questions, _visaTypes, _clock);
}
