namespace Visanion.Common.Tests.Application.Files;

using Visanion.Common.Application.Files;

public class ImageFileTypesTests
{
    private static readonly byte[] Jpeg = [0xFF, 0xD8, 0xFF, 0xE0];
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];
    private static readonly byte[] Webp = [.. "RIFF"u8, 0, 0, 0, 0, .. "WEBP"u8];

    [Theory]
    [InlineData("image/jpeg", ImageFileTypes.Jpeg)]
    [InlineData("image/JPG", ImageFileTypes.Jpeg)]
    [InlineData("image/png; charset=binary", ImageFileTypes.Png)]
    [InlineData("image/webp", ImageFileTypes.Webp)]
    [InlineData("application/pdf", null)]
    [InlineData("image/gif", null)]
    [InlineData(null, null)]
    public void Normalize_MapsKnownImageTypes(string? contentType, string? expected) =>
        Assert.Equal(expected, ImageFileTypes.Normalize(contentType));

    [Fact]
    public void Matches_AcceptsContentWithTheDeclaredSignature()
    {
        Assert.True(ImageFileTypes.Matches(Jpeg, ImageFileTypes.Jpeg));
        Assert.True(ImageFileTypes.Matches(Png, ImageFileTypes.Png));
        Assert.True(ImageFileTypes.Matches(Webp, ImageFileTypes.Webp));
    }

    [Fact]
    public void Matches_RejectsContentOfAnotherType()
    {
        Assert.False(ImageFileTypes.Matches(Png, ImageFileTypes.Jpeg));
        Assert.False(ImageFileTypes.Matches("%PDF-1.7"u8.ToArray(), ImageFileTypes.Png));
        Assert.False(ImageFileTypes.Matches([0xFF], ImageFileTypes.Jpeg));
    }
}
