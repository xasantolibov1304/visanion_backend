namespace Visanion.Modules.Interviews.Application.Interviews.StreamConsulReply;

using Visanion.Common.Domain;
using Visanion.Modules.Interviews.Domain.Interviews;

public sealed record ConsulReplyEvent(
    ConsulReplyEventKind Kind,
    string? Text = null,
    string? ErrorCode = null,
    LocalizedMessage? ErrorMessages = null,
    ConductViolation? Warning = null,
    ConductViolation? TerminatedFor = null)
{
    public static ConsulReplyEvent Delta(string text) => new(ConsulReplyEventKind.Delta, text);

    public static ConsulReplyEvent Completed(string question, ConductViolation? warning) =>
        new(ConsulReplyEventKind.Completed, question, Warning: warning);

    public static ConsulReplyEvent Finished(string? closingRemark, ConductViolation? terminatedFor) =>
        new(ConsulReplyEventKind.Finished, closingRemark, TerminatedFor: terminatedFor);

    public static ConsulReplyEvent Failed(Error error) =>
        new(ConsulReplyEventKind.Error, ErrorCode: error.Code, ErrorMessages: error.Message);
}
