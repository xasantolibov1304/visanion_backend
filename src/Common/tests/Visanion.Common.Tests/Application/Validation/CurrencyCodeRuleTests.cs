namespace Visanion.Common.Tests.Application.Validation;

using FluentValidation;
using Visanion.Common.Application.Validation;

public class CurrencyCodeRuleTests
{
    [Theory]
    [InlineData("UZS", true)]
    [InlineData("USD", true)]
    [InlineData("", true)]
    [InlineData("uzs", false)]
    [InlineData("XYZ", false)]
    [InlineData("SOM", false)]
    public void CurrencyCode_AcceptsOnlyIsoCodes(string value, bool isValid) =>
        Assert.Equal(isValid, new PriceValidator().Validate(new Price(value)).IsValid);

    private sealed record Price(string Currency);

    private sealed class PriceValidator : AbstractValidator<Price>
    {
        public PriceValidator()
        {
            RuleFor(x => x.Currency).CurrencyCode();
        }
    }
}
