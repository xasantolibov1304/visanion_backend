namespace Visanion.Common.Application.Files;

public static class ImageFileTypes
{
    public const string Jpeg = "image/jpeg";
    public const string Png = "image/png";
    public const string Webp = "image/webp";

    private const int WebpMarkerOffset = 8;

    private static readonly byte[] JpegSignature = [0xFF, 0xD8, 0xFF];
    private static readonly byte[] PngSignature = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A];
    private static readonly byte[] RiffSignature = "RIFF"u8.ToArray();
    private static readonly byte[] WebpMarker = "WEBP"u8.ToArray();

    private static readonly Dictionary<string, string> Aliases = new(StringComparer.OrdinalIgnoreCase)
    {
        [Jpeg] = Jpeg,
        ["image/jpg"] = Jpeg,
        ["image/pjpeg"] = Jpeg,
        [Png] = Png,
        [Webp] = Webp
    };

    public static string? Normalize(string? contentType)
    {
        var baseType = BaseType(contentType);

        return baseType is not null && Aliases.TryGetValue(baseType, out var normalized) ? normalized : null;
    }

    public static bool Matches(byte[] content, string? contentType) =>
        Normalize(contentType) switch
        {
            Jpeg => HasAt(content, 0, JpegSignature),
            Png => HasAt(content, 0, PngSignature),
            Webp => HasAt(content, 0, RiffSignature) && HasAt(content, WebpMarkerOffset, WebpMarker),
            _ => false
        };

    public static string? BaseType(string? contentType) => contentType?.Split(';', 2)[0].Trim();

    private static bool HasAt(byte[] content, int offset, byte[] signature) =>
        content.Length >= offset + signature.Length
        && content.AsSpan(offset, signature.Length).SequenceEqual(signature);
}
