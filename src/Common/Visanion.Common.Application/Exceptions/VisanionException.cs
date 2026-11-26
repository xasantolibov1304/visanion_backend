namespace Visanion.Common.Application.Exceptions;

public sealed class VisanionException(string requestName, Exception? innerException = null)
    : Exception($"Request {requestName} failed with an unexpected error", innerException)
{
    public string RequestName { get; } = requestName;
}
