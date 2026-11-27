namespace Visanion.Common.Application.Ai;

public sealed record ModelMessage(ModelRole Role, string Text, IReadOnlyList<ModelAttachment>? Attachments = null)
{
    public IReadOnlyList<ModelAttachment> AttachedFiles => Attachments ?? [];
}
