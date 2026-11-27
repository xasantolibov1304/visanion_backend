namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Modules.Documents.Application;
using Visanion.Modules.Documents.Application.Documents.UploadDocument;
using Visanion.Modules.Documents.Domain.Documents;

public class UploadDocumentCommandValidatorTests
{
    private static readonly byte[] Png = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00];
    private static readonly byte[] Webp = [.. "RIFF"u8, 0, 0, 0, 0, .. "WEBP"u8];

    private readonly UploadDocumentCommandValidator _validator = new();

    [Theory]
    [MemberData(nameof(SupportedFiles))]
    public void Validate_AcceptsSupportedFiles(byte[] content, string contentType)
    {
        var result = _validator.Validate(Command(content, contentType));

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_RejectsAFileWhoseContentDoesNotMatchItsType()
    {
        var result = _validator.Validate(Command(Png, "application/pdf"));

        Assert.Contains(result.Errors, error => error.ErrorCode == DocumentErrors.FileTypeUnsupported.Code);
    }

    [Fact]
    public void Validate_RejectsAnUnsupportedType()
    {
        var result = _validator.Validate(Command(TestData.Pdf, "application/zip"));

        Assert.Contains(result.Errors, error => error.ErrorCode == DocumentErrors.FileTypeUnsupported.Code);
    }

    [Fact]
    public void Validate_RejectsAnEmptyFile()
    {
        var result = _validator.Validate(Command([], "application/pdf"));

        Assert.Contains(result.Errors, error => error.ErrorCode == DocumentErrors.FileEmpty.Code);
    }

    [Fact]
    public void Validate_RejectsAFileOverTheLimit()
    {
        var content = new byte[DocumentLimits.FileMaxBytes + 1];
        TestData.Pdf.CopyTo(content, 0);

        var result = _validator.Validate(Command(content, "application/pdf"));

        Assert.Contains(result.Errors, error => error.ErrorCode == DocumentErrors.FileTooLarge.Code);
    }

    public static TheoryData<byte[], string> SupportedFiles() =>
        new()
        {
            { TestData.Pdf, "application/pdf" },
            { [0xFF, 0xD8, 0xFF, 0xE0], "image/jpeg" },
            { Png, "image/png; charset=binary" },
            { Webp, "image/webp" }
        };

    private static UploadDocumentCommand Command(byte[] content, string contentType) =>
        new("US", "F-1", DocumentKind.Passport, "file", content, contentType);
}
