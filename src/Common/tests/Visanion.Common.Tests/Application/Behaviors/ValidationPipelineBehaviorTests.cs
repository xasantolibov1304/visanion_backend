namespace Visanion.Common.Tests.Application.Behaviors;

using FluentValidation;
using Visanion.Common.Application.Behaviors;
using Visanion.Common.Application.Messaging;
using Visanion.Common.Application.Validation;
using Visanion.Common.Domain;

public class ValidationPipelineBehaviorTests
{
    private const int MaxAnswerLength = 10;

    private static readonly Error AnswerTooLong = Error.Problem(
        "Sample.AnswerTooLong",
        en: "The answer is too long.",
        uz: "Javob juda uzun.",
        ru: "Ответ слишком длинный.");

    [Fact]
    public async Task Handle_WhenValid_CallsTheHandler()
    {
        var handlerCalled = false;

        var result = await Behavior().Handle(
            new SampleCommand("Ali", "short"),
            _ =>
            {
                handlerCalled = true;
                return Task.FromResult(Result.Success(Guid.NewGuid()));
            },
            default);

        Assert.True(result.IsSuccess);
        Assert.True(handlerCalled);
    }

    [Fact]
    public async Task Handle_WhenInvalid_ReturnsValidationErrorWithoutCallingTheHandler()
    {
        var handlerCalled = false;

        var result = await Behavior().Handle(
            new SampleCommand(string.Empty, "short"),
            _ =>
            {
                handlerCalled = true;
                return Task.FromResult(Result.Success(Guid.NewGuid()));
            },
            default);

        var error = Assert.IsType<ValidationError>(result.Error);
        Assert.False(handlerCalled);
        Assert.Equal("firstName", Assert.Single(error.Errors).Field);
    }

    [Fact]
    public async Task Handle_WhenBuiltInRuleFails_LocalizesTheMessageInEveryLanguage()
    {
        var result = await Behavior().Handle(
            new SampleCommand(string.Empty, "short"),
            _ => Task.FromResult(Result.Success(Guid.NewGuid())),
            default);

        var message = Assert.Single(Assert.IsType<ValidationError>(result.Error).Errors).Message;
        Assert.All([message.En, message.Uz, message.Ru], text => Assert.False(string.IsNullOrWhiteSpace(text)));
        Assert.NotEqual(message.En, message.Uz);
        Assert.NotEqual(message.En, message.Ru);
    }

    [Fact]
    public async Task Handle_WhenRuleUsesWithError_ReturnsThatErrorCodeAndMessages()
    {
        var result = await Behavior().Handle(
            new SampleCommand("Ali", new string('a', MaxAnswerLength + 1)),
            _ => Task.FromResult(Result.Success(Guid.NewGuid())),
            default);

        var fieldError = Assert.Single(Assert.IsType<ValidationError>(result.Error).Errors);
        Assert.Equal("answer", fieldError.Field);
        Assert.Equal(AnswerTooLong.Code, fieldError.Code);
        Assert.Equal(AnswerTooLong.Message, fieldError.Message);
    }

    [Fact]
    public async Task Handle_WhenResponseIsPlainResult_ReturnsValidationError()
    {
        var behavior = new ValidationPipelineBehavior<SamplePlainCommand, Result>([new SamplePlainCommandValidator()]);

        var result = await behavior.Handle(
            new SamplePlainCommand(Guid.Empty),
            _ => Task.FromResult(Result.Success()),
            default);

        Assert.IsType<ValidationError>(result.Error);
    }

    private static ValidationPipelineBehavior<SampleCommand, Result<Guid>> Behavior() =>
        new([new SampleCommandValidator()]);

    internal sealed record SampleCommand(string FirstName, string Answer) : ICommand<Guid>;

    internal sealed record SamplePlainCommand(Guid Id) : ICommand;

    private sealed class SampleCommandValidator : AbstractValidator<SampleCommand>
    {
        public SampleCommandValidator()
        {
            RuleFor(x => x.FirstName).NotEmpty();
            RuleFor(x => x.Answer).MaximumLength(MaxAnswerLength).WithError(AnswerTooLong);
        }
    }

    private sealed class SamplePlainCommandValidator : AbstractValidator<SamplePlainCommand>
    {
        public SamplePlainCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
