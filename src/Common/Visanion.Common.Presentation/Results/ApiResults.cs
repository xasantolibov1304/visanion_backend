namespace Visanion.Common.Presentation.Results;

using Microsoft.AspNetCore.Http;
using Visanion.Common.Domain;

public static class ApiResults
{
    private const string CodeExtension = "code";
    private const string MessagesExtension = "messages";
    private const string ErrorsExtension = "errors";

    public static IResult ToResponse(this Result result) =>
        result.IsSuccess ? Microsoft.AspNetCore.Http.Results.Ok(result) : Problem(result.Error);

    public static IResult Problem(Error error)
    {
        var visibleError = error.Type == ErrorType.Failure ? Error.Unexpected : error;

        var extensions = new Dictionary<string, object?>
        {
            [CodeExtension] = visibleError.Code,
            [MessagesExtension] = visibleError.Message
        };

        if (error is ValidationError validationError)
        {
            extensions[ErrorsExtension] = validationError.Errors;
        }

        return Microsoft.AspNetCore.Http.Results.Problem(
            title: Title(error.Type),
            detail: visibleError.Message.En,
            statusCode: StatusCode(error.Type),
            type: TypeUri(error.Type),
            extensions: extensions);
    }

    private static int StatusCode(ErrorType type) =>
        type switch
        {
            ErrorType.Validation or ErrorType.Problem => StatusCodes.Status400BadRequest,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError
        };

    private static string Title(ErrorType type) =>
        type switch
        {
            ErrorType.Validation or ErrorType.Problem => "Bad Request",
            ErrorType.Forbidden => "Forbidden",
            ErrorType.NotFound => "Not Found",
            ErrorType.Conflict => "Conflict",
            _ => "Server Failure"
        };

    private static string TypeUri(ErrorType type) =>
        type switch
        {
            ErrorType.Validation or ErrorType.Problem => "https://tools.ietf.org/html/rfc9110#section-15.5.1",
            ErrorType.Forbidden => "https://tools.ietf.org/html/rfc9110#section-15.5.4",
            ErrorType.NotFound => "https://tools.ietf.org/html/rfc9110#section-15.5.5",
            ErrorType.Conflict => "https://tools.ietf.org/html/rfc9110#section-15.5.10",
            _ => "https://tools.ietf.org/html/rfc9110#section-15.6.1"
        };
}
