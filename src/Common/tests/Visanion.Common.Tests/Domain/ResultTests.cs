namespace Visanion.Common.Tests.Domain;

using Visanion.Common.Domain;

public class ResultTests
{
    private static readonly Error SampleError = Error.Conflict("Sample.Conflict", en: "en", uz: "uz", ru: "ru");

    [Fact]
    public void Success_HasNoError()
    {
        var result = Result.Success();

        Assert.True(result.IsSuccess);
        Assert.Equal(Error.None, result.Error);
    }

    [Fact]
    public void Failure_CarriesTheError()
    {
        var result = Result.Failure(SampleError);

        Assert.True(result.IsFailure);
        Assert.Equal(SampleError, result.Error);
    }

    [Fact]
    public void Data_WhenFailed_Throws()
    {
        var result = Result.Failure<int>(SampleError);

        Assert.Throws<InvalidOperationException>(() => result.Data);
    }

    [Fact]
    public void ImplicitConversion_FromValue_Succeeds()
    {
        Result<string> result = "value";

        Assert.True(result.IsSuccess);
        Assert.Equal("value", result.Data);
    }

    [Fact]
    public void ImplicitConversion_FromNull_FailsWithNullValue()
    {
        Result<string> result = (string?)null;

        Assert.Equal(Error.NullValue, result.Error);
    }
}
