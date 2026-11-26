namespace Visanion.Common.Application.Validation;

using FluentValidation;
using Visanion.Common.Domain;

public static class RuleBuilderExtensions
{
    public static IRuleBuilderOptions<T, TProperty> WithError<T, TProperty>(
        this IRuleBuilderOptions<T, TProperty> rule,
        Error error) =>
        rule
            .WithErrorCode(error.Code)
            .WithMessage(error.Message.En)
            .WithState(_ => error);
}
