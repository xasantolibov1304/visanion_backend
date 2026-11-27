namespace Visanion.Modules.Documents.Application.Documents;

using Visanion.Common.Application.Ai;

internal static class DocumentFileTypes
{
    private const string Jpeg = "image/jpeg";
    private const string Png = "image/png";
    private const string Webp = "image/webp";
    private const int WebpMarkerOffset = 8;

    private static readonly byte[] PdfSignature = "%PDF-"u8.ToArray();
    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] RiffSignature = "RIFF"u8.ToArray();
    private static readonly byte[] WebpMarker = "WEBP"u8.ToArray();

    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [ModelAttachment.PdfContentType] = ModelAttachment.PdfContentType,
        [Jpeg] = Jpeg,
        ["image/jpg"] = Jpeg,
        ["image/pjpeg"] = Jpeg,
        [Png] = Png,
        [Webp] = Webp
    };

    internal static string? Normalize(string? contentType)
    {
        var baseType = contentType?.Split(';', 2)[0].Trim();

        return baseType is not null && Aliases.TryGetValue(baseType, out var normalized) ? normalized : null;
    }

    internal static bool Matches(byte[] content, string? contentType) =>
        Normalize(contentType) switch
        {
            ModelAttachment.PdfContentType => StartsWith(content, PdfSignature),
            Jpeg => StartsWith(content, JpegSignature),
            Png => StartsWith(content, PngSignature),
            Webp => StartsWith(content, RiffSignature) && HasAt(content, WebpMarkerOffset, WebpMarker),
            _ => false
        };

    private static bool StartsWith(byte[] content, byte[] signature) => HasAt(content, 0, signature);

    private static bool HasAt(byte[] content, int offset, byte[] signature) =>
        content.Length >= offset + signature.Length
        && content.AsSpan(offset, signature.Length).SequenceEqual(signature);
}
