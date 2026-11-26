namespace Visanion.Common.Tests.Presentation;

using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Extensions.DependencyInjection;
using Visanion.Common.Domain;
using Visanion.Common.Presentation.Results;

public class ApiResultsTests
{
    [Theory]
    [InlineData(ErrorType.Problem, StatusCodes.Status400BadRequest)]
    [InlineData(ErrorType.Forbidden, StatusCodes.Status403Forbidden)]
    [InlineData(ErrorType.NotFound, StatusCodes.Status404NotFound)]
    [InlineData(ErrorType.Conflict, StatusCodes.Status409Conflict)]
    [InlineData(ErrorType.Failure, StatusCodes.Status500InternalServerError)]
    public void ToResponse_MapsTheErrorTypeToItsStatusCode(ErrorType type, int expectedStatusCode)
    {
        var error = new Error("Sample.Error", new LocalizedMessage("en", "uz", "ru"), type);

        var problem = Assert.IsType<ProblemHttpResult>(Result.Failure(error).ToResponse());

        Assert.Equal(expectedStatusCode, problem.StatusCode);
    }

    [Fact]
    public void ToResponse_CarriesTheCodeAndMessagesInEveryLanguage()
    {
        var error = Error.NotFound("Sample.NotFound", en: "Not found.", uz: "Topilmadi.", ru: "Не найдено.");

        var problem = Assert.IsType<ProblemHttpResult>(Result.Failure(error).ToResponse());

        Assert.Equal(error.Code, problem.ProblemDetails.Extensions["code"]);
        Assert.Equal(error.Message, problem.ProblemDetails.Extensions["messages"]);
    }

    [Fact]
    public void ToResponse_WhenFailure_HidesTheOriginalMessage()
    {
        var error = Error.Failure("Sample.Secret", en: "provider said x", uz: "x", ru: "x");

        var problem = Assert.IsType<ProblemHttpResult>(Result.Failure(error).ToResponse());

        Assert.Equal(Error.Unexpected.Code, problem.ProblemDetails.Extensions["code"]);
        Assert.Equal(Error.Unexpected.Message.En, problem.ProblemDetails.Detail);
    }

    [Fact]
    public void ToResponse_WhenValidationFails_IncludesTheFieldErrors()
    {
        FieldError[] fieldErrors = [new("firstName", "NotEmptyValidator", new LocalizedMessage("en", "uz", "ru"))];

        var problem = Assert.IsType<ProblemHttpResult>(Result.Failure(new ValidationError(fieldErrors)).ToResponse());

        Assert.Equal(StatusCodes.Status400BadRequest, problem.StatusCode);
        Assert.Equal(fieldErrors, problem.ProblemDetails.Extensions["errors"]);
    }

    [Fact]
    public async Task ToResponse_WhenSuccessful_WritesTheDataToTheBody()
    {
        var httpContext = new DefaultHttpContext
        {
            RequestServices = new ServiceCollection().AddLogging().BuildServiceProvider(),
            Response = { Body = new MemoryStream() }
        };

        await Result.Success(42).ToResponse().ExecuteAsync(httpContext);

        httpContext.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(httpContext.Response.Body);
        Assert.Equal(StatusCodes.Status200OK, httpContext.Response.StatusCode);
        Assert.Equal(42, document.RootElement.GetProperty("data").GetInt32());
    }
}
