namespace Visanion.Modules.Catalog.UnitTests.DocumentTypes;

using Visanion.Common.Tests.Fakes;
using Visanion.Modules.Catalog.Application.DocumentTypes.CreateDocumentType;
using Visanion.Modules.Catalog.Application.DocumentTypes.DeleteDocumentType;
using Visanion.Modules.Catalog.Application.DocumentTypes.UpdateDocumentType;
using Visanion.Modules.Catalog.Domain.DocumentTypes;

public class DocumentTypeCommandTests
{
    private static readonly Dictionary<string, string> Names = new() { ["en"] = " I-20 Form ", ["uz"] = "I-20 shakli" };

    private readonly FakeDocumentTypeRepository _documentTypes = new();
    private readonly FakeVisaTypeRepository _visaTypes = new();
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeClock _clock = new();

    [Fact]
    public async Task Create_AddsTheDocumentType()
    {
        var result = await new CreateDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _clock)
            .Handle(new CreateDocumentTypeCommand("i20-form", DocumentCategory.Main, 1, false, Names), default);

        var documentType = Assert.Single(_documentTypes.DocumentTypes);
        Assert.Equal(documentType.Id, result.Data);
        Assert.Equal("i20-form", documentType.Code);
        Assert.Equal(DocumentCategory.Main, documentType.Category);
        Assert.False(documentType.AllowsMultipleFiles);
        Assert.Equal("I-20 Form", documentType.Names.Single(name => name.Locale == "en").Name);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Create_WhenTheCodeIsTaken_ReportsCodeTaken()
    {
        _documentTypes.Add("i20-form");

        var result = await new CreateDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _clock)
            .Handle(new CreateDocumentTypeCommand("i20-form", DocumentCategory.Main, 1, false, Names), default);

        Assert.Equal(DocumentTypeErrors.CodeTaken, result.Error);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Theory]
    [InlineData("I20-form")]
    [InlineData("i20_form")]
    [InlineData("-i20")]
    [InlineData("i20--form")]
    public void CreateValidator_RejectsAMalformedCode(string code) =>
        Assert.Contains(
            new CreateDocumentTypeCommandValidator().Validate(new CreateDocumentTypeCommand(code, DocumentCategory.Main, 1, false, Names)).Errors,
            failure => failure.ErrorCode == DocumentTypeErrors.CodeInvalid.Code);

    [Fact]
    public void CreateValidator_RejectsAnUnknownCategory() =>
        Assert.False(new CreateDocumentTypeCommandValidator()
            .Validate(new CreateDocumentTypeCommand("i20-form", (DocumentCategory)9, 1, false, Names))
            .IsValid);

    [Fact]
    public async Task Update_ChangesTheCategoryOrderFilesRuleAndNames()
    {
        var documentType = _documentTypes.Add("ielts");

        var result = await new UpdateDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _clock)
            .Handle(new UpdateDocumentTypeCommand(documentType.Id, DocumentCategory.Secondary, 7, true, Names), default);

        Assert.True(result.IsSuccess);
        Assert.Equal(DocumentCategory.Secondary, documentType.Category);
        Assert.Equal(7, documentType.SortOrder);
        Assert.True(documentType.AllowsMultipleFiles);
        Assert.Equal(2, documentType.Names.Count);
        Assert.Equal("ielts", documentType.Code);
        Assert.Equal(_clock.UtcNow, documentType.UpdatedOnUtc);
    }

    [Fact]
    public async Task Update_WhenMissing_ReportsNotFound()
    {
        var result = await new UpdateDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _clock)
            .Handle(new UpdateDocumentTypeCommand(Guid.NewGuid(), DocumentCategory.Main, 1, false, Names), default);

        Assert.Equal(DocumentTypeErrors.NotFound, result.Error);
    }

    [Fact]
    public async Task Delete_RemovesAnUnusedDocumentType()
    {
        var documentType = _documentTypes.Add("photo-5x5");

        var result = await new DeleteDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _visaTypes)
            .Handle(new DeleteDocumentTypeCommand(documentType.Id), default);

        Assert.True(result.IsSuccess);
        Assert.Empty(_documentTypes.DocumentTypes);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_WhenAVisaTypeRequiresIt_ReportsInUse()
    {
        var documentType = _documentTypes.Add("sevis-fee");
        _visaTypes.Add(Guid.NewGuid(), "F-1").RequireDocuments(["sevis-fee"], TestData.CreatedOnUtc);

        var result = await new DeleteDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _visaTypes)
            .Handle(new DeleteDocumentTypeCommand(documentType.Id), default);

        Assert.Equal(DocumentTypeErrors.InUse, result.Error);
        Assert.Single(_documentTypes.DocumentTypes);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Delete_WhenMissing_ReportsNotFound()
    {
        var result = await new DeleteDocumentTypeCommandHandler(_unitOfWork, _documentTypes, _visaTypes)
            .Handle(new DeleteDocumentTypeCommand(Guid.NewGuid()), default);

        Assert.Equal(DocumentTypeErrors.NotFound, result.Error);
    }
}
