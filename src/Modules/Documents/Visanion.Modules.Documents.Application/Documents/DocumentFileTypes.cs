namespace Visanion.Modules.Documents.Application.Documents;

using Visanion.Common.Application.Ai;
using Visanion.Common.Application.Files;

internal static class DocumentFileTypes
{
    private static readonly byte[] PdfSignature = "%PDF-"u8.ToArray();

    internal static string? Normalize(string? contentType) =>
        IsPdf(contentType) ? ModelAttachment.PdfContentType : ImageFileTypes.Normalize(contentType);

    internal static bool Matches(byte[] content, string? contentType) =>
        IsPdf(contentType)
            ? content.AsSpan().StartsWith(PdfSignature)
            : ImageFileTypes.Matches(content, contentType);

    private static bool IsPdf(string? contentType) =>
        string.Equals(ImageFileTypes.BaseType(contentType), ModelAttachment.PdfContentType, StringComparison.OrdinalIgnoreCase);
}
