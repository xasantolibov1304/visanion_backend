namespace Visanion.Modules.Documents.UnitTests.Documents;

using Visanion.Modules.Documents.Application.Documents.GetDocumentFacts;
using Visanion.Modules.Documents.Domain.ExtractedFields;

public class SharedDocumentFieldsTests
{
    [Theory]
    [InlineData(DocumentField.FullName)]
    [InlineData(DocumentField.DateOfBirth)]
    [InlineData(DocumentField.PlaceOfBirth)]
    [InlineData(DocumentField.Sex)]
    [InlineData(DocumentField.DocumentNumber)]
    [InlineData(DocumentField.AccountHolder)]
    [InlineData(DocumentField.OwnerName)]
    [InlineData(DocumentField.Address)]
    public void All_LeavesOutFieldsThatIdentifyTheApplicant(DocumentField field) =>
        Assert.DoesNotContain(field, SharedDocumentFields.All);

    [Fact]
    public void All_SharesTheDocumentTitleSoTheInterviewKnowsWhichFormItIs() =>
        Assert.Contains(DocumentField.DocumentTitle, SharedDocumentFields.All);
}
