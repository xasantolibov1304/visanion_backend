namespace Visanion.Common.Application.Ai;

public sealed record ModelAttachment(byte[] Content, string ContentType)
{
    public const string PdfContentType = "application/pdf";

    public bool IsPdf => string.Equals(ContentType, PdfContentType, StringComparison.OrdinalIgnoreCase);
}
