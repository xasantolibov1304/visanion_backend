namespace Visanion.Modules.Interviews.Application.Interviews.StreamConsulReply;

using Visanion.Common.Domain;

public sealed record ConsulReplyEvent(
    ConsulReplyEventKind Kind,
    string? Text = null,
    string? ErrorCode = null,
    LocalizedMessage? ErrorMessages = null)
{
    public static ConsulReplyEvent Delta(string text) => new(ConsulReplyEventKind.Delta, text);

    public static ConsulReplyEvent Completed(string question) => new(ConsulReplyEventKind.Completed, question);

    public static ConsulReplyEvent Failed(Error error) =>
        new(ConsulReplyEventKind.Error, ErrorCode: error.Code, ErrorMessages: error.Message);
}
